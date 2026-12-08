using Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// The van mini-game window. It opens by itself while the local player is cracking a device (the host gave it to them),
/// runs the device's mini-game, and tells the host the result: a win cracks the device, a loss makes the next try
/// easier and starts again, Esc leaves and the device waits in the van.
/// </summary>
public class MinigameWindow : MonoBehaviour
{
    [SerializeField] private UiKit kit;
    [SerializeField] private RectTransform layer;
    [SerializeField] private MinigameArt art;
    [SerializeField] private MinigameConfig config;
    [Tooltip("Seconds the \"Try again\" line shows before a new game starts.")]
    [SerializeField] private float retryPause = 1f;

    RectTransform root, board;
    Image timeFill;
    Text status, banner;
    Minigame game;
    IMinigameView view;
    int device = -1;
    bool reported;
    float retryAt = -1f;
    Vector2Int lastDir;
    Vector2 lastMouse;
    bool usePointer;
    readonly System.Text.StringBuilder typed = new System.Text.StringBuilder();

    public bool IsOpen => root != null;

    Keyboard textSource;

    /// <summary>Typed letters come from the keyboard in use now (it changes when one is plugged in or swapped).</summary>
    void WatchKeyboard()
    {
        if (Keyboard.current == textSource) return;
        if (textSource != null) textSource.onTextInput -= OnText;
        textSource = Keyboard.current;
        if (textSource != null) textSource.onTextInput += OnText;
    }

    void OnDisable()
    {
        if (textSource != null) textSource.onTextInput -= OnText;
        textSource = null;
    }

    void OnText(char c)
    {
        if (IsOpen && !char.IsControl(c)) typed.Append(c);
    }

    /// <summary>Esc: leave the game; the device waits in the van.</summary>
    public void Leave()
    {
        if (!IsOpen) return;
        leftDevice = device; // on a client the host's answer takes a moment: don't reopen this device meanwhile
        Session.Current?.StopCrack();
        Close();
    }

    /// <summary>The van's shop, files and hacks while devices wait: leave the game and open the van screen.</summary>
    void OpenVanInstead()
    {
        Leave();
        GetComponent<UiRoot>().OpenVan();
    }

    int leftDevice = -1;

    void Update()
    {
        var session = Session.Current;
        var s = session?.State;
        DeviceState mine = null;
        if (s != null)
            foreach (var d in s.Devices)
                if (d.Status == DeviceStatus.Cracking && d.CrackedBy == session.LocalId) { mine = d; break; }

        if (mine != null && mine.Id == leftDevice) mine = null; // left it; the host has not answered yet
        else leftDevice = -1;
        if (mine == null) { if (IsOpen) Close(); return; }
        WatchKeyboard();
        if (!IsOpen || mine.Id != device) Open(session, mine);

        if (retryAt > 0f)
        {
            if (Time.time < retryAt) return;
            retryAt = -1f;
            NewGame(session, mine);
        }

        game.Step(Time.deltaTime, ReadInput(s.Players[session.LocalId]));
        view.Refresh();
        timeFill.fillAmount = game.TimeLeft / game.TimeLimit;
        status.text = view.Status;

        if (reported || game.Result == MinigameResult.Playing) return;
        reported = true;
        if (game.Result == MinigameResult.Won)
        {
            banner.text = "Cracked!";
            session.CrackWin(device);
        }
        else
        {
            banner.text = "Try again";
            AudioManager.Current?.Play(AudioManager.Current.Library.error, 0.6f);
            session.CrackFail(device);
            retryAt = Time.time + retryPause;
        }
    }

    void Open(Session session, DeviceState d)
    {
        Close();
        device = d.Id;
        var lib = session.Library.devices[d.Spec];

        var dim = new GameObject("Minigame", typeof(RectTransform), typeof(Image));
        root = (RectTransform)dim.transform;
        root.SetParent(layer, false);
        UiKit.Fill(root);
        var dimImg = dim.GetComponent<Image>();
        dimImg.sprite = art.white;
        dimImg.color = new Color(0.08f, 0.07f, 0.12f, 0.7f);

        var panel = kit.Panel(root);
        var pr = (RectTransform)panel.transform;
        pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f);
        pr.sizeDelta = new Vector2(1060, 820);
        var col = kit.Column(panel.transform, 10, TextAnchor.UpperCenter, 24);
        UiKit.Fill(col);

        var head = kit.Row(col, 12, TextAnchor.MiddleCenter);
        kit.Icon(head, lib.sprite, 56);
        kit.Label(head, "Cracking the " + lib.displayName, 34, kit.textColour, TextAnchor.MiddleLeft, 820);

        var bar = new GameObject("Time", typeof(RectTransform), typeof(Image));
        bar.transform.SetParent(col, false);
        UiKit.Size(bar, 1000, 14);
        var barBack = bar.GetComponent<Image>();
        barBack.sprite = art.white;
        barBack.color = new Color(0, 0, 0, 0.4f);
        var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(bar.transform, false);
        UiKit.Fill((RectTransform)fill.transform);
        timeFill = fill.GetComponent<Image>();
        timeFill.sprite = art.white;
        timeFill.color = art.timeBar;
        timeFill.type = Image.Type.Filled;
        timeFill.fillMethod = Image.FillMethod.Horizontal;

        var boardGo = new GameObject("Board", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
        boardGo.transform.SetParent(col, false);
        UiKit.Size(boardGo, 1000, 540);
        var boardImg = boardGo.GetComponent<Image>();
        boardImg.sprite = art.white;
        boardImg.color = art.board;
        board = (RectTransform)boardGo.transform;
        banner = kit.Label(board, "", 64, kit.textColour, TextAnchor.MiddleCenter);
        UiKit.Fill((RectTransform)banner.transform);
        banner.raycastTarget = false;

        status = kit.Label(col, "", 22, kit.dataColour, TextAnchor.MiddleCenter, 1000);
        instruction = kit.Label(col, "", 20, kit.mutedColour, TextAnchor.MiddleCenter, 1000);
        var foot = kit.Row(col, 16, TextAnchor.MiddleCenter);
        kit.Label(foot, "Esc: leave (the device waits in the van)", 16, kit.mutedColour, TextAnchor.MiddleLeft);
        kit.Button(foot, "Open the van instead", OpenVanInstead, 300, 40);

        Canvas.ForceUpdateCanvases(); // the board needs its real size before the view lays out
        NewGame(session, d);
    }

    Text instruction;

    void NewGame(Session session, DeviceState d)
    {
        if (view != null) for (int i = board.childCount - 1; i >= 0; i--)
            if (board.GetChild(i) != banner.transform) Destroy(board.GetChild(i).gameObject);
        var spec = session.State.Content.Devices[d.Spec];
        game = Minigames.Create(spec.Minigame, config.tuning, Host.CrackDifficulty(session.State, d), Random.Range(1, int.MaxValue));
        view = ViewFor(game);
        view.Build(board, game, art, kit);
        banner.transform.SetAsLastSibling();
        banner.text = "";
        instruction.text = view.Instruction;
        reported = false;
        typed.Clear();
        lastDir = Vector2Int.zero;
    }

    static IMinigameView ViewFor(Minigame g)
    {
        switch (g)
        {
            case CatchGame _: return new CatchView();
            case PlugGame _: return new PlugView();
            case FindXGame _: return new FindXView();
            case FlapGame _: return new FlapView();
            case SimonGame _: return new SimonView();
            case RhythmGame _: return new RhythmView();
            case SpinLockGame _: return new SpinLockView();
            case TypingGame _: return new TypingView();
            case CablesGame _: return new CablesView();
            case MazeGame _: return new MazeView();
            default: return new ArrowsView();
        }
    }

    MinigameInput ReadInput(PlayerState me)
    {
        var map = GameInput.Player;
        var input = new MinigameInput();
        Vector2 move = map.FindAction("Move").ReadValue<Vector2>();
        if (me.ScrambleLeft > 0) move = -move; // the scramble prank reaches inside the game too
        var dir = new Vector2Int(Mathf.Abs(move.x) > 0.5f ? (int)Mathf.Sign(move.x) : 0, Mathf.Abs(move.y) > 0.5f ? (int)Mathf.Sign(move.y) : 0);
        if (dir != lastDir && dir != Vector2Int.zero)
        {
            input.DirPressed = true;
            // A newly pressed axis wins when two keys are held.
            input.DirX = dir.x != lastDir.x ? dir.x : 0;
            input.DirY = dir.x != lastDir.x ? 0 : dir.y;
        }
        lastDir = dir;
        input.AxisX = move.x;
        input.AxisY = move.y;

        bool click = map.FindAction("Use").WasPressedThisFrame();
        bool space = map.FindAction("Struggle").WasPressedThisFrame();

        Vector2 mouse = map.FindAction("Aim").ReadValue<Vector2>();
        if ((mouse - lastMouse).sqrMagnitude > 4f) usePointer = true;
        if (Mathf.Abs(move.x) > 0.1f || Mathf.Abs(move.y) > 0.1f) usePointer = false;
        lastMouse = mouse;
        input.UsePointer = usePointer;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, mouse, null, out var local))
        {
            var r = board.rect;
            input.PointerX = (local.x - r.xMin) / r.width;
            input.PointerY = (local.y - r.yMin) / r.height;
        }
        // A click off the board (header, hints, the van button) is not a move in the game.
        bool onBoard = input.PointerX >= 0f && input.PointerX <= 1f && input.PointerY >= 0f && input.PointerY <= 1f;
        input.Click = click && onBoard;
        input.Confirm = input.Click || space;

        input.Typed = typed.ToString();
        typed.Clear();
        return input;
    }

    void Close()
    {
        if (root != null) Destroy(root.gameObject);
        root = null;
        game = null;
        view = null;
        device = -1;
        retryAt = -1f;
    }
}
