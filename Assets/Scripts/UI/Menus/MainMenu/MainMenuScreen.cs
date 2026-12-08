using UnityEngine;
using UnityEngine.UI;

/// <summary>The main menu: continue, new game, host, join, settings, quit.</summary>
public class MainMenuScreen : MonoBehaviour
{
    [SerializeField] private UiKit kit;
    [SerializeField] private RectTransform root;
    [SerializeField] private Sprite logo;
    [SerializeField] private Sprite white;

    RectTransform page;
    Text error;

    void Start()
    {
        AudioManager.Current?.PlayMusic(AudioManager.Current.Library.menuMusic);
        ShowHome();
        if (TestLaunch.Pending) StartCoroutine(AutoStart());
    }

    // Two-player test on one PC: the host window starts a local-network crew, the other joins it (retrying while the
    // host is still starting).
    System.Collections.IEnumerator AutoStart()
    {
        TestLaunch.Pending = false;
        var session = Session.Current;
        yield return null;
        if (TestLaunch.Host)
        {
            session.StartGame(true, false, false);
            yield break;
        }
        // Connecting fails at once while the host window is still loading; try again for about a minute.
        for (int attempt = 0; attempt < 30; attempt++)
        {
            session.JoinLocal(TestLaunch.JoinAddress);
            if (string.IsNullOrEmpty(session.LastError)) yield break; // connected; the host's welcome loads the game
            yield return new WaitForSeconds(2f);
        }
    }

    void Update()
    {
        if (error != null && Session.Current != null) error.text = Session.Current.LastError;
    }

    RectTransform Page(string title)
    {
        if (page != null) Destroy(page.gameObject);
        var panel = kit.Panel(root);
        page = (RectTransform)panel.transform;
        page.anchorMin = page.anchorMax = new Vector2(0.5f, 0.5f);
        page.sizeDelta = new Vector2(1000, 1000);
        var col = kit.Column(panel.transform, 16, TextAnchor.UpperCenter, 36);
        UiKit.Fill(col);
        if (logo != null)
        {
            var l = kit.Icon(col, logo, 0);
            UiKit.Size(l.gameObject, 512, 128);
            l.preserveAspect = true;
        }
        else kit.Title(col, "SNOW-DEN", 128);
        var sub = kit.Label(col, title, 22, kit.mutedColour, TextAnchor.MiddleCenter);
        UiKit.Size(sub.gameObject, 900, -1);
        return col;
    }

    void ShowHome()
    {
        var col = Page("Clear the snow. Find the devices. Crack the mystery.");
        var session = Session.Current;
        if (SaveSystem.Exists)
            kit.BigButton(col, "Continue  (" + SaveSystem.Describe() + ")", () => session.StartGame(false, false, true));
        kit.BigButton(col, "New game (solo)", () => ConfirmNew(() => session.StartGame(false, false, false)));
        kit.BigButton(col, "Host a crew", ShowHost);
        kit.BigButton(col, "Join a crew", ShowJoin);
        kit.BigButton(col, "Settings", ShowSettings);
        kit.BigButton(col, "Quit", Application.Quit);
        error = kit.Label(col, "", 20, kit.warnColour, TextAnchor.MiddleCenter);
    }

    void ConfirmNew(System.Action start)
    {
        if (!SaveSystem.Exists)
        {
            start();
            return;
        }
        var col = Page("Start over? This replaces your saved game.");
        kit.BigButton(col, "Yes, start a new game", () => { SaveSystem.Delete(); start(); });
        kit.BigButton(col, "Back", ShowHome);
    }

    void ShowHost()
    {
        var col = Page("Host: your friends join your game. Up to four players.");
        var session = Session.Current;
        bool save = SaveSystem.Exists;
        if (SteamService.Ready)
        {
            if (save) kit.BigButton(col, "Host on Steam (continue save)", () => session.StartGame(true, true, true));
            kit.BigButton(col, "Host on Steam (new game)", () => ConfirmNew(() => session.StartGame(true, true, false)));
            kit.Label(col, "Then invite friends from the pause menu (Esc).", 18, kit.mutedColour, TextAnchor.MiddleCenter);
        }
        else kit.Label(col, "Steam is not running: hosting on this network instead.", 18, kit.mutedColour, TextAnchor.MiddleCenter);
        if (save) kit.BigButton(col, "Host on this network (continue save)", () => session.StartGame(true, false, true));
        kit.BigButton(col, "Host on this network (new game)", () => ConfirmNew(() => session.StartGame(true, false, false)));
        kit.BigButton(col, "Back", ShowHome);
        error = kit.Label(col, "", 20, kit.warnColour, TextAnchor.MiddleCenter);
    }

    void ShowJoin()
    {
        var col = Page("Join: accept a Steam invite, or type the host's address.");
        var session = Session.Current;
        if (SteamService.Ready) kit.BigButton(col, "Steam friends", ShowFriends);
        kit.Label(col, "Or on the same network, type the host's address:", 20, kit.mutedColour, TextAnchor.MiddleCenter);
        var input = kit.Input(col, PlayerPrefs.GetString(PrefsKeys.JoinAddress, "127.0.0.1"), 680);
        kit.BigButton(col, "Join on this network", () =>
        {
            PlayerPrefs.SetString(PrefsKeys.JoinAddress, input.text);
            session.JoinLocal(input.text.Trim());
        });
        kit.BigButton(col, "Back", ShowHome);
        error = kit.Label(col, "", 20, kit.warnColour, TextAnchor.MiddleCenter);
    }

    void ShowFriends()
    {
        var col = Page("Join a friend on Steam");
        CrewWindow.Build(kit, col, false, ShowFriends);
        kit.BigButton(col, "Back", ShowJoin);
        error = kit.Label(col, "", 20, kit.warnColour, TextAnchor.MiddleCenter);
    }

    void ShowSettings()
    {
        if (page != null) Destroy(page.gameObject);
        var panel = kit.Panel(root);
        page = (RectTransform)panel.transform;
        page.anchorMin = page.anchorMax = new Vector2(0.5f, 0.5f);
        page.sizeDelta = new Vector2(1100, 900);
        var col = kit.Column(panel.transform, 10, TextAnchor.UpperCenter, 24);
        UiKit.Fill(col);
        var head = kit.Row(col, 10, TextAnchor.MiddleCenter);
        kit.Label(head, "Settings", 34, kit.textColour, TextAnchor.MiddleLeft, 860);
        kit.Button(head, "Back", ShowHome, 160, 44);
        SettingsScreen.Build(kit, col, ShowSettings);
    }
}
