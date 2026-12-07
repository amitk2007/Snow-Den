using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// The boot holder on the Boot scene's root: holds the game-wide assets and hands them to the systems before anything
/// else runs, then opens the main menu. Every dependency is wired here in the Inspector; nothing is searched for.
/// </summary>
[DefaultExecutionOrder(-10000)]
public class GameBoot : MonoBehaviour
{
    [SerializeField] private GameConfig config;
    [SerializeField] private InputActionAsset controls;
    [SerializeField] private ContentLibrary content;
    [SerializeField] private AudioLibrary audioLibrary;
    [SerializeField] private Session session;
    [SerializeField] private AudioManager audioManager;

    static GameBoot instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        GameAssets.Set(config, controls);
        GameInput.Init(controls);
        DontDestroyOnLoad(gameObject);
        audioManager.Init(audioLibrary);
        session.Init(content, config);
        DisplaySettings.Apply();
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == SceneNames.Boot) SceneManager.LoadScene(SceneNames.MainMenu);
    }

#if UNITY_EDITOR
    /// <summary>Editor only: pressing Play in any scene other than Boot first loads the boot holder.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void EditorBoot()
    {
        string active = SceneManager.GetActiveScene().name;
        if (active == SceneNames.Boot || instance != null) return;
        var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameBoot>(AssetPaths.BootPrefab);
        if (prefab == null) return;
        Instantiate(prefab);
    }

#endif
}
