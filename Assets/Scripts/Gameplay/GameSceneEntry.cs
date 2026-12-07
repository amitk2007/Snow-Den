using UnityEngine;

/// <summary>
/// Editor convenience: pressing Play in the Game scene (not through the menu) starts a solo game in place, so the
/// scene can be tested on its own.
/// </summary>
[DefaultExecutionOrder(-5000)]
public class GameSceneEntry : MonoBehaviour
{
    void Awake()
    {
        var session = Session.Current;
        if (session != null && session.State == null) session.StartGame(false, false, false, false);
    }
}
