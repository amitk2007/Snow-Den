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
        JoinHost?.Invoke(owner.m_SteamID);
    }
#endif
}
