using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The boot holder on the Boot scene's root: holds the game-wide assets and hands them to the systems before anything
/// else runs. Every dependency is wired here in the Inspector; nothing is searched for.
/// </summary>
[DefaultExecutionOrder(-10000)]
public class GameBoot : MonoBehaviour
{
    [SerializeField] private GameConfig config;
    [SerializeField] private InputActionAsset controls;

    private void Awake()
    {
        GameAssets.Set(config, controls);
        GameInput.Init(controls);
        DontDestroyOnLoad(gameObject);
    }
}
