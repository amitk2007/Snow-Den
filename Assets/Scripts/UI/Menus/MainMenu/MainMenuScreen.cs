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
        page.anchorMin = page.anchorMax = new Vector2(0.5f, 0.45f);
        page.sizeDelta = new Vector2(760, 760);
        var col = kit.Column(panel.transform, 12, TextAnchor.UpperCenter, 30);
        UiKit.Fill(col);
        if (logo != null)
        {
            var l = kit.Icon(col, logo, 0);
            UiKit.Size(l.gameObject, 512, 128);
            l.preserveAspect = true;
        }
        else kit.Label(col, "SNOW-DEN", 64, kit.textColour, TextAnchor.MiddleCenter);
        kit.Label(col, title, 24, kit.mutedColour, TextAnchor.MiddleCenter);
        return col;
    }

    void ShowHome()
    {
        var col = Page("Clear the snow. Find the devices. Crack the mystery.");
        var session = Session.Current;
        if (SaveSystem.Exists)
            kit.Button(col, "Continue  (" + SaveSystem.Describe() + ")", () => session.StartGame(false, false, true), 560);
        kit.Button(col, "New game (solo)", () => ConfirmNew(() => session.StartGame(false, false, false)), 560);
        kit.Button(col, "Host a crew", ShowHost, 560);
        kit.Button(col, "Join a crew", ShowJoin, 560);
        kit.Button(col, "Settings", ShowSettings, 560);
        kit.Button(col, "Quit", Application.Quit, 560);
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
        kit.Button(col, "Yes, start a new game", () => { SaveSystem.Delete(); start(); }, 560);
        kit.Button(col, "Back", ShowHome, 560);
    }

    void ShowHost()
    {
        var col = Page("Host: your friends join your game. Up to four players.");
        var session = Session.Current;
        bool save = SaveSystem.Exists;
        if (SteamService.Ready)
        {
            if (save) kit.Button(col, "Host on Steam (continue save)", () => session.StartGame(true, true, true), 560);
            kit.Button(col, "Host on Steam (new game)", () => ConfirmNew(() => session.StartGame(true, true, false)), 560);
            kit.Label(col, "Invite friends from the pause menu or the Steam overlay.", 18, kit.mutedColour, TextAnchor.MiddleCenter);
        }
        else kit.Label(col, "Steam is not running: hosting on this network instead.", 18, kit.mutedColour, TextAnchor.MiddleCenter);
        if (save) kit.Button(col, "Host on this network (continue save)", () => session.StartGame(true, false, true), 560);
        kit.Button(col, "Host on this network (new game)", () => ConfirmNew(() => session.StartGame(true, false, false)), 560);
        kit.Button(col, "Back", ShowHome, 560);
        error = kit.Label(col, "", 20, kit.warnColour, TextAnchor.MiddleCenter);
    }

    void ShowJoin()
    {
        var col = Page("Join: accept a Steam invite, or type the host's address.");
        var session = Session.Current;
        if (SteamService.Ready)
            kit.Label(col, "Steam: accept your friend's invite from the Steam overlay.", 20, kit.mutedColour, TextAnchor.MiddleCenter);
        var input = kit.Input(col, PlayerPrefs.GetString(PrefsKeys.JoinAddress, "127.0.0.1"), 560);
        kit.Button(col, "Join on this network", () =>
        {
            PlayerPrefs.SetString(PrefsKeys.JoinAddress, input.text);
            session.JoinLocal(input.text.Trim());
        }, 560);
        kit.Button(col, "Back", ShowHome, 560);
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
