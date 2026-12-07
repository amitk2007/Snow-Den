using UnityEngine;

/// <summary>
/// The Steam crew list: your online friends with an Invite button (when hosting) or a Join button (when they host).
/// Used by the pause menu and the Join page, so multiplayer works without the Steam overlay.
/// </summary>
public static class CrewWindow
{
    /// <param name="hosting">True in a hosted game: friends get Invite buttons. False on the Join page.</param>
    /// <param name="rebuild">Called to redraw the list (after an invite, or the Refresh button).</param>
    public static void Build(UiKit kit, RectTransform body, bool hosting, System.Action rebuild)
    {
        if (!SteamService.Ready)
        {
            kit.Label(body, "Steam is not running. Start Steam and restart the game to play with friends on Steam.", 22, kit.warnColour, TextAnchor.MiddleCenter);
            return;
        }
        if (hosting && !SteamService.HasLobby)
        {
            kit.Label(body, "Opening your crew on Steam...", 22, kit.mutedColour, TextAnchor.MiddleCenter);
            kit.Button(body, "Refresh", () => rebuild(), 260);
            return;
        }

        kit.Label(body, hosting
            ? "Invite friends: they get a Steam message and join your game when they accept."
            : "Friends hosting Snow-Den show a Join button. Or accept an invite they send you.", 20, kit.mutedColour, TextAnchor.MiddleCenter);
        var list = kit.List(body, 900, 420);
        int shown = 0;
        foreach (var f in SteamService.Friends())
        {
            if (!f.Online) continue;
            var row = kit.Row(list, 10, TextAnchor.MiddleLeft);
            string status = f.InMyCrew ? "in your crew" : f.InThisGame ? (f.Lobby != 0 ? "hosting Snow-Den" : "playing Snow-Den") : "online";
            kit.Label(row, f.Name, 24, kit.textColour, TextAnchor.MiddleLeft, 380);
            kit.Label(row, status, 18, f.InThisGame ? kit.dataColour : kit.mutedColour, TextAnchor.MiddleLeft, 250);
            var id = f.Id;
            var lobby = f.Lobby;
            if (hosting && !f.InMyCrew)
            {
                var b = kit.Button(row, "Invite", null, 200, 52);
                b.Button.onClick.AddListener(() =>
                {
                    b.Label.text = SteamService.Invite(id) ? "Sent" : "Failed";
                    b.Button.interactable = false;
                });
            }
            else if (!hosting && lobby != 0) kit.Button(row, "Join", () => SteamService.JoinLobby(lobby), 200, 52);
            shown++;
        }
        if (shown == 0) kit.Label(list, "No Steam friends are online right now.", 22, kit.mutedColour, TextAnchor.MiddleCenter);

        var buttons = kit.Row(body, 12, TextAnchor.MiddleCenter);
        kit.Button(buttons, "Refresh", () => rebuild(), 240);
        if (hosting) kit.Button(buttons, "Steam overlay", SteamService.OpenInviteDialog, 300);
    }
}
