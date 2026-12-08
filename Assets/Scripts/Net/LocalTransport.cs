using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

/// <summary>
/// TCP transport for testing without Steam: two editor instances on one computer, or a LAN. Frames are a 4-byte length
/// then the message. Both "reliable" and "unreliable" sends are reliable here.
/// </summary>
public sealed class LocalTransport : ITransport
{
    sealed class Conn
    {
        public int Id;
        public Socket Socket;
        public byte[] Buffer = new byte[1 << 16];
        public int Filled;
        public bool Dead;
    }

    readonly TcpListener listener;
    readonly Dictionary<int, Conn> conns = new Dictionary<int, Conn>();
    readonly Queue<NetEvent> events = new Queue<NetEvent>();
    int nextId = 1;
    bool connectedRaised;

    public bool IsHost { get; }
    public bool IsConnected => IsHost || (conns.Count > 0 && !conns[0].Dead && conns[0].Socket.Connected);

    LocalTransport(bool host, TcpListener l)
    {
        IsHost = host;
        listener = l;
    }

    public static LocalTransport Host(int port)
    {
        var l = new TcpListener(IPAddress.Any, port);
        l.Start();
        return new LocalTransport(true, l);
    }

    public static LocalTransport Connect(string address, int port)
    {
        var t = new LocalTransport(false, null);
        var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        s.Connect(address, port);
        s.Blocking = false;
        t.conns[0] = new Conn { Id = 0, Socket = s };
        return t;
    }

    public void Tick()
    {
        if (IsHost)
        {
            while (listener.Pending())
            {
                var s = listener.AcceptSocket();
                s.NoDelay = true;
                s.Blocking = false;
                var c = new Conn { Id = nextId++, Socket = s };
                conns[c.Id] = c;
                events.Enqueue(new NetEvent { Kind = NetEventKind.Connected, Peer = c.Id });
            }
        }
        else if (!connectedRaised && conns.Count > 0)
        {
            connectedRaised = true;
            events.Enqueue(new NetEvent { Kind = NetEventKind.Connected, Peer = 0 });
        }

        foreach (var c in conns.Values)
        {
            if (c.Dead) continue;
            try
            {
                while (c.Socket.Available > 0)
                {
                    if (c.Filled == c.Buffer.Length) Array.Resize(ref c.Buffer, c.Buffer.Length * 2);
                    int n = c.Socket.Receive(c.Buffer, c.Filled, c.Buffer.Length - c.Filled, SocketFlags.None);
                    if (n <= 0) break;
                    c.Filled += n;
                }
                // Messages that arrived are delivered before the disconnect (a refusal says why before closing).
                Split(c);
                if (c.Socket.Poll(0, SelectMode.SelectRead) && c.Socket.Available == 0) Kill(c);
            }
            catch (SocketException)
            {
                Split(c);
                Kill(c);
            }
        }
    }

    void Split(Conn c)
    {
        int at = 0;
        while (c.Filled - at >= 4)
        {
            int len = BitConverter.ToInt32(c.Buffer, at);
            if (c.Filled - at - 4 < len) break;
            var data = new byte[len];
            Buffer.BlockCopy(c.Buffer, at + 4, data, 0, len);
            events.Enqueue(new NetEvent { Kind = NetEventKind.Data, Peer = c.Id, Data = data, Length = len });
            at += 4 + len;
        }
        if (at > 0)
        {
            Buffer.BlockCopy(c.Buffer, at, c.Buffer, 0, c.Filled - at);
            c.Filled -= at;
        }
    }

    void Kill(Conn c)
    {
        if (c.Dead) return;
        c.Dead = true;
        try { c.Socket.Close(); } catch (Exception) { }
        events.Enqueue(new NetEvent { Kind = NetEventKind.Disconnected, Peer = c.Id });
    }

    public void Send(int peer, byte[] data, int length, bool reliable)
    {
        if (!conns.TryGetValue(peer, out var c) || c.Dead) return;
        var frame = new byte[length + 4];
        BitConverter.GetBytes(length).CopyTo(frame, 0);
        Buffer.BlockCopy(data, 0, frame, 4, length);
        try
        {
            int sent = 0;
            c.Socket.Blocking = true;
            while (sent < frame.Length) sent += c.Socket.Send(frame, sent, frame.Length - sent, SocketFlags.None);
            c.Socket.Blocking = false;
        }
        catch (SocketException)
        {
            Kill(c);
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
        if (conns.TryGetValue(peer, out var c)) Kill(c);
    }

    public void Dispose()
    {
        foreach (var c in conns.Values)
        {
            try { c.Socket.Close(); } catch (Exception) { }
        }
        conns.Clear();
        listener?.Stop();
    }
}
