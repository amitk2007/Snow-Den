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
                var fx = tool.behaviour == ToolBehaviour.Flame ? steam : snowPuff;
                FxAnim.Spawn(fx, at);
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
                FxAnim.Spawn(e.B == 1 ? snowPuff : sparkle, at);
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
            case EventKind.DroneScan:
                if (e.A == me) ui.Toast("Drone scan: buried devices marked");
                break;
            case EventKind.HackOn:
                ui.Toast(lib.tools[e.A].displayName + " is running");
                Play(snd?.meltHiss);
                break;
            case EventKind.Sprinkler:
                Play(snd?.meltHiss);
                for (int k = 0; k < 6; k++) FxAnim.Spawn(steam, new Vector2(e.X + 0.5f, e.Y + 0.5f) + Random.insideUnitCircle * 2.5f);
                break;
            case EventKind.Ending:
                ui.PlayEnding(e.A, snowView);
                break;
            case EventKind.Toast:
                ui.Toast(ToastText((ToastId)e.A, e.B, s));
                break;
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
