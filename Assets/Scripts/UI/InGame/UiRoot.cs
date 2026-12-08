using System;
using System.Collections;
using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The Game scene's canvas: owns the HUD and opens one modal screen at a time (van, pause, settings, pranks, ending).
/// While a modal is open, gameplay input is ignored.
/// </summary>
public class UiRoot : MonoBehaviour
{
    [SerializeField] private UiKit kit;
    [SerializeField] private Hud hud;
    [SerializeField] private RectTransform modalLayer;
    [SerializeField] private RectTransform popupLayer;
    [SerializeField] private FxAnim snowball;
    [SerializeField] private Sprite white;
    [SerializeField] private MinigameWindow minigame;

    RectTransform modal;
    Action refresh;
    int refreshVersion = -1;
    bool endingPlaying;

    public bool BlocksGameplay => modal != null || popupLayer.childCount > 0 || endingPlaying || (minigame != null && minigame.IsOpen);

    public void Toast(string text) => hud.Toast(text);
    public void Banner(string title, string sub) => hud.ShowBanner(title, sub);

    public void ThrowVisual(Vector2 from, Vector2 to)
    {
        FxAnim.Throw(snowball, from + new Vector2(0, 0.5f), to + new Vector2(0, 0.4f), Vector2.Distance(from, to) / 14f);
    }

    void Update()
    {
        var s = Session.Current?.State;
        if (modal != null && refresh != null && s != null && s.Version != refreshVersion)
        {
            refreshVersion = s.Version;
            refresh();
        }
        if (modal != null && GameInput.UI.FindAction("Cancel").WasPressedThisFrame() && !endingPlaying)
        {
            // Esc is also Pause; the controller toggles. Nothing here.
        }
    }

    // ------------------------------------------------------------------ modal frame

    RectTransform OpenModal(string title, float width, float height, Action<RectTransform> build, bool closable = true)
    {
        CloseModal();
        var dim = new GameObject("Modal", typeof(RectTransform), typeof(Image));
        dim.transform.SetParent(modalLayer, false);
        UiKit.Fill((RectTransform)dim.transform);
        var img = dim.GetComponent<Image>();
        img.sprite = white;
        img.color = new Color(0.08f, 0.07f, 0.12f, 0.6f);
        modal = (RectTransform)dim.transform;

        var panel = kit.Panel(modal);
        var pr = (RectTransform)panel.transform;
        pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f);
        pr.sizeDelta = new Vector2(width, height);
        var col = kit.Column(panel.transform, 10, TextAnchor.UpperCenter, 24);
        UiKit.Fill(col);
        var head = kit.Row(col, 10, TextAnchor.MiddleCenter);
        kit.Label(head, title, 34, kit.textColour, TextAnchor.MiddleLeft, width - (closable ? 200 : 60));
        if (closable) kit.Button(head, "Close", CloseModal, 120, 44);
        var body = kit.Column(col, 8, TextAnchor.UpperCenter);
        UiKit.Size(body.gameObject, width - 48, height - 110);
        build(body);
        return body;
    }

    public void CloseModal()
    {
        if (modal != null) Destroy(modal.gameObject);
        modal = null;
        refresh = null;
    }

    // ------------------------------------------------------------------ pause

    public void TogglePause()
    {
        if (endingPlaying) return;
        if (minigame != null && minigame.IsOpen)
        {
            minigame.Leave(); // Esc in a mini-game leaves it; the device waits in the van
            return;
        }
        if (modal != null)
        {
            CloseModal();
            return;
        }
        var session = Session.Current;
        OpenModal("Paused", 760, 860, body =>
        {
            kit.Button(body, "Resume", CloseModal, 460);
            kit.Button(body, "Settings", OpenSettings, 460);
            if (session.Role == SessionRole.Host && session.IsSteamHost)
                kit.Button(body, "Invite friends (Steam)", OpenCrew, 460);
            if (session.Role == SessionRole.Host || session.Role == SessionRole.Solo)
            {
                var pranks = kit.Button(body, "", null, 460);
                void Label() => pranks.Label.text = "Pranks: " + (session.State.PranksOn ? "on" : "off");
                pranks.Button.onClick.AddListener(() => { session.SetPranks(!session.State.PranksOn); Label(); });
                Label();
                kit.Button(body, "Save", () => { session.Save(); Toast("Game saved"); }, 460);
            }
            string players = "";
            foreach (var p in session.State.Players) if (p.Active) players += (players.Length > 0 ? ", " : "") + p.Name;
            kit.Label(body, "Crew: " + players, 20, kit.mutedColour, TextAnchor.MiddleCenter);
            if (session.Role == SessionRole.Host)
                kit.Label(body, session.IsSteamHost ? "Hosting on Steam" : $"Hosting on this network, port {session.Config.localPort}", 18, kit.mutedColour, TextAnchor.MiddleCenter);
            kit.Button(body, session.Role == SessionRole.Client ? "Leave game" : "Save and quit to menu", () => session.Leave(), 460);
        });
    }

    /// <summary>The Steam crew window: online friends with Invite buttons.</summary>
    public void OpenCrew()
    {
        OpenModal("Crew", 1000, 780, body => CrewWindow.Build(kit, body, true, OpenCrew));
    }

    void OpenSettings()
    {
        OpenModal("Settings", 1100, 860, body => SettingsScreen.Build(kit, body, OpenSettings));
    }

    // ------------------------------------------------------------------ van

    /// <summary>The van holds files and hacks; tools are bought at the Shop building (the van keeps a shop tab only
    /// in a district without one).</summary>
    public void OpenVan() => OpenVanTab(HasShopBuilding ? 1 : 0);

    static bool HasShopBuilding => Session.Current?.State?.DistrictSpec?.HasShop ?? false;

    /// <summary>The Shop building: every tool for sale.</summary>
    public void OpenShop()
    {
        var session = Session.Current;
        OpenModal("Shop", 1300, 900, body =>
        {
            kit.Label(body, "Pay from your pocket first, then from the crew's bank. Everything you buy is for the whole crew.", 20, kit.mutedColour, TextAnchor.MiddleCenter);
            var content = kit.List(body, 1240, 680);
            refresh = () =>
            {
                UiKit.Clear(content);
                VanScreens.Shop(kit, content, session);
            };
            refreshVersion = -1;
        });
    }

    void OpenVanTab(int tab)
    {
        var session = Session.Current;
        if (session.IsAuthority) session.Save();
        OpenModal("The van", 1300, 860, body =>
        {
            var tabs = kit.Row(body, 8, TextAnchor.MiddleCenter);
            if (!HasShopBuilding) kit.Button(tabs, tab == 0 ? "> Shop <" : "Shop", () => OpenVanTab(0), 240);
            kit.Button(tabs, tab == 1 ? "> Files <" : "Files", () => OpenVanTab(1), 240);
            kit.Button(tabs, tab == 2 ? "> Hacks <" : "Hacks", () => OpenVanTab(2), 240);
            var content = kit.List(body, 1240, 640);
            refresh = () =>
            {
                UiKit.Clear(content);
                if (tab == 0) VanScreens.Shop(kit, content, session);
                else if (tab == 1) VanScreens.Files(kit, content, session, ShowFile);
                else VanScreens.Hacks(kit, content, session);
            };
            refreshVersion = -1;
        });
    }

    void ShowFile(int file)
    {
        var f = Session.Current.Library.files[file];
        OpenModal(f.title, 900, 600, body =>
        {
            var screen = kit.Panel(body, true);
            UiKit.Size(screen.gameObject, 820, 380);
            var t = kit.Label(screen.transform, f.body + (string.IsNullOrEmpty(f.fragment) ? "" : "\n\nFRAGMENT: " + f.fragment), 24, kit.dataColour, TextAnchor.UpperLeft);
            var rt = UiKit.Fill((RectTransform)t.transform);
            rt.offsetMin = new Vector2(20, 20);
            rt.offsetMax = new Vector2(-20, -20);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            kit.Button(body, "Back to files", () => OpenVanTab(1), 300);
        });
    }

    // ------------------------------------------------------------------ pranks

    public void OpenPranks()
    {
        var session = Session.Current;
        var s = session.State;
        OpenModal("Pranks", 900, 620, body =>
        {
            if (!s.PranksOn)
            {
                kit.Label(body, "The host turned pranks off.", 24, kit.mutedColour, TextAnchor.MiddleCenter);
                return;
            }
            bool laptop = false;
            foreach (var t in session.Library.tools)
                if (t.behaviour == ToolBehaviour.Cracker && t.crackSlots > 1 && s.Owned[session.Library.tools.IndexOf(t)]) laptop = true;
            bool drone = s.Has(ToolBehaviour.Drone);
            int shown = 0;
            for (int i = 0; i < GameState.MaxPlayers; i++)
            {
                var p = s.Players[i];
                if (!p.Active || i == session.LocalId) continue;
                shown++;
                int target = i;
                var row = kit.Row(body, 8, TextAnchor.MiddleCenter);
                kit.Label(row, p.Name, 24, kit.textColour, TextAnchor.MiddleLeft, 200);
                var b1 = kit.Button(row, "Fake pop-up", () => { session.Prank(PrankKind.Popup, target); CloseModal(); }, 200);
                b1.Interactable = laptop;
                var b2 = kit.Button(row, "Ringtone", () => { session.Prank(PrankKind.Ringtone, target); CloseModal(); }, 180);
                b2.Interactable = laptop;
                var b3 = kit.Button(row, "Scramble", () => { session.Prank(PrankKind.Scramble, target); CloseModal(); }, 180);
                b3.Interactable = drone;
            }
            if (shown == 0) kit.Label(body, "No one else is here. Invite friends from the pause menu.", 22, kit.mutedColour, TextAnchor.MiddleCenter);
            kit.Label(body, "Snowballs: right mouse button. Pop-up and ringtone need the laptop; scramble needs the drone.", 18, kit.mutedColour, TextAnchor.MiddleCenter);
        });
    }

    public void ShowPopupPrank(string from)
    {
        var go = new GameObject("Popup", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(popupLayer, false);
        UiKit.Fill((RectTransform)go.transform);
        var bg = go.GetComponent<Image>();
        bg.sprite = white;
        bg.color = new Color(0.1f, 0.15f, 0.5f, 0.92f);
        var panel = kit.Panel(go.transform);
        var pr = (RectTransform)panel.transform;
        pr.anchorMin = pr.anchorMax = new Vector2(UnityEngine.Random.Range(0.35f, 0.65f), UnityEngine.Random.Range(0.35f, 0.65f));
        pr.sizeDelta = new Vector2(760, 380);
        var col = kit.Column(panel.transform, 12, TextAnchor.MiddleCenter, 24);
        UiKit.Fill(col);
        kit.Label(col, "!! WARNING !!", 40, kit.warnColour, TextAnchor.MiddleCenter);
        kit.Label(col, "Your shovel has 47 viruses.\nClick to download more RAM.", 26, kit.textColour, TextAnchor.MiddleCenter);
        kit.Label(col, "(a prank from " + from + ")", 18, kit.mutedColour, TextAnchor.MiddleCenter);
        kit.Button(col, "OK OK OK", () => Destroy(go), 300);
    }

    // ------------------------------------------------------------------ ending

    public void OpenEndingChoice()
    {
        var session = Session.Current;
        OpenModal("The weather machine", 1000, 560, body =>
        {
            kit.Label(body, "STORM-O-MATIC 3000 · status: BLIZZARD (running since someone left it on)\nTwo buttons. One is very tempting.", 22, kit.textColour, TextAnchor.MiddleCenter);
            kit.Button(body, "OFF", () => { session.ChooseEnding(0); CloseModal(); }, 420, 60);
            kit.Button(body, "AIM ELSEWHERE", () => { session.ChooseEnding(1); CloseModal(); }, 420, 60);
        });
    }

    public void PlayEnding(int choice, SnowView snowView)
    {
        if (endingPlaying) return;
        StartCoroutine(EndingRoutine(choice, snowView));
    }

    IEnumerator EndingRoutine(int choice, SnowView snowView)
    {
        endingPlaying = true;
        CloseModal();
        AudioManager.Current?.PlayMusic(AudioManager.Current.Library.endingMusic);
        if (choice == 0)
        {
            snowView.MeltAll(6f);
            hud.ShowBanner("Off.", "The clouds thin out. Drip... drip... the whole town melts.", 7f);
            yield return new WaitForSeconds(7.5f);
        }
        else
        {
            hud.ShowBanner("Aim elsewhere.", "The storm swings north, towards the next town. Somewhere, a van starts its engine.", 7f);
            yield return new WaitForSeconds(7.5f);
        }
        if (Session.Current.IsAuthority) SaveSystem.Delete();

        OpenModal("Snow-Den", 1100, 860, body =>
        {
            string text = choice == 0
                ? "The town is green again. The crew cashed the last device,\nsold the shovels, and kept one dustpan for luck."
                : "Next stop: the next blizzard. The van is full of shovels,\nthe crew is full of snacks, and the job is never done.";
            kit.Label(body, text, 24, kit.textColour, TextAnchor.MiddleCenter);
            kit.Label(body, "\nA game by the Snow-Den crew\n\nArt: Kenney (CC0) and our own trial art\nSnow shader, sounds and music: made for this game\n\nThank you for playing!", 24, kit.mutedColour, TextAnchor.MiddleCenter);
            kit.Button(body, "Back to the main menu", () => Session.Current.Leave(), 420);
        }, false);
    }
}
