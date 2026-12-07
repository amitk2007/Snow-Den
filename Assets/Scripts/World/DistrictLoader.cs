using System.Collections;
using Core;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads the current district's scene on top of the Game scene and swaps it when the crew travels. Also sets the
/// camera bounds and the district music.
/// </summary>
public class DistrictLoader : MonoBehaviour
{
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private SnowView snowView;
    [SerializeField] private Hud hud;

    int loaded = -1;
    string loadedScene;
    bool busy;

    public DistrictScene Current { get; private set; }

    void Start()
    {
        if (Session.Current == null) return;
        Session.Current.GameEvent += OnEvent;
        Load(Session.Current.State.District);
    }

    void OnDestroy()
    {
        if (Session.Current != null) Session.Current.GameEvent -= OnEvent;
    }

    void OnEvent(GameEvent e)
    {
        if (e.Kind == EventKind.DistrictChanged) Load(e.A);
    }

    void Load(int index)
    {
        if (index < 0 || index == loaded || busy) return;
        StartCoroutine(LoadRoutine(index));
    }

    IEnumerator LoadRoutine(int index)
    {
        busy = true;
        var def = Session.Current.Library.districts[index];
        if (!string.IsNullOrEmpty(loadedScene))
        {
            var old = SceneManager.GetSceneByName(loadedScene);
            if (old.isLoaded) yield return SceneManager.UnloadSceneAsync(old);
        }
        yield return SceneManager.LoadSceneAsync(def.sceneName, LoadSceneMode.Additive);
        var scene = SceneManager.GetSceneByName(def.sceneName);
        Current = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.TryGetComponent(out DistrictScene ds)) Current = ds;
            // Walls, trees and cars block the player. The tilemap colliders in the imported scenes load without their
            // shapes; switching each one off and on makes it build them, then the merged collider is rebuilt.
            foreach (var tiles in root.GetComponentsInChildren<UnityEngine.Tilemaps.TilemapCollider2D>())
            {
                tiles.enabled = false;
                tiles.enabled = true;
            }
            foreach (var composite in root.GetComponentsInChildren<CompositeCollider2D>()) composite.GenerateGeometry();
        }
        loaded = index;
        loadedScene = def.sceneName;
        busy = false;

        snowView.Rebuild();
        cameraFollow.SetBounds(new Rect(0, 0, def.size.x, def.size.y));
        cameraFollow.SnapToTarget();
        AudioManager.Current?.PlayMusic(def.music);
        hud?.ShowBanner(def.displayName, def.intro);

        // Travelled while loading: catch up.
        int now = Session.Current.State.District;
        if (now != loaded) Load(now);
    }
}
