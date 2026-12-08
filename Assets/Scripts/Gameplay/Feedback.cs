using Core;
using UnityEngine;

/// <summary>
/// Turns game events into what players see and hear: snow puffs, sparkles, sounds, screen shake and messages.
/// </summary>
public class Feedback : MonoBehaviour
{
    [SerializeField] private FxAnim snowPuff;
    [SerializeField] private FxAnim sparkle;
    [SerializeField] private FxAnim steam;
    [SerializeField] private FxAnim snowballArc;
    [Header("Tool effects")]
    [SerializeField] private FxAnim fire;
    [SerializeField] private FxAnim smoke;
    [SerializeField] private FxAnim snowChunk;
    [SerializeField] private FxAnim salt;
    [SerializeField] private FxAnim radar;
    [SerializeField] private FxAnim signal;
    [SerializeField] private FxAnim water;
    [SerializeField] private FxAnim heat;
    [SerializeField] private FxAnim iceShards;
    [Tooltip("Seconds between the running effects: booster waves, heater shimmer on the streets, plow bot puffs.")]
    [SerializeField] private float boosterPulseSeconds = 1.2f;
    [SerializeField] private float heaterPulseSeconds = 0.12f;
    [SerializeField] private float botPuffSeconds = 0.35f;
    float nextBooster, nextHeat, nextBot, nextDrone;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private UiRoot ui;
    [SerializeField] private SnowView snowView;
    [SerializeField] private float hearRange = 14f;

    void Start()
    {
        if (Session.Current != null) Session.Current.GameEvent += OnEvent;
    }

    void OnDestroy()
    {
        if (Session.Current != null) Session.Current.GameEvent -= OnEvent;
    }

    AudioLibrary Sounds => AudioManager.Current != null ? AudioManager.Current.Library : null;

    void Play(AudioClip clip, Vector2 at, float volume = 1f)
    {
        if (AudioManager.Current == null || clip == null) return;
        float d = Vector2.Distance(at, cameraFollow.transform.position);
        if (d > hearRange) return;
        AudioManager.Current.Play(clip, volume * Mathf.Lerp(1f, 0.3f, d / hearRange), 0.06f);
    }

    void Play(AudioClip clip, float volume = 1f) => AudioManager.Current?.Play(clip, volume);

    void OnEvent(GameEvent e)
    {
        var session = Session.Current;
        var s = session.State;
        var snd = Sounds;
        int me = session.LocalId;
        var lib = session.Library;
        switch (e.Kind)
        {
            case EventKind.Dug:
            {
                var at = new Vector2(e.X + 0.5f, e.Y + 0.5f);
                var tool = lib.tools[e.B];
                var dir = new Vector2(e.C % 3 - 1, e.C / 3 - 1);
                ToolLooks(tool, e.A >= 0 && e.A < GameState.MaxPlayers ? s.Players[e.A] : null, at, dir);
                if (snd != null)
                {
                    if (tool.behaviour == ToolBehaviour.Blower || tool.behaviour == ToolBehaviour.Plow)
                        AudioManager.Current.HoldLoop(snd.blowerLoop, 0.3f);
                    else if (tool.behaviour == ToolBehaviour.Flame) AudioManager.Current.HoldLoop(snd.flameLoop, 0.3f);
                    else if (tool.useSound != null) Play(tool.useSound, at, 0.8f);
                    else if (snd.crunch != null && snd.crunch.Length > 0) Play(snd.crunch[Random.Range(0, snd.crunch.Length)], at, 0.7f);
                }
                if (e.A == me && tool.behaviour == ToolBehaviour.Dig) cameraFollow.Shake(0.04f, 0.06f);
                break;
            }
            case EventKind.IceChipped:
            {
                var at = new Vector2(e.X + 0.5f, e.Y + 0.5f);
                FxAnim.Spawn(iceShards != null ? iceShards : sparkle, at);
                if (e.B == 1) FxAnim.Spawn(snowPuff, at);
                Play(e.B == 1 ? snd?.iceBreak : snd?.iceChip, at, 0.8f);
                if (e.A == me) cameraFollow.Shake(e.B == 1 ? 0.08f : 0.03f, 0.08f);
                break;
            }
            case EventKind.LootPicked:
            {
                var at = new Vector2(e.X, e.Y);
                FxAnim.Spawn(sparkle, at);
                Play(snd?.coin, at, 0.7f);
                if (e.A == me)
                {
                    var kind = e.C >= 0 && e.C < lib.loot.Count ? lib.loot[e.C].displayName : "Something";
                    ui.Toast($"{kind}: +${e.B} (in your pocket)");
                }
                break;
            }
            case EventKind.Banked:
            {
                AudioManager.Current?.Play(snd?.payout, 0.8f);
                var who = e.A == me ? "You" : s.Players[e.A].Name;
                ui.Toast($"{who} banked ${e.B} for the crew");
                break;
            }
            case EventKind.Boarded:
                if (e.B >= 0 && (e.A == me || e.B == me))
                    ui.Toast(e.A == me ? $"You hop into {s.Players[e.B].Name}'s plow truck" : $"{s.Players[e.A].Name} rides along");
                break;
            case EventKind.DeviceFound:
            {
                var d = s.Device(e.A);
                var at = new Vector2(e.X, e.Y);
                FxAnim.Spawn(sparkle, at);
                Play(snd?.digUp, at);
                if (d != null) ui.Toast("Found: " + lib.devices[d.Spec].displayName + (d.IsKey ? " (it has a password fragment!)" : ""));
                break;
            }
            case EventKind.DevicePicked:
                if (e.B == me) Play(snd?.pickup);
                break;
            case EventKind.DeviceDropped:
                Play(snd?.drop, 0.6f);
                break;
            case EventKind.Cracked:
            {
                var d = s.Device(e.A);
                if (AudioManager.Current != null && snd != null)
                    AudioManager.Current.Play(snd.payout, 0.9f, 0f);
                string text = $"Cracked: +{e.B} cash  +{e.C} data";
                if (d != null && d.IsKey) text += "  · password fragment!";
                ui.Toast(text);
                break;
            }
            case EventKind.Bought:
                Play(snd?.buy);
                ui.Toast("Bought: " + lib.tools[e.A].displayName);
                break;
            case EventKind.FileUnlocked:
                Play(snd?.fileUnlocked, 0.7f);
                ui.Toast("New file: " + lib.files[e.A].title + " (read it in the van)");
                break;
            case EventKind.GateOpened:
                Play(snd?.gateOpen);
                var spec = s.DistrictSpec;
                ui.Banner(spec != null && spec.HasWeatherMachine ? "Admin login found" : "Password complete!",
                    spec != null && spec.HasWeatherMachine ? "The weather machine is unlocked." : "The gate to the next district is open.");
                break;
            case EventKind.ClearBonus:
                Play(snd?.payout);
                ui.Banner("District cleared: 100%", $"Bonus: +{e.A} cash");
                break;
            case EventKind.SnowballHit:
            {
                var target = s.Players[e.B];
                var from = s.Players[e.A];
                if (e.A != me) ui.ThrowVisual(new Vector2(from.X, from.Y), new Vector2(target.X, target.Y));
                FxAnim.Spawn(snowPuff, new Vector2(target.X, target.Y + 0.4f));
                Play(snd?.snowballHit, new Vector2(target.X, target.Y));
                if (e.B == me) cameraFollow.Shake(0.12f, 0.15f);
                break;
            }
            case EventKind.Buried:
                Play(snd?.buryThump, new Vector2(s.Players[e.A].X, s.Players[e.A].Y));
                if (e.A == me) ui.Banner("Buried!", "Mash SPACE to dig out");
                break;
            case EventKind.Popup:
                Play(snd?.popup);
                if (e.A == me) ui.ShowPopupPrank(s.Players[e.B].Name);
                break;
            case EventKind.Ringtone:
                Play(snd?.ringtone, new Vector2(s.Players[e.A].X, s.Players[e.A].Y));
                break;
            case EventKind.Scramble:
                if (e.A == me) ui.Toast("Your controls are scrambled!");
                break;
            case EventKind.DroneLaunched:
            {
                var p = s.Players[e.A];
                var at = new Vector2(p.X, p.Y + 0.5f);
                if (e.B == 0)
                {
                    FxAnim.Spawn(radar, at);
                    if (e.A == me) ui.Toast("Snow drone up: it clears the snow around you");
                }
                else
                {
                    FxAnim.Spawn(smoke, at);
                    if (e.A == me) ui.Toast("Snow drone landed");
                }
                break;
            }
            case EventKind.Salted:
                FxAnim.Spawn(salt, new Vector2(e.X + 0.5f, e.Y + 0.6f));
                break;
            case EventKind.Placed:
                FxAnim.Spawn(signal, new Vector2(e.X, e.Y + 0.8f));
                FxAnim.Spawn(sparkle, new Vector2(e.X, e.Y + 0.3f));
                break;
            case EventKind.HackOn:
                ui.Toast(lib.tools[e.A].displayName + " is running");
                Play(snd?.meltHiss);
                break;
            case EventKind.Sprinkler:
                Play(snd?.meltHiss);
                for (int k = 0; k < 8; k++) FxAnim.Spawn(water, new Vector2(e.X + 0.5f, e.Y + 0.5f) + Random.insideUnitCircle * 2.5f);
                for (int k = 0; k < 4; k++) FxAnim.Spawn(sparkle, new Vector2(e.X + 0.5f, e.Y + 0.5f) + Random.insideUnitCircle * 2.5f);
                break;
            case EventKind.Ending:
                ui.PlayEnding(e.A, snowView);
                break;
            case EventKind.Toast:
                ui.Toast(ToastText((ToastId)e.A, e.B, s));
                break;
        }
    }

    /// <summary>What each tool's hit looks like: the shovel scoops, the blower and plow throw chunks, the salt rains
    /// grains (its own event), the flamethrower burns and melts.</summary>
    void ToolLooks(ToolDef tool, PlayerState by, Vector2 at, Vector2 dir)
    {
        switch (tool.behaviour)
        {
            case ToolBehaviour.Flame:
                FxAnim.Spawn(fire, at);
                FxAnim.Spawn(steam, at + Random.insideUnitCircle * 0.3f);
                if (by != null)
                {
                    // A tongue of fire from the nozzle to the tile.
                    var from = new Vector2(by.X, by.Y + 0.4f);
                    FxAnim.Spawn(fire, Vector2.Lerp(from, at, 0.5f));
                }
                break;
            case ToolBehaviour.Blower:
            {
                FxAnim.Spawn(snowPuff, at);
                int far = Mathf.Max(1, tool.throwDistance);
                for (int k = 0; k < 3; k++)
                {
                    var land = at + dir * far + Random.insideUnitCircle * 0.6f;
                    FxAnim.Throw(snowChunk, at, land, 0.25f + 0.05f * far + k * 0.04f, 0.6f + k * 0.25f);
                }
                break;
            }
            case ToolBehaviour.Plow:
            {
                FxAnim.Spawn(snowPuff, at);
                var side = new Vector2(-dir.y, dir.x) * (Random.value < 0.5f ? 1f : -1f);
                FxAnim.Throw(snowChunk, at, at + side * 1.4f + dir * 0.6f, 0.3f, 0.5f);
                if (by != null && Random.value < 0.5f) FxAnim.Spawn(smoke, new Vector2(by.X, by.Y + 0.6f) - dir * 0.8f);
                break;
            }
            default:
            {
                FxAnim.Spawn(snowPuff, at);
                // The scoop: a chunk tossed off to the side.
                var side = dir.x != 0 ? new Vector2(0, Random.value < 0.5f ? 0.7f : -0.7f) : new Vector2(Random.value < 0.5f ? 0.7f : -0.7f, 0);
                FxAnim.Throw(snowChunk, at, at + side + dir * 0.3f, 0.22f, 0.5f);
                break;
            }
        }
    }

    /// <summary>The effects that run on their own: booster waves, heaters warming the streets, plow bots and snow drones digging.</summary>
    void Update()
    {
        var session = Session.Current;
        var s = session?.State;
        if (s?.Grid == null) return;
        float now = Time.time;
        if (now >= nextBooster)
        {
            nextBooster = now + boosterPulseSeconds;
            foreach (var b in s.Boosters) FxAnim.Spawn(signal, new Vector2(b.X, b.Y + 0.8f));
        }
        if (s.HeatersOn && s.HeatersLeft > 0 && now >= nextHeat && s.DistrictSpec?.Street != null)
        {
            nextHeat = now + heaterPulseSeconds;
            var g = s.Grid;
            var street = s.DistrictSpec.Street;
            var cam = (Vector2)cameraFollow.transform.position;
            for (int tries = 0; tries < 12; tries++)
            {
                int x = Mathf.FloorToInt(cam.x + Random.Range(-12f, 12f)), y = Mathf.FloorToInt(cam.y + Random.Range(-7f, 7f));
                if (!g.IsInside(x, y) || !street[g.Index(x, y)]) continue;
                FxAnim.Spawn(heat, new Vector2(x + 0.5f, y + 0.5f));
                if (g.Get(x, y) > 0 && Random.value < 0.4f) FxAnim.Spawn(steam, new Vector2(x + 0.5f, y + 0.7f));
                break;
            }
        }
        if (s.Bots.Count > 0 && now >= nextBot)
        {
            nextBot = now + botPuffSeconds;
            foreach (var b in s.Bots)
            {
                int bx = Mathf.FloorToInt(b.X), by = Mathf.FloorToInt(b.Y);
                if (s.Grid.Get(bx, by) > 0)
                {
                    FxAnim.Spawn(snowPuff, new Vector2(b.X, b.Y));
                    FxAnim.Throw(snowChunk, new Vector2(b.X, b.Y), new Vector2(b.X + Random.Range(-0.9f, 0.9f), b.Y + Random.Range(-0.4f, 0.6f)), 0.25f, 0.5f);
                }
                else if (Random.value < 0.3f) FxAnim.Spawn(smoke, new Vector2(b.X, b.Y + 0.4f));
            }
        }
        if (s.Drones.Count > 0 && now >= nextDrone)
        {
            nextDrone = now + botPuffSeconds;
            foreach (var d in s.Drones)
            {
                int dx = Mathf.FloorToInt(d.X), dy = Mathf.FloorToInt(d.Y);
                if (s.Grid.Get(dx, dy) > 0)
                {
                    FxAnim.Spawn(snowPuff, new Vector2(d.X, d.Y));
                    FxAnim.Throw(snowChunk, new Vector2(d.X, d.Y), new Vector2(d.X + Random.Range(-0.9f, 0.9f), d.Y + Random.Range(-0.4f, 0.6f)), 0.25f, 0.5f);
                }
            }
        }
    }

    static string ToastText(ToastId id, int value, GameState s)
    {
        string who = value >= 0 && value < GameState.MaxPlayers ? s.Players[value].Name : "";
        switch (id)
        {
            case ToastId.PlayerJoined: return who + " joined the crew";
            case ToastId.PlayerLeft: return "A player left the crew";
            case ToastId.Saved: return "Game saved";
            default: return id.ToString();
        }
    }
}
