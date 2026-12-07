using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The game's input. Uses a runtime copy of Controls.inputactions so rebinding never changes the asset in the repo;
/// rebinds are saved as override JSON in PlayerPrefs. Default keys are changed by editing the asset.
/// </summary>
public static class GameInput
{
    public static InputActionAsset Actions { get; private set; }

    public static InputActionMap Player { get; private set; }

    public static InputActionMap UI { get; private set; }

    public static bool IsReady
    {
        get { return Actions != null; }
    }

    /// <summary>Makes the runtime copy, loads saved rebinds and turns both maps on.</summary>
    public static void Init(InputActionAsset source)
    {
        if (Actions != null)
        {
            Actions.Disable();
            Object.Destroy(Actions);
        }

        Actions = Object.Instantiate(source);
        Player = Actions.FindActionMap(InputMaps.Player, throwIfNotFound: true);
        UI = Actions.FindActionMap(InputMaps.UI, throwIfNotFound: true);

        LoadOverrides();

        UI.Enable();
        Player.Enable();
    }

    /// <summary>Turns gameplay input off while a dialog is open, and back on after.</summary>
    public static void SetGameplayEnabled(bool isEnabled)
    {
        if (isEnabled)
        {
            Player.Enable();
        }
        else
        {
            Player.Disable();
        }
    }

    public static void SaveOverrides()
    {
        PlayerPrefs.SetString(PrefsKeys.InputOverrides, Actions.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();
    }

    public static void ResetOverrides()
    {
        Actions.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(PrefsKeys.InputOverrides);
        PlayerPrefs.Save();
    }

    private static void LoadOverrides()
    {
        string json = PlayerPrefs.GetString(PrefsKeys.InputOverrides, string.Empty);
        if (string.IsNullOrEmpty(json)) return;

        Actions.LoadBindingOverridesFromJson(json);
    }
}
