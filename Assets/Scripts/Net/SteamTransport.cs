#if !DISABLESTEAMWORKS
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Steamworks;

/// <summary>
/// Steam Networking Sockets over the Steam relay (peer to peer, no server cost). The host listens on virtual port 0;
/// clients connect to the lobby owner's Steam ID.
/// </summary>
public sealed class SteamTransport : ITransport
{
    readonly Dictionary<int, HSteamNetConnection> conns = new Dictionary<int, HSteamNetConnection>();
    readonly Dictionary<uint, int> peerOf = new Dictionary<uint, int>();
    readonly Queue<NetEvent> events = new Queue<NetEvent>();
    readonly IntPtr[] incoming = new IntPtr[64];
    readonly Callback<SteamNetConnectionStatusChangedCallback_t> statusChanged;
    HSteamListenSocket listen = HSteamListenSocket.Invalid;
    int nextId = 1;
    bool clientConnected;

    public bool IsHost { get; }
    public bool IsConnected => IsHost || clientConnected;

    SteamTransport(bool host)
    {
        IsHost = host;
        statusChanged = Callback<SteamNetConnectionStatusChangedCallback_t>.Create(OnStatus);
        SteamNetworkingUtils.InitRelayNetworkAccess();
    }

    public static SteamTransport Host()
    {
        var t = new SteamTransport(true);
        t.listen = SteamNetworkingSockets.CreateListenSocketP2P(0, 0, null);
        return t;
    }

    public static SteamTransport Connect(CSteamID host)
    {
        var t = new SteamTransport(false);
        var id = new SteamNetworkingIdentity();
        id.SetSteamID(host);
        var c = SteamNetworkingSockets.ConnectP2P(ref id, 0, 0, null);
        t.conns[0] = c;
        t.peerOf[c.m_HSteamNetConnection] = 0;
        return t;
    }

    void OnStatus(SteamNetConnectionStatusChangedCallback_t cb)
    {
        var state = cb.m_info.m_eState;
        uint key = cb.m_hConn.m_HSteamNetConnection;
        switch (state)
        {
            case ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connecting:
                if (IsHost && cb.m_info.m_hListenSocket == listen)
                {
                    if (conns.Count >= Core.GameState.MaxPlayers - 1)
                    {
                        SteamNetworkingSockets.CloseConnection(cb.m_hConn, 0, "full", false);
                        return;
                    }
                    SteamNetworkingSockets.AcceptConnection(cb.m_hConn);
                }
                break;
            case ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connected:
                if (IsHost)
                {
                    int id = nextId++;
                    conns[id] = cb.m_hConn;
                    peerOf[key] = id;
                    events.Enqueue(new NetEvent { Kind = NetEventKind.Connected, Peer = id });
                }
                else
                {
                    clientConnected = true;
                    events.Enqueue(new NetEvent { Kind = NetEventKind.Connected, Peer = 0 });
                }
                break;
            case ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_ClosedByPeer:
            case ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_ProblemDetectedLocally:
                if (peerOf.TryGetValue(key, out int peer))
                {
                    if (conns.TryGetValue(peer, out var closing)) Receive(peer, closing); // what it said before closing
                    peerOf.Remove(key);
                    conns.Remove(peer);
                    events.Enqueue(new NetEvent { Kind = NetEventKind.Disconnected, Peer = peer });
                }
                if (!IsHost) clientConnected = false;
                SteamNetworkingSockets.CloseConnection(cb.m_hConn, 0, "closed", false);
                break;
        }
    }

    public void Tick()
    {
        foreach (var kv in conns) Receive(kv.Key, kv.Value);
    }

    void Receive(int peer, HSteamNetConnection conn)
    {
        int n;
        do
        {
            n = SteamNetworkingSockets.ReceiveMessagesOnConnection(conn, incoming, incoming.Length);
            for (int i = 0; i < n; i++)
            {
                var msg = Marshal.PtrToStructure<SteamNetworkingMessage_t>(incoming[i]);
                var data = new byte[msg.m_cbSize];
                Marshal.Copy(msg.m_pData, data, 0, msg.m_cbSize);
                SteamNetworkingMessage_t.Release(incoming[i]);
                events.Enqueue(new NetEvent { Kind = NetEventKind.Data, Peer = peer, Data = data, Length = data.Length });
            }
        } while (n == incoming.Length);
    }

    public void Send(int peer, byte[] data, int length, bool reliable)
    {
        if (!conns.TryGetValue(peer, out var c)) return;
        var handle = GCHandle.Alloc(data, GCHandleType.Pinned);
        try
        {
            int flags = reliable ? Constants.k_nSteamNetworkingSend_Reliable : Constants.k_nSteamNetworkingSend_Unreliable;
            SteamNetworkingSockets.SendMessageToConnection(c, handle.AddrOfPinnedObject(), (uint)length, flags, out long _);
        }
        finally
        {
            handle.Free();
        }
    }

    public bool Poll(out NetEvent e)
    {
        if (events.Count > 0)
        {
            e = events.Dequeue();
            return true;
        }
        e = default;
        return false;
    }

    public void Disconnect(int peer)
    {
        if (!conns.TryGetValue(peer, out var c)) return;
        SteamNetworkingSockets.CloseConnection(c, 0, "kick", true); // linger: a refusal sent just before still arrives
        conns.Remove(peer);
        peerOf.Remove(c.m_HSteamNetConnection);
    }

    public void Dispose()
    {
        foreach (var c in conns.Values) SteamNetworkingSockets.CloseConnection(c, 0, "bye", true);
        conns.Clear();
        if (listen != HSteamListenSocket.Invalid) SteamNetworkingSockets.CloseListenSocket(listen);
        statusChanged?.Dispose();
    }
}
#endif
