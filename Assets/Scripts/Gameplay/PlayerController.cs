using Core;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The local player's input: walking (slowed by deep snow, sliding on ice), tool use, interacting, carrying and
/// pranks. Only enabled on the player this computer controls. Every game change is a request to the Session.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;

    Camera cam;
    CircleCollider2D feet;
    UiRoot ui;
    GameConfig config;
    Vector2 facing = Vector2.down;
    Vector2 knock;
    Vector2 slide;
    // When each tool may be used again (the host keeps the same per tool): a long drone cooldown must not hold up the
    // shovel.
    readonly System.Collections.Generic.Dictionary<int, float> nextUse = new System.Collections.Generic.Dictionary<int, float>();
    bool Ready(int tool) => !nextUse.TryGetValue(tool, out float t) || Time.time >= t;
    float nextThrow;
    bool usingTool;
    InputAction move, aim, use, interact, drop, switchTool, pause, throwAction, prank, struggle, toolSlot;

    public Vector2 AimWorld { get; private set; }
    float nextHandsToast;
    public Vector2 Facing => facing;
    public bool IsUsing => usingTool;

    public void Bind(Camera camera, UiRoot uiRoot)
    {
        cam = camera;
        ui = uiRoot;
        config = Session.Current.Config;
        var map = GameInput.Player;
        move = map.FindAction("Move");
        aim = map.FindAction("Aim");
        use = map.FindAction("Use");
        interact = map.FindAction("Interact");
        drop = map.FindAction("Drop");
        switchTool = map.FindAction("SwitchTool");
        pause = map.FindAction("Pause");
        throwAction = map.FindAction("Throw");
        prank = map.FindAction("Prank");
        struggle = map.FindAction("Struggle");
        toolSlot = map.FindAction("ToolSlot");
        body.bodyType = RigidbodyType2D.Dynamic;
        Session.Current.GameEvent += OnEvent;
    }

    void OnDestroy()
    {
        if (Session.Current != null) Session.Current.GameEvent -= OnEvent;
    }

    void OnEvent(GameEvent e)
    {
        if (e.Kind == EventKind.SnowballHit && e.B == Session.Current.LocalId)
            knock = new Vector2(e.X, e.Y) * config.snowballKnockback;
        if (e.Kind == EventKind.DistrictChanged)
        {
            // Every machine works out the new start spot itself and reports it at once: the pose this body last
            // reported (by the old gate) must not win over the new district's start.
            var s = Session.Current.State;
            var spec = s.DistrictSpec;
            Vector2 at;
            if (spec != null)
            {
                Host.SpawnPoint(spec, Session.Current.LocalId, out float x, out float y);
                at = new Vector2(x, y);
            }
            else at = new Vector2(s.Players[Session.Current.LocalId].X, s.Players[Session.Current.LocalId].Y);
            body.position = at;
            transform.position = at;
            body.linearVelocity = Vector2.zero;
            slide = Vector2.zero;
            knock = Vector2.zero;
            Report();
        }
    }

    PlayerState Me => Session.Current.State.Players[Session.Current.LocalId];

    void Update()
    {
        var session = Session.Current;
        if (session?.State?.Grid == null || cam == null) return;

        if (pause.WasPressedThisFrame()) ui.TogglePause();
        if (ui.BlocksGameplay)
        {
            usingTool = false;
            Report();
            return;
        }

        var me = Me;
        Vector2 mouse = aim.ReadValue<Vector2>();
        AimWorld = cam.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, -cam.transform.position.z));
        // Facing is measured from the centre of the player's tile, the same way the host picks the tile in front.
        var tileCentre = new Vector2(Mathf.Floor(body.position.x) + 0.5f, Mathf.Floor(body.position.y) + 0.5f);
        var toAim = AimWorld - tileCentre;
        if (toAim.sqrMagnitude > 0.01f)
        {
            ToolShapes.Facing(toAim.x, toAim.y, out int fx, out int fy);
            facing = new Vector2(fx, fy);
        }

        // Buried: mash to dig out, nothing else.
        if (me.StuckLeft > 0)
        {
            if (struggle.WasPressedThisFrame() || use.WasPressedThisFrame()) session.Struggle(config.strugglePerPress);
            usingTool = false;
            Report();
            return;
        }

        HandleToolSwitch();

        var tool = session.Library.tools[me.Tool];
        usingTool = use.IsPressed() && me.FrozenLeft <= 0 && IsUsable(tool.behaviour);
        if (usingTool && Ready(me.Tool))
        {
            nextUse[me.Tool] = Time.time + Mathf.Max(0.05f, tool.cooldown);
            if (tool.twoHanded && Host.HandsFull(session.State, me))
            {
                // The host refuses it too; say why instead of doing nothing.
                if (Time.time >= nextHandsToast)
                {
                    nextHandsToast = Time.time + 3f;
                    ui.Toast($"The {tool.displayName} needs both hands. Put the device down first (Q) or take it to the van.");
                }
            }
            // Aim at the tile shown in front (the facing), not the raw mouse point: with the mouse on the player's own
            // tile the two could differ.
            else session.UseTool(tileCentre + facing);
        }

        if (interact.WasPressedThisFrame()) Interact();
        if (drop.WasPressedThisFrame()) session.Drop();
        if (throwAction.WasPressedThisFrame() && Time.time >= nextThrow) ThrowSnowball();
        if (prank.WasPressedThisFrame()) ui.OpenPranks();

        Report();
    }

    void FixedUpdate()
    {
        var session = Session.Current;
        if (session?.State?.Grid == null) return;
        var me = Me;
        var g = session.State.Grid;

        // Passenger in a plow truck: sit where the truck is; the truck does the moving.
        bool riding = me.RidingWith >= 0 && session.State.Players[me.RidingWith].Active;
        body.simulated = !riding;
        if (riding)
        {
            var truck = session.State.Players[me.RidingWith];
            body.position = new Vector2(truck.X, truck.Y);
            transform.position = body.position;
            body.linearVelocity = Vector2.zero;
            slide = Vector2.zero;
            return;
        }
        int tx = Mathf.FloorToInt(body.position.x), ty = Mathf.FloorToInt(body.position.y);

        Vector2 input = ui != null && ui.BlocksGameplay ? Vector2.zero : move.ReadValue<Vector2>();
        if (me.ScrambleLeft > 0) input = -input;
        if (me.StuckLeft > 0 || me.FrozenLeft > 0) input = Vector2.zero;
        if (input.sqrMagnitude > 1f) input.Normalize();

        var tool = session.Library.tools[me.Tool];
        float speed = config.playerWalkSpeed * tool.moveSpeedFactor;
        int depth = g.Get(tx, ty);
        if (!me.Driving) speed *= Mathf.Max(0.3f, 1f - config.snowSlowPerDepth * depth);

        Vector2 v = input * speed;
        if (g.IsIce(tx, ty))
        {
            if (slide == Vector2.zero && input != Vector2.zero) slide = input.normalized * config.iceSlideSpeed;
            if (slide != Vector2.zero)
            {
                v = slide;
                if (body.linearVelocity.sqrMagnitude < 0.2f && Time.fixedTime > 0.2f) slide = Vector2.zero; // hit a wall
            }
        }
        else slide = Vector2.zero;

        v += knock;
        knock = Vector2.MoveTowards(knock, Vector2.zero, config.snowballKnockback * 4f * Time.fixedDeltaTime);
        v = StopAtDeepSnow(g, session.State.WadeDepth, v);
        body.linearVelocity = v;

        // Plow truck: clears as it drives.
        if (me.Driving && v.sqrMagnitude > 0.1f && Ready(me.Tool))
        {
            nextUse[me.Tool] = Time.time + Mathf.Max(0.05f, tool.cooldown);
            session.UseTool(body.position + v.normalized * 1.2f);
        }
    }

    /// <summary>Snow deeper than the crew can wade, and ice blocks, are walls: stop each axis that would walk into one.</summary>
    Vector2 StopAtDeepSnow(Core.SnowGrid g, int wade, Vector2 v)
    {
        if (feet == null) feet = GetComponent<CircleCollider2D>();
        float r = feet != null ? feet.radius * 0.9f : 0.25f;
        Vector2 from = body.position + (feet != null ? feet.offset : Vector2.zero);
        float dt = Time.fixedDeltaTime, gap = config.wallTopGap;
        // A wall only grazed (a corner, or the wall above a one-tile corridor the feet poke into) steers the walk round
        // it instead of stopping it.
        float nudgeX = 0f, nudgeY = 0f;
        if (v.x != 0 && g.BlocksMove(from.x + v.x * dt, from.y, r, from.x, from.y, wade, gap))
        {
            if (v.y == 0) nudgeY = g.NudgeAround(from.x, from.y, r, v.x * dt, 0f, wade, gap, config.cornerNudge);
            v.x = 0; slide.x = 0;
        }
        if (v.y != 0 && g.BlocksMove(from.x + v.x * dt, from.y + v.y * dt, r, from.x, from.y, wade, gap))
        {
            if (v.x == 0 && nudgeY == 0) nudgeX = g.NudgeAround(from.x, from.y, r, 0f, v.y * dt, wade, gap, config.cornerNudge);
            v.y = 0; slide.y = 0;
        }
        float walk = config.playerWalkSpeed;
        if (nudgeY != 0) v.y = Mathf.Sign(nudgeY) * Mathf.Min(walk, Mathf.Abs(nudgeY) / dt);
        if (nudgeX != 0) v.x = Mathf.Sign(nudgeX) * Mathf.Min(walk, Mathf.Abs(nudgeX) / dt);
        return v;
    }

    void Report()
    {
        var v = body.linearVelocity;
        Session.Current.ReportPose(body.position.x, body.position.y, new PlayerPose
        {
            FacingX = facing.x, FacingY = facing.y, Moving = v.sqrMagnitude > 0.05f, Using = usingTool,
        });
    }

    static bool IsUsable(ToolBehaviour b) =>
        b == ToolBehaviour.Dig || b == ToolBehaviour.Blower || b == ToolBehaviour.Salt || b == ToolBehaviour.Plow ||
        b == ToolBehaviour.Flame || b == ToolBehaviour.Drone || b == ToolBehaviour.Booster;

    public static bool IsSelectable(ToolBehaviour b) => IsUsable(b) || b == ToolBehaviour.Detector;

    void HandleToolSwitch()
    {
        var session = Session.Current;
        var s = session.State;
        float scroll = switchTool.ReadValue<float>();
        int slot = toolSlot.WasPressedThisFrame() ? Mathf.RoundToInt(toolSlot.ReadValue<float>()) : 0;
        if (Mathf.Abs(scroll) < 0.01f && slot == 0) return;

        var list = new System.Collections.Generic.List<int>();
        for (int i = 0; i < session.Library.tools.Count; i++)
            if (s.Owned[i] && IsSelectable(session.Library.tools[i].behaviour)) list.Add(i);
        if (list.Count == 0) return;
        int at = Mathf.Max(0, list.IndexOf(Me.Tool));
        if (slot > 0)
        {
            if (slot - 1 < list.Count) session.SelectTool(list[slot - 1]);
            return;
        }
        at = (at + (scroll < 0 ? 1 : list.Count - 1)) % list.Count;
        session.SelectTool(list[at]);
    }

    /// <summary>E does the most useful thing nearby: hand in, pick up, open the van, sprinkler, gate, machine.</summary>
    void Interact()
    {
        var session = Session.Current;
        var s = session.State;
        var me = Me;
        var spec = s.DistrictSpec;
        bool nearVan = Host.NearVan(s, me);

        // Plow truck seat: getting out comes first; climbing in only when nothing else is right here.
        if (me.RidingWith >= 0)
        {
            session.Board();
            return;
        }

        if (me.Carry.Count > 0 && nearVan)
        {
            session.Deposit();
            return;
        }
        if (NearestLooseDevice(s, me) != null && me.Carry.Count < s.CarryCapacity)
        {
            session.Pickup();
            return;
        }
        switch (Host.NearestStation(s, me))
        {
            case Host.Station.Bank:
                if (me.Pocket > 0) session.Bank();
                else ui.Toast("Your pocket is empty. Pick up coins and valuables in the snow.");
                return;
            case Host.Station.Shop:
                ui.OpenShop();
                return;
            case Host.Station.Van:
                // Empty hands at the van: crack the next waiting device; otherwise open the van (say why when some wait).
                if (Host.CanStartCrack(s, session.LocalId)) session.StartCrack();
                else
                {
                    if (s.CountWith(DeviceStatus.Queued) > 0) ui.Toast("All cracking slots are busy. A laptop gives the crew more.");
                    ui.OpenVan();
                }
                return;
        }
        if (Host.TruckInReach(s, me) >= 0)
        {
            session.Board();
            return;
        }
        if (spec.HasWeatherMachine && Near(me, spec.MachineX, spec.MachineY, s.Rules.MachineRange))
        {
            if (s.GateOpen) ui.OpenEndingChoice();
            else ui.Toast("The weather machine is locked. Find its admin login.");
            return;
        }
        if (s.Has(ToolBehaviour.Sprinklers))
        {
            foreach (var sp in spec.Sprinklers)
            {
                if (Near(me, sp.X + 0.5f, sp.Y + 0.5f, s.Rules.SprinklerReach))
                {
                    session.Sprinkler();
                    return;
                }
            }
        }
        if (Host.NearGate(s, me))
        {
            if (s.GateOpen) session.Travel();
            else ui.Toast($"Locked. Password fragments: {s.KeysFound}/{spec.KeysNeeded}");
        }
    }

    public static DeviceState NearestLooseDevice(GameState s, PlayerState me)
    {
        DeviceState best = null;
        float bestDist = s.Rules.PickupRange * s.Rules.PickupRange;
        foreach (var d in s.Devices)
        {
            if (d.Status != DeviceStatus.Loose) continue;
            float dx = d.X - me.X, dy = d.Y - me.Y, dist = dx * dx + dy * dy;
            if (dist <= bestDist) { bestDist = dist; best = d; }
        }
        return best;
    }

    static bool Near(PlayerState p, float x, float y, float r)
    {
        float dx = p.X - x, dy = p.Y - y;
        return dx * dx + dy * dy <= r * r;
    }

    void ThrowSnowball()
    {
        var session = Session.Current;
        var s = session.State;
        int best = -1;
        float bestScore = float.MaxValue;
        var dir = (AimWorld - body.position).normalized;
        for (int i = 0; i < GameState.MaxPlayers; i++)
        {
            var p = s.Players[i];
            if (!p.Active || i == session.LocalId) continue;
            var to = new Vector2(p.X, p.Y) - body.position;
            float dist = to.magnitude;
            if (dist > config.snowballRange || dist < 0.01f) continue;
            float angle = Vector2.Angle(dir, to);
            if (angle > config.snowballAimAngle) continue;
            float score = dist + angle * 0.05f;
            if (score < bestScore) { bestScore = score; best = i; }
        }
        nextThrow = Time.time + config.snowballCooldown;
        AudioManager.Current?.Play(AudioManager.Current.Library.snowballThrow, 0.8f, 0.1f);
        ui.ThrowVisual(body.position, best >= 0 ? new Vector2(s.Players[best].X, s.Players[best].Y) : body.position + dir * config.snowballRange * 0.6f);
        if (best >= 0) session.Prank(PrankKind.Snowball, best);
    }
}
