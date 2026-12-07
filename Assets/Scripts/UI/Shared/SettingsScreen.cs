using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The settings screen, shared by the main menu and the pause menu: display, audio, controls (rebinding) and screen
/// shake. Every change is applied and saved at once.
/// </summary>
public static class SettingsScreen
{
    static readonly string[] ModeNames = { "Borderless fullscreen", "Fullscreen", "Windowed" };
    static readonly FullScreenMode[] Modes = { FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen, FullScreenMode.Windowed };
    static readonly int[] Caps = { 0, 30, 60, 120, 144, 240 };
    static InputActionRebindingExtensions.RebindingOperation rebind;

    public static void Build(UiKit kit, RectTransform body, Action reopen)
    {
        var list = kit.List(body, 1040, 700);

        kit.Label(list, "Display", 26, kit.cashColour);
        var resolutions = DisplaySettings.Resolutions();
        int res = DisplaySettings.ResolutionIndex(resolutions);
        Cycle(kit, list, "Resolution", resolutions.ConvertAll(r => $"{r.width} x {r.height}").ToArray(), res, i =>
        {
            PlayerPrefs.SetString(PrefsKeys.Resolution, $"{resolutions[i].width}x{resolutions[i].height}");
            DisplaySettings.Apply();
        });
        Cycle(kit, list, "Window", ModeNames, PlayerPrefs.GetInt(PrefsKeys.WindowMode, 0), i =>
        {
            PlayerPrefs.SetInt(PrefsKeys.WindowMode, i);
            DisplaySettings.Apply();
        });
        Cycle(kit, list, "V-Sync", new[] { "On", "Off" }, PlayerPrefs.GetInt(PrefsKeys.VSync, 1) == 1 ? 0 : 1, i =>
        {
            PlayerPrefs.SetInt(PrefsKeys.VSync, i == 0 ? 1 : 0);
            DisplaySettings.Apply();
        });
        var capNames = Array.ConvertAll(Caps, c => c == 0 ? "No limit" : c + " fps");
        Cycle(kit, list, "Frame cap (V-Sync off)", capNames, Mathf.Max(0, Array.IndexOf(Caps, PlayerPrefs.GetInt(PrefsKeys.FrameCap, 0))), i =>
        {
            PlayerPrefs.SetInt(PrefsKeys.FrameCap, Caps[i]);
            DisplaySettings.Apply();
        });
        Cycle(kit, list, "Quality", QualitySettings.names, PlayerPrefs.GetInt(PrefsKeys.Quality, QualitySettings.GetQualityLevel()), i =>
        {
            PlayerPrefs.SetInt(PrefsKeys.Quality, i);
            DisplaySettings.Apply();
        });

        kit.Label(list, "Audio", 26, kit.cashColour);
        Volume(kit, list, "Master", PrefsKeys.MasterVolume, 0.8f);
        Volume(kit, list, "Music", PrefsKeys.MusicVolume, 0.5f);
        Volume(kit, list, "Sounds", PrefsKeys.SfxVolume, 0.8f);

        kit.Label(list, "Gameplay", 26, kit.cashColour);
        Cycle(kit, list, "Screen shake", new[] { "On", "Off" }, PlayerPrefs.GetInt(PrefsKeys.ScreenShake, 1) == 1 ? 0 : 1, i =>
        {
            PlayerPrefs.SetInt(PrefsKeys.ScreenShake, i == 0 ? 1 : 0);
            PlayerPrefs.Save();
        });

        kit.Label(list, "Controls (click, then press a key; Esc cancels)", 26, kit.cashColour);
        foreach (var action in GameInput.Player.actions)
        {
            if (action.name == "Aim") continue;
            for (int b = 0; b < action.bindings.Count; b++)
            {
                var binding = action.bindings[b];
                if (binding.isComposite) continue;
                int index = b;
                string name = binding.isPartOfComposite ? $"{action.name} {binding.name}" : action.name;
                var row = kit.Row(list, 12);
                kit.Label(row, name, 22, kit.textColour, TextAnchor.MiddleLeft, 420);
                var button = kit.Button(row, action.GetBindingDisplayString(index), null, 360);
                button.Button.onClick.AddListener(() => StartRebind(action, index, button, reopen));
            }
        }
        kit.Button(list, "Reset all controls", () =>
        {
            GameInput.ResetOverrides();
            reopen();
        }, 360);
    }

    static void StartRebind(InputAction action, int index, UiButton button, Action reopen)
    {
        rebind?.Cancel();
        button.Label.text = "Press a key...";
        bool wasEnabled = action.enabled;
        action.Disable();
        rebind = action.PerformInteractiveRebinding(index)
            .WithCancelingThrough("<Keyboard>/escape")
            .WithControlsExcluding("<Mouse>/position")
            .WithControlsExcluding("<Mouse>/delta")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(op =>
            {
                op.Dispose();
                rebind = null;
                if (wasEnabled) action.Enable();
                GameInput.SaveOverrides();
                reopen();
            })
            .OnCancel(op =>
            {
                op.Dispose();
                rebind = null;
                if (wasEnabled) action.Enable();
                reopen();
            })
            .Start();
    }

    static void Cycle(UiKit kit, Transform parent, string label, string[] options, int current, Action<int> set)
    {
        if (options.Length == 0) return;
        int at = Mathf.Clamp(current, 0, options.Length - 1);
        var row = kit.Row(parent, 12);
        kit.Label(row, label, 22, kit.textColour, TextAnchor.MiddleLeft, 420);
        UiButton value = null;
        kit.Button(row, "<", () => { at = (at + options.Length - 1) % options.Length; value.Label.text = options[at]; set(at); }, 60);
        value = kit.Button(row, options[at], () => { at = (at + 1) % options.Length; value.Label.text = options[at]; set(at); }, 420);
        kit.Button(row, ">", () => { at = (at + 1) % options.Length; value.Label.text = options[at]; set(at); }, 60);
    }

    static void Volume(UiKit kit, Transform parent, string label, string key, float fallback)
    {
        var row = kit.Row(parent, 12);
        kit.Label(row, label, 22, kit.textColour, TextAnchor.MiddleLeft, 420);
        int steps = Mathf.RoundToInt(PlayerPrefs.GetFloat(key, fallback) * 10);
        UiButton value = null;
        void Set(int s)
        {
            steps = Mathf.Clamp(s, 0, 10);
            value.Label.text = (steps * 10) + "%";
            PlayerPrefs.SetFloat(key, steps / 10f);
            PlayerPrefs.Save();
            AudioManager.Current?.ApplyVolumes();
        }
        kit.Button(row, "-", () => Set(steps - 1), 60);
        value = kit.Button(row, (steps * 10) + "%", null, 420);
        kit.Button(row, "+", () => Set(steps + 1), 60);
    }
}

/// <summary>Applies the saved display settings at start and after each change.</summary>
public static class DisplaySettings
{
    public static List<Resolution> Resolutions()
    {
        var list = new List<Resolution>();
        foreach (var r in Screen.resolutions)
        {
            if (list.Exists(x => x.width == r.width && x.height == r.height)) continue;
            list.Add(r);
        }
        if (list.Count == 0) list.Add(Screen.currentResolution);
        return list;
    }

    public static int ResolutionIndex(List<Resolution> list)
    {
        string saved = PlayerPrefs.GetString(PrefsKeys.Resolution, "");
        for (int i = 0; i < list.Count; i++)
            if ($"{list[i].width}x{list[i].height}" == saved) return i;
        for (int i = 0; i < list.Count; i++)
            if (list[i].width == Screen.width && list[i].height == Screen.height) return i;
        return list.Count - 1;
    }

    public static void Apply()
    {
        PlayerPrefs.Save();
        if (Application.isEditor) return; // the editor's Game view keeps its own size
        var list = Resolutions();
        var r = list[ResolutionIndex(list)];
        FullScreenMode[] modes = { FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen, FullScreenMode.Windowed };
        var mode = modes[Mathf.Clamp(PlayerPrefs.GetInt(PrefsKeys.WindowMode, 0), 0, 2)];
        if (mode == FullScreenMode.FullScreenWindow && !PlayerPrefs.HasKey(PrefsKeys.Resolution))
            r = Screen.currentResolution;
        Screen.SetResolution(r.width, r.height, mode);
        QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt(PrefsKeys.Quality, QualitySettings.GetQualityLevel()), 0, QualitySettings.names.Length - 1));
        QualitySettings.vSyncCount = PlayerPrefs.GetInt(PrefsKeys.VSync, 1);
        int cap = PlayerPrefs.GetInt(PrefsKeys.FrameCap, 0);
        Application.targetFrameRate = QualitySettings.vSyncCount == 0 && cap > 0 ? cap : -1;
    }
}
