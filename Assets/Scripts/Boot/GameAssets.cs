using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The game-wide assets, set by <see cref="GameBoot"/> first thing. In the editor, a scene played without the boot
/// scene falls back to loading them from their fixed paths; in a build that fallback is off and the boot scene is
/// required.
/// </summary>
public static class GameAssets
{
    private static GameConfig config;
    private static InputActionAsset controls;

    public static GameConfig Config
    {
        get
        {
#if UNITY_EDITOR
            if (config == null)
            {
                config = UnityEditor.AssetDatabase.LoadAssetAtPath<GameConfig>(AssetPaths.GameConfig);
            }
#endif
            return config;
        }
    }

    public static InputActionAsset Controls
    {
        get
        {
#if UNITY_EDITOR
            if (controls == null)
            {
                controls = UnityEditor.AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPaths.Controls);
            }
#endif
            return controls;
        }
    }

    public static void Set(GameConfig gameConfig, InputActionAsset controlsAsset)
    {
        config = gameConfig;
        controls = controlsAsset;
    }
}
