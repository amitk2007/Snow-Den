using System;
using UnityEngine;
#if !DISABLESTEAMWORKS
using Steamworks;
#endif

/// <summary>
/// Starts Steam if it is running and handles the friends-only lobby: hosting creates one, a friend's invite joins one.
/// Without Steam the game still runs; the menu then offers only the local (LAN) mode.
/// </summary>
public static class SteamService
{
    public static bool Ready { get; private set; }
    public static string PlayerName { get; private set; } = "Player";

    /// <summary>Raised on a client when a lobby was entered; the argument is the host's Steam ID.</summary>
    public static event Action<ulong> JoinHost;
    public static event Action LobbyReady;
    /// <summary>Raised when a lobby that was joined is not a Snow-Den crew; the argument says why.</summary>
    public static event Action<string> JoinFailed;

#if !DISABLESTEAMWORKS
    static CSteamID lobby;
    static Callback<GameLobbyJoinRequested_t> joinRequested;
    static Callback<LobbyEnter_t> lobbyEntered;
    static CallResult<LobbyCreated_t> lobbyCreated;
#endif

    public static void Init()
    {
#if !DISABLESTEAMWORKS
        if (Ready) return;
        try
        {
            if (!Packsize.Test() || !DllCheck.Test()) return;
            if (!SteamAPI.Init()) return;
            Ready = true;
            PlayerName = SteamFriends.GetPersonaName();
            joinRequested = Callback<GameLobbyJoinRequested_t>.Create(cb => SteamMatchmaking.JoinLobby(cb.m_steamIDLobby));
            lobbyEntered = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
            lobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
            // Started from a friend's invite while the game was closed: Steam passes the lobby on the command line.
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++)
                if (args[i] == "+connect_lobby" && ulong.TryParse(args[i + 1], out ulong id))
                    SteamMatchmaking.JoinLobby(new CSteamID(id));
        }
        catch (Exception e)
        {
            Debug.Log("Steam not available: " + e.Message);
            Ready = false;
        }
#endif
    }

    public static void Tick()
    {
#if !DISABLESTEAMWORKS
        if (Ready) SteamAPI.RunCallbacks();
#endif
    }

    public static void Shutdown()
    {
#if !DISABLESTEAMWORKS
        if (!Ready) return;
        LeaveLobby();
        SteamAPI.Shutdown();
        Ready = false;
#endif
    }

    public static void CreateLobby()
    {
#if !DISABLESTEAMWORKS
        if (!Ready) return;
        var call = SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, Core.GameState.MaxPlayers);
        lobbyCreated.Set(call);
#endif
    }

    public static void OpenInviteDialog()
    {
#if !DISABLESTEAMWORKS
        if (Ready && lobby.IsValid()) SteamFriends.ActivateGameOverlayInviteDialog(lobby);
#endif
    }

    /// <summary>A Steam friend as shown in the Crew window.</summary>
    public struct Friend
    {
        public ulong Id;
        public string Name;
        public bool Online;
        public bool InThisGame;   // playing Snow-Den right now
        public ulong Lobby;       // their crew's lobby when they host one (0 = none)
        public bool InMyCrew;
    }

    /// <summary>True once a hosted crew's lobby exists, so friends can be invited.</summary>
    public static bool HasLobby
    {
        get
        {
#if !DISABLESTEAMWORKS
            return Ready && lobby.IsValid();
#else
            return false;
#endif
        }
    }

    /// <summary>Steam friends, online first, those in Snow-Den at the top.</summary>
    public static System.Collections.Generic.List<Friend> Friends()
    {
        var list = new System.Collections.Generic.List<Friend>();
#if !DISABLESTEAMWORKS
        if (!Ready) return list;
        var members = new System.Collections.Generic.HashSet<ulong>();
        if (lobby.IsValid())
            for (int i = 0; i < SteamMatchmaking.GetNumLobbyMembers(lobby); i++)
                members.Add(SteamMatchmaking.GetLobbyMemberByIndex(lobby, i).m_SteamID);
        uint app = SteamUtils.GetAppID().m_AppId;
        int count = SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagImmediate);
        for (int i = 0; i < count; i++)
        {
            var id = SteamFriends.GetFriendByIndex(i, EFriendFlags.k_EFriendFlagImmediate);
            var state = SteamFriends.GetFriendPersonaState(id);
            var f = new Friend
            {
                Id = id.m_SteamID,
                Name = SteamFriends.GetFriendPersonaName(id),
                Online = state != EPersonaState.k_EPersonaStateOffline,
                InMyCrew = members.Contains(id.m_SteamID),
            };
            if (SteamFriends.GetFriendGamePlayed(id, out FriendGameInfo_t game) && game.m_gameID.AppID().m_AppId == app)
            {
                f.InThisGame = true;
                if (game.m_steamIDLobby.IsValid()) f.Lobby = game.m_steamIDLobby.m_SteamID;
            }
            list.Add(f);
        }
        list.Sort((a, b) =>
        {
            int ra = a.InThisGame ? 0 : a.Online ? 1 : 2, rb = b.InThisGame ? 0 : b.Online ? 1 : 2;
            return ra != rb ? ra.CompareTo(rb) : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        });
#endif
        return list;
    }

    /// <summary>Sends a friend a Steam invite to this crew (works without the overlay).</summary>
    public static bool Invite(ulong friend)
    {
#if !DISABLESTEAMWORKS
        if (!Ready || !lobby.IsValid()) return false;
        return SteamMatchmaking.InviteUserToLobby(lobby, new CSteamID(friend));
#else
        return false;
#endif
    }

    /// <summary>Joins the crew a friend is hosting.</summary>
    public static void JoinLobby(ulong lobbyId)
    {
#if !DISABLESTEAMWORKS
        if (Ready && lobbyId != 0) SteamMatchmaking.JoinLobby(new CSteamID(lobbyId));
#endif
    }

    public static void LeaveLobby()
    {
#if !DISABLESTEAMWORKS
        if (Ready && lobby.IsValid()) SteamMatchmaking.LeaveLobby(lobby);
        lobby = CSteamID.Nil;
#endif
    }

#if !DISABLESTEAMWORKS
    static void OnLobbyCreated(LobbyCreated_t cb, bool failure)
    {
        if (failure || cb.m_eResult != EResult.k_EResultOK) return;
        lobby = new CSteamID(cb.m_ulSteamIDLobby);
        SteamMatchmaking.SetLobbyData(lobby, "game", "snow-den");
        LobbyReady?.Invoke();
    }

    static void OnLobbyEntered(LobbyEnter_t cb)
    {
        lobby = new CSteamID(cb.m_ulSteamIDLobby);
        var owner = SteamMatchmaking.GetLobbyOwner(lobby);
        if (owner == SteamUser.GetSteamID()) return;
        // Until Snow-Den has its own App ID, it shares Steam's test app (480) with many other test games.
        if (SteamMatchmaking.GetLobbyData(lobby, "game") != "snow-den")
        {
            LeaveLobby();
            JoinFailed?.Invoke("That friend is in a different game, not a Snow-Den crew.");
            return;
        }
        JoinHost?.Invoke(owner.m_SteamID);
    }
#endif
}
