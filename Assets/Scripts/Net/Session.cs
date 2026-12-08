using System;
using System.Collections.Generic;
using System.IO;
using Core;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SessionRole { None, Solo, Host, Client }

/// <summary>Where each player faces and whether they move: for animation only, not game state.</summary>
public struct PlayerPose
{
    public float FacingX;
    public float FacingY;
    public bool Moving;
    public bool Using;
}

/// <summary>
/// The running game: owns the state, the transport and the local player's id. Every request goes through here: the
/// host (or a solo player) applies it with <see cref="Host"/>; a client sends it to the host and waits for the result.
/// Lives on the boot root for the whole run.
/// </summary>
public class Session : MonoBehaviour
{
    public static Session Current { get; private set; }

    public GameState State { get; private set; }
    public SessionRole Role { get; private set; }
    public int LocalId { get; private set; }
    public ContentLibrary Library { get; private set; }
    public GameConfig Config { get; private set; }
    public bool IsAuthority => Role == SessionRole.Solo || Role == SessionRole.Host;
    public bool InGame { get; private set; }
    public readonly PlayerPose[] Poses = new PlayerPose[GameState.MaxPlayers];
    public string LastError { get; private set; } = "";

    /// <summary>Every game event, on every machine, after the host applied it.</summary>
    public event Action<GameEvent> GameEvent;
    /// <summary>Tile indices whose snow changed this frame.</summary>
    public event Action<List<int>> GridChanged;
    /// <summary>The whole grid was replaced (district change, join, load).</summary>
    public event Action GridReset;
    public event Action Ended;

    ITransport transport;
    readonly Dictionary<int, int> peerToPlayer = new Dictionary<int, int>();
    readonly List<int> changed = new List<int>();
    readonly List<int> pendingNet = new List<int>();
    readonly List<GameEvent> pendingEvents = new List<GameEvent>();
    readonly List<GameEvent> received = new List<GameEvent>();
    readonly MemoryStream sendStream = new MemoryStream(1 << 16);
    BinaryWriter writer;
    float stateTimer;
    float posTimer;
    float checkTimer;
    int sentVersion = -1;
    bool sendFullGrid;
    bool welcomed;
    bool gotGrid;

    public void Init(ContentLibrary library, GameConfig config)
    {
        Current = this;
        Library = library;
        Config = config;
        writer = new BinaryWriter(sendStream);
        SteamService.Init();
        SteamService.JoinHost += OnSteamJoinHost;
        SteamService.JoinFailed += OnSteamJoinFailed;
    }

    void OnSteamJoinFailed(string why) => LastError = why;

    void OnDestroy()
    {
        SteamService.JoinHost -= OnSteamJoinHost;
        SteamService.JoinFailed -= OnSteamJoinFailed;
        StopTransport();
        SteamService.Shutdown();
    }

    // ------------------------------------------------------------------ starting and leaving

    GameState NewState() => new GameState(Library.Build(Config));

    /// <summary>Starts a solo or hosted game, new or from the save file.</summary>
    public void StartGame(bool host, bool steam, bool fromSave, bool loadScene = true)
    {
        LastError = "";
        State = NewState();
        LocalId = 0;
        Role = host ? SessionRole.Host : SessionRole.Solo;
        if (!fromSave || !SaveSystem.Load(State)) Host.StartDistrict(State, 0);
        Host.AddPlayer(State, 0, TestLaunch.PlayerName("Player 1"));
        if (host)
        {
            try
            {
#if !DISABLESTEAMWORKS
                if (steam && SteamService.Ready)
                {
                    transport = SteamTransport.Host();
                    SteamService.CreateLobby();
                }
                else
#endif
                    transport = LocalTransport.Host(Config.localPort);
            }
            catch (Exception e)
            {
                LastError = "Could not host: " + e.Message;
                Role = SessionRole.Solo;
            }
        }
        if (loadScene) EnterGame();
        else InGame = true;
    }

    public void JoinLocal(string address)
    {
        LastError = "";
        try
        {
            transport = LocalTransport.Connect(address, Config.localPort);
            BeginClient();
        }
        catch (Exception e)
        {
            LastError = "Could not join: " + e.Message;
        }
    }

    void OnSteamJoinHost(ulong hostId)
    {
#if !DISABLESTEAMWORKS
        if (InGame) Leave();
        transport = SteamTransport.Connect(new Steamworks.CSteamID(hostId));
        BeginClient();
#endif
    }

    void BeginClient()
    {
        LastError = "";
        State = NewState();
        Role = SessionRole.Client;
        welcomed = false;
        gotGrid = false;
        sentVersion = -1;
    }

    void EnterGame()
    {
        InGame = true;
        sentVersion = -1;
        SceneManager.LoadScene(SceneNames.Game);
    }

    /// <summary>Leaves to the main menu. The host and a solo player save first.</summary>
    public void Leave()
    {
        if (IsAuthority && State != null && State.Ending < 0) SaveSystem.Save(State);
        StopTransport();
        SteamService.LeaveLobby();
        Role = SessionRole.None;
        InGame = false;
        State = null;
        SceneManager.LoadScene(SceneNames.MainMenu);
    }

    void StopTransport()
    {
        transport?.Dispose();
        transport = null;
        peerToPlayer.Clear();
    }

    public void Save()
    {
        if (IsAuthority && State != null) SaveSystem.Save(State);
    }

    // ------------------------------------------------------------------ local player requests

    public void ReportPose(float x, float y, PlayerPose pose)
    {
        if (State == null) return;
        Poses[LocalId] = pose;
        if (IsAuthority) Host.SetPosition(State, LocalId, x, y);
        else
        {
            var p = State.Players[LocalId];
            p.X = x;
            p.Y = y;
        }
    }

    public void UseTool(Vector2 aim) => Request(RequestKind.UseTool, 0, aim.x, aim.y);
    public void SelectTool(int tool)
    {
        if (State != null && !IsAuthority && tool >= 0 && tool < State.Owned.Length && State.Owned[tool])
            State.Players[LocalId].Tool = tool; // shows at once; the host confirms
        Request(RequestKind.SelectTool, tool);
    }
    public void Pickup() => Request(RequestKind.Pickup);
    public void Drop() => Request(RequestKind.Drop);
    public void Deposit() => Request(RequestKind.Deposit);
    public void Bank() => Request(RequestKind.Bank);
    /// <summary>Climb into a driving plow truck nearby as its passenger, or get out.</summary>
    public void Board() => Request(RequestKind.Board);
    /// <summary>Take the next device waiting in the van into its mini-game.</summary>
    public void StartCrack() => Request(RequestKind.CrackStart);
    public void CrackWin(int device) => Request(RequestKind.CrackWin, device);
    public void CrackFail(int device) => Request(RequestKind.CrackFail, device);
    public void StopCrack() => Request(RequestKind.CrackStop);
    public void Buy(int tool) => Request(RequestKind.Buy, tool);
    public void ActivateHack(int tool) => Request(RequestKind.ActivateHack, tool);
    public void Sprinkler() => Request(RequestKind.Sprinkler);
    public void Travel() => Request(RequestKind.Travel);
    public void Prank(PrankKind kind, int target) => Request(RequestKind.Prank, (int)kind, target);
    public void Struggle(float amount) => Request(RequestKind.Struggle, 0, amount);
    public void ChooseEnding(int choice) => Request(RequestKind.Ending, choice);
    public void SetPranks(bool on) => Request(RequestKind.Pranks, on ? 1 : 0);

    void Request(RequestKind kind, int a = 0, float x = 0, float y = 0)
    {
        if (State == null) return;
        if (IsAuthority)
        {
            Apply(LocalId, kind, a, x, y);
            return;
        }
        Begin(Msg.Request);
        writer.Write((byte)kind);
        writer.Write(a);
        writer.Write(x);
        writer.Write(y);
        SendTo(0, true);
    }

    void Apply(int player, RequestKind kind, int a, float x, float y)
    {
        var s = State;
        switch (kind)
        {
            case RequestKind.UseTool: Host.UseTool(s, player, x, y); break;
            case RequestKind.SelectTool: Host.SelectTool(s, player, a); break;
            case RequestKind.Pickup: Host.Pickup(s, player); break;
            case RequestKind.Drop: Host.Drop(s, player); break;
            case RequestKind.Deposit: Host.Deposit(s, player); break;
            case RequestKind.Buy: Host.Buy(s, player, a); break;
            case RequestKind.Bank: Host.Bank(s, player); break;
            case RequestKind.Board: Host.Board(s, player); break;
            case RequestKind.CrackStart: Host.StartCrack(s, player); break;
            case RequestKind.CrackWin: Host.WinCrack(s, player, a); break;
            case RequestKind.CrackFail: Host.FailCrack(s, player, a); break;
            case RequestKind.CrackStop: Host.StopCrack(s, player); break;
            case RequestKind.ActivateHack: Host.ActivateHack(s, a); break;
            case RequestKind.Sprinkler: Host.TriggerSprinkler(s, player); break;
            case RequestKind.Travel: Host.Travel(s, player); break;
            case RequestKind.Prank: Host.Prank(s, player, (PrankKind)a, (int)x); break;
            case RequestKind.Struggle: Host.Struggle(s, player, x); break;
            case RequestKind.Ending: Host.ChooseEnding(s, player, a); break;
            case RequestKind.Pranks:
                if (player == 0) { s.PranksOn = a != 0; s.Changed(); }
                break;
        }
    }

    // ------------------------------------------------------------------ loop

    void Update()
    {
        SteamService.Tick();
        if (transport != null)
        {
            transport.Tick();
            while (transport.Poll(out var e)) Handle(e);
        }
        if (State == null) return;

        if (IsAuthority && InGame) Host.Tick(State, Time.deltaTime);

        // Snow changes: to the view, and (host) to the clients.
        if (State.Grid != null && State.Grid.HasChanges)
        {
            changed.Clear();
            State.Grid.TakeChanges(changed);
            if (Role == SessionRole.Host) pendingNet.AddRange(changed);
            GridChanged?.Invoke(changed);
        }

        // Events: to the local feedback, and (host) to the clients.
        if (State.Events.Count > 0)
        {
            received.Clear();
            received.AddRange(State.Events);
            State.Events.Clear();
            foreach (var e in received)
            {
                if (e.Kind == EventKind.DistrictChanged)
                {
                    sendFullGrid = true;
                    GridReset?.Invoke();
                }
                if (Role == SessionRole.Host) pendingEvents.Add(e);
                GameEvent?.Invoke(e);
                if (e.Kind == EventKind.Ending) Ended?.Invoke();
            }
        }

        if (Role == SessionRole.Host) HostSend();
        else if (Role == SessionRole.Client && welcomed) ClientSend();
    }

    void HostSend()
    {
        stateTimer -= Time.deltaTime;
        posTimer -= Time.deltaTime;
        if (peerToPlayer.Count == 0)
        {
            pendingNet.Clear();
            pendingEvents.Clear();
            sendFullGrid = false;
            return;
        }

        if (sendFullGrid)
        {
            sendFullGrid = false;
            pendingNet.Clear();
            Begin(Msg.FullGrid);
            NetCodec.WriteGrid(writer, State);
            Broadcast(true);
            sentVersion = -1;
        }

        if (stateTimer <= 0)
        {
            stateTimer = 1f / Config.stateSendRate;
            int cap = Mathf.Max(16, Config.snowBatchCap);
            int count = Mathf.Min(cap, pendingNet.Count);
            if (count > 0)
            {
                Begin(Msg.GridDelta);
                NetCodec.WriteDelta(writer, State, pendingNet, 0, count);
                Broadcast(true);
                pendingNet.RemoveRange(0, count);
            }
            if (State.Version != sentVersion || Mathf.Repeat(Time.time, 1f) < Time.deltaTime)
            {
                sentVersion = State.Version;
                Begin(Msg.State);
                NetCodec.WriteState(writer, State);
                Broadcast(true);
            }
            // Every few seconds, once all snow changes are sent, tell clients what the snow should add up to. Sends are
            // reliable and in order, so a client checks after it has applied every change before this one.
            checkTimer -= 1f / Config.stateSendRate;
            if (checkTimer <= 0 && pendingNet.Count == 0)
            {
                checkTimer = Config.gridCheckSeconds;
                Begin(Msg.GridCheck);
                writer.Write(State.District);
                writer.Write(State.Grid.Checksum());
                Broadcast(true);
            }
            if (pendingEvents.Count > 0)
            {
                Begin(Msg.Events);
                NetCodec.WriteEvents(writer, pendingEvents);
                Broadcast(true);
                pendingEvents.Clear();
            }
        }

        if (posTimer <= 0)
        {
            posTimer = 1f / Config.positionSendRate;
            Begin(Msg.Positions);
            for (int i = 0; i < GameState.MaxPlayers; i++)
            {
                var p = State.Players[i];
                writer.Write(p.Active);
                if (!p.Active) continue;
                writer.Write(p.X);
                writer.Write(p.Y);
                WritePose(Poses[i]);
            }
            Broadcast(false);
        }
    }

    void ClientSend()
    {
        posTimer -= Time.deltaTime;
        if (posTimer > 0) return;
        posTimer = 1f / Config.positionSendRate;
        var p = State.Players[LocalId];
        Begin(Msg.Position);
        writer.Write(p.X);
        writer.Write(p.Y);
        WritePose(Poses[LocalId]);
        SendTo(0, false);
    }

    void WritePose(PlayerPose pose)
    {
        writer.Write((sbyte)Mathf.RoundToInt(pose.FacingX * 100));
        writer.Write((sbyte)Mathf.RoundToInt(pose.FacingY * 100));
        writer.Write((byte)((pose.Moving ? 1 : 0) | (pose.Using ? 2 : 0)));
    }

    static PlayerPose ReadPose(BinaryReader r)
    {
        float fx = r.ReadSByte() / 100f, fy = r.ReadSByte() / 100f;
        byte b = r.ReadByte();
        return new PlayerPose { FacingX = fx, FacingY = fy, Moving = (b & 1) != 0, Using = (b & 2) != 0 };
    }

    // ------------------------------------------------------------------ receiving

    void Handle(NetEvent e)
    {
        if (Role == SessionRole.Host) HostHandle(e);
        else if (Role == SessionRole.Client) ClientHandle(e);
    }

    void HostHandle(NetEvent e)
    {
        switch (e.Kind)
        {
            case NetEventKind.Connected:
                break;
            case NetEventKind.Disconnected:
                if (peerToPlayer.TryGetValue(e.Peer, out int gone))
                {
                    peerToPlayer.Remove(e.Peer);
                    Host.RemovePlayer(State, gone);
                    State.Emit(EventKind.Toast, (int)ToastId.PlayerLeft, gone);
                }
                break;
            case NetEventKind.Data:
                using (var r = new BinaryReader(new MemoryStream(e.Data, 0, e.Length)))
                {
                    byte type = r.ReadByte();
                    if (type == Msg.Hello)
                    {
                        string name = r.ReadString();
                        int protocol = r.BaseStream.Position < r.BaseStream.Length ? r.ReadInt32() : 0;
                        string build = r.BaseStream.Position < r.BaseStream.Length ? r.ReadString() : "";
                        if (!SameBuild(protocol, build))
                        {
                            Begin(Msg.WrongVersion);
                            writer.Write(BuildId);
                            SendTo(e.Peer, true);
                            transport.Disconnect(e.Peer);
                            return;
                        }
                        int id = FreePlayerId();
                        if (id < 0)
                        {
                            Begin(Msg.Full);
                            SendTo(e.Peer, true);
                            transport.Disconnect(e.Peer);
                            return;
                        }
                        peerToPlayer[e.Peer] = id;
                        Host.AddPlayer(State, id, name);
                        Begin(Msg.Welcome);
                        writer.Write((byte)id);
                        SendTo(e.Peer, true);
                        Begin(Msg.FullGrid);
                        NetCodec.WriteGrid(writer, State);
                        SendTo(e.Peer, true);
                        sentVersion = -1;
                        State.Emit(EventKind.Toast, (int)ToastId.PlayerJoined, id);
                        return;
                    }
                    if (!peerToPlayer.TryGetValue(e.Peer, out int player)) return;
                    if (type == Msg.Resync)
                    {
                        Begin(Msg.FullGrid);
                        NetCodec.WriteGrid(writer, State);
                        SendTo(e.Peer, true);
                        sentVersion = -1;
                    }
                    else if (type == Msg.Position)
                    {
                        float x = r.ReadSingle(), y = r.ReadSingle();
                        Poses[player] = ReadPose(r);
                        Host.SetPosition(State, player, x, y);
                    }
                    else if (type == Msg.Request)
                    {
                        var kind = (RequestKind)r.ReadByte();
                        int a = r.ReadInt32();
                        float x = r.ReadSingle(), y = r.ReadSingle();
                        if (kind == RequestKind.Pranks) return; // only the host sets the prank toggle
                        Apply(player, kind, a, x, y);
                    }
                }
                break;
        }
    }

    /// <summary>
    /// This copy of the game: the version and the start of the build's id ("-editor" in the editor).
    /// </summary>
    public static string BuildId =>
        Application.version + (Application.isEditor || string.IsNullOrEmpty(Application.buildGUID)
            ? "-editor"
            : "-" + Application.buildGUID.Substring(0, 6));

    /// <summary>Same message layout and the same build. The editor may join any build (and any build the editor).</summary>
    static bool SameBuild(int protocol, string build)
    {
        if (protocol != Msg.Protocol) return false;
        if (build.EndsWith("-editor") || BuildId.EndsWith("-editor")) return true;
        return build == BuildId;
    }

    int FreePlayerId()
    {
        for (int i = 1; i < GameState.MaxPlayers; i++) if (!State.Players[i].Active) return i;
        return -1;
    }

    void ClientHandle(NetEvent e)
    {
        switch (e.Kind)
        {
            case NetEventKind.Connected:
                Begin(Msg.Hello);
                writer.Write(TestLaunch.PlayerName("Player"));
                writer.Write(Msg.Protocol);
                writer.Write(BuildId);
                SendTo(0, true);
                break;
            case NetEventKind.Disconnected:
                if (welcomed) LastError = "The host left the game.";
                else if (string.IsNullOrEmpty(LastError)) LastError = "Could not connect to the host.";
                StopTransport();
                Role = SessionRole.None;
                InGame = false;
                State = null;
                SceneManager.LoadScene(SceneNames.MainMenu);
                break;
            case NetEventKind.Data:
                using (var r = new BinaryReader(new MemoryStream(e.Data, 0, e.Length)))
                {
                    byte type = r.ReadByte();
                    switch (type)
                    {
                        case Msg.Welcome:
                            LocalId = r.ReadByte();
                            welcomed = true;
                            break;
                        case Msg.Full:
                            LastError = "That game is full (four players).";
                            break;
                        case Msg.WrongVersion:
                            LastError = "The host has a different version of the game (host " + r.ReadString() + ", you " +
                                        BuildId + "). Both players need the same build.";
                            break;
                        case Msg.GridCheck:
                        {
                            int district = r.ReadInt32();
                            uint sum = r.ReadUInt32();
                            if (gotGrid && district == State.District && State.Grid.Checksum() != sum)
                            {
                                Debug.LogWarning("Snow out of step with the host; asking for the whole grid again.");
                                Begin(Msg.Resync);
                                SendTo(0, true);
                            }
                            break;
                        }
                        case Msg.FullGrid:
                            NetCodec.ReadGrid(r, State);
                            gotGrid = true;
                            GridReset?.Invoke();
                            if (welcomed && !InGame) EnterGame();
                            break;
                        case Msg.GridDelta:
                            NetCodec.ReadDelta(r, State);
                            break;
                        case Msg.State:
                            NetCodec.ReadState(r, State, LocalId);
                            break;
                        case Msg.Events:
                            received.Clear();
                            NetCodec.ReadEvents(r, received);
                            foreach (var ev in received)
                            {
                                if (ev.Kind == EventKind.DistrictChanged) continue; // the mirror raises its own
                                GameEvent?.Invoke(ev);
                                if (ev.Kind == EventKind.Ending) Ended?.Invoke();
                            }
                            break;
                        case Msg.Positions:
                            for (int i = 0; i < GameState.MaxPlayers; i++)
                            {
                                bool active = r.ReadBoolean();
                                if (!active) continue;
                                float x = r.ReadSingle(), y = r.ReadSingle();
                                var pose = ReadPose(r);
                                if (i == LocalId) continue;
                                State.Players[i].X = x;
                                State.Players[i].Y = y;
                                Poses[i] = pose;
                            }
                            break;
                    }
                }
                break;
        }
        if (gotGrid && welcomed && !InGame) EnterGame();
    }

    // ------------------------------------------------------------------ sending helpers

    void Begin(byte type)
    {
        sendStream.SetLength(0);
        writer.Write(type);
    }

    void SendTo(int peer, bool reliable)
    {
        writer.Flush();
        transport?.Send(peer, sendStream.GetBuffer(), (int)sendStream.Length, reliable);
    }

    void Broadcast(bool reliable)
    {
        writer.Flush();
        foreach (var peer in peerToPlayer.Keys)
            transport.Send(peer, sendStream.GetBuffer(), (int)sendStream.Length, reliable);
    }

    public bool IsSteamHost => transport != null && transport.IsHost
#if !DISABLESTEAMWORKS
        && transport is SteamTransport
#endif
        ;

    public int ConnectedClients => peerToPlayer.Count;
}
