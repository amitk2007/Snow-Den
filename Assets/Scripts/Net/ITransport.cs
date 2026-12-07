using System;

public enum NetEventKind { Connected, Disconnected, Data }

public struct NetEvent
{
    public NetEventKind Kind;
    public int Peer;      // on the host: the connection; on a client: always 0 (the host)
    public byte[] Data;
    public int Length;
}

/// <summary>
/// Moves bytes between the host and its clients. Two implementations: <see cref="SteamTransport"/> (Steam relay) and
/// <see cref="LocalTransport"/> (TCP on this computer or LAN, for testing without Steam).
/// </summary>
public interface ITransport : IDisposable
{
    bool IsHost { get; }
    bool IsConnected { get; }
    void Send(int peer, byte[] data, int length, bool reliable);
    bool Poll(out NetEvent e);
    void Disconnect(int peer);
    void Tick();
}
