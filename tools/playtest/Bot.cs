// Playtest bot (not part of the game; lives outside Assets). Plays through real input: a virtual keyboard and mouse
// fed to the Input System, the same path a person's keys take. Records a frame every 0.1 s and logs every action with
// its time in the video. Test case ids are from docs/TEST_CASES.md.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public static class Bot
{
    // ---------------------------------------------------------------- settings
    static float CaptureEvery = 0.1f;  // seconds of real time per recorded frame (the trailer records every 0.05 s)
    const int VideoFps = 20;           // played back at 20 fps = 2x speed

    // ---------------------------------------------------------------- state
    static Keyboard kb;
    static Mouse mouse;
    static InputSettings origSettings;
    static readonly List<InputDevice> disabled = new List<InputDevice>();
    static readonly HashSet<Key> held = new HashSet<Key>();
    static Vector2 mousePos = new Vector2(960, 540);
    static bool lmb;
    static string dir;
    static StreamWriter log;
    static StreamWriter results;
    static int frames;
    static bool running;
    static float startReal;
    static readonly HashSet<int> seenToasts = new HashSet<int>();
    static readonly HashSet<int> physBlocked = new HashSet<int>();
    static int physDistrict = -1;
    static readonly List<string> verdicts = new List<string>();

    static Session S => Session.Current;
    static GameState G => S != null ? S.State : null;
    static PlayerState Me => G.Players[S.LocalId];

    public static string Run(string runName)
    {
        if (running) return "already running";
        dir = Path.Combine("Recordings", runName);
        Directory.CreateDirectory(Path.Combine(dir, "frames"));
        log = new StreamWriter(Path.Combine(dir, "log.txt"), false, Encoding.UTF8) { AutoFlush = true };
        results = new StreamWriter(Path.Combine(dir, "results.txt"), false, Encoding.UTF8) { AutoFlush = true };
        typeof(TestLaunch).GetProperty("NoSave").SetValue(null, true); // never touch the owner's save
        SetupInput();
        running = true;
        frames = 0;
        startReal = Time.realtimeSinceStartup;
        S.StartCoroutine(Pump());
        S.StartCoroutine(Recorder());
        S.StartCoroutine(Watch());
        S.StartCoroutine(Main());
        return "started " + dir;
    }

    /// <summary>Puts input back the way it was. Safe to call twice.</summary>
    public static string Stop()
    {
        running = false;
        lmb = false;
        held.Clear();
        if (kb != null) { InputSystem.RemoveDevice(kb); kb = null; }
        if (mouse != null) { InputSystem.RemoveDevice(mouse); mouse = null; }
        foreach (var d in disabled) if (d.added) InputSystem.EnableDevice(d);
        disabled.Clear();
        if (origSettings != null) { InputSystem.settings = origSettings; origSettings = null; }
        log?.Dispose(); log = null;
        shots?.Dispose(); shots = null;
        results?.Dispose(); results = null;
        return "stopped after " + frames + " frames";
    }

    static void SetupInput()
    {
        origSettings = InputSystem.settings;
        var copy = ScriptableObject.Instantiate(origSettings);
        copy.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        copy.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings = copy;
        foreach (var d in InputSystem.devices)
            if ((d is Keyboard || d is Pointer) && d.enabled) { InputSystem.DisableDevice(d); disabled.Add(d); }
        kb = InputSystem.AddDevice<Keyboard>("BotKeyboard");
        mouse = InputSystem.AddDevice<Mouse>("BotMouse");
    }

    // ---------------------------------------------------------------- input pump, recorder, watcher

    static IEnumerator Pump()
    {
        while (running)
        {
            if (kb != null)
            {
                var ks = new KeyboardState();
                foreach (var k in held) ks.Set(k, true);
                InputSystem.QueueStateEvent(kb, ks);
                InputSystem.QueueStateEvent(mouse, new MouseState { position = mousePos, buttons = (ushort)(lmb ? 1 : 0) });
            }
            yield return null;
        }
    }

    static IEnumerator Recorder()
    {
        float next = 0;
        var eof = new WaitForEndOfFrame();
        while (running)
        {
            yield return eof;
            float t = Time.realtimeSinceStartup;
            if (t < next) continue;
            next = (next == 0 ? t : next) + CaptureEvery;
            if (next < t) next = t + CaptureEvery; // fell behind: skip, keep real time
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(dir, "frames", $"f_{frames:D6}.jpg"), tex.EncodeToJPG(70));
            UnityEngine.Object.Destroy(tex);
            frames++;
        }
    }

    // Logs game events and toasts as they happen.
    static IEnumerator Watch()
    {
        Session hooked = null;
        while (running)
        {
            if (S != null && hooked != S) { S.GameEvent += OnEvent; hooked = S; }
            var hud = UnityEngine.Object.FindAnyObjectByType<Hud>();
            if (hud != null)
            {
                var f = typeof(Hud).GetField("toasts", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var rt = f?.GetValue(hud) as RectTransform;
                if (rt != null)
                    foreach (Transform c in rt)
                    {
                        var t = c.GetComponent<Text>();
                        if (t != null && seenToasts.Add(t.GetInstanceID())) Log("  toast: \"" + t.text + "\"");
                    }
            }
            yield return new WaitForSecondsRealtime(0.1f);
        }
    }

    static void OnEvent(GameEvent e)
    {
        if (!running) return;
        if (e.Kind == EventKind.Dug || e.Kind == EventKind.IceChipped) return; // too many
        Log($"  event {e.Kind} a={e.A} b={e.B} c={e.C} at ({e.X:0.#},{e.Y:0.#})");
    }

    static string Stamp()
    {
        float v = frames / (float)VideoFps;
        float r = Time.realtimeSinceStartup - startReal;
        return $"[video {(int)(v / 60):00}:{v % 60:00.0} | real {(int)(r / 60):00}:{r % 60:00.0}]";
    }

    static string StateLine()
    {
        if (G == null || G.Grid == null) return "";
        var p = Me;
        return $"bank ${G.Cash} pocket ${p.Pocket} data {G.Data} cleared {G.Grid.ClearedShare * 100:0.0}% keys {G.KeysFound}/{G.DistrictSpec.KeysNeeded} tool {G.Content.Tools[p.Tool].Name} carry {p.Carry.Count} at ({p.X:0.0},{p.Y:0.0})";
    }

    static void Log(string text)
    {
        string line = Stamp() + " " + text;
        log?.WriteLine(line);
    }

    static void Step(string id, string text)
    {
        Log($"{id} {text}  — {StateLine()}");
    }

    static void Verdict(string id, bool pass, string text)
    {
        string v = $"{(pass ? "PASS" : "FAIL")} {id}: {text}";
        verdicts.Add(v);
        Log("  >> " + v);
        results?.WriteLine(Stamp() + " " + v);
    }

    static void Note(string id, string text)
    {
        string v = $"NOTE {id}: {text}";
        verdicts.Add(v);
        Log("  >> " + v);
        results?.WriteLine(Stamp() + " " + v);
    }

    // ---------------------------------------------------------------- basic actions

    static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
    static IEnumerator Wait(float seconds) { yield return new WaitForSeconds(seconds); }

    static IEnumerator Press(Key k)
    {
        held.Add(k);
        yield return Frames(3);
        held.Remove(k);
        yield return Frames(3);
    }

    static Vector2 ToScreen(float wx, float wy)
    {
        var cam = Camera.main;
        var p = cam.WorldToScreenPoint(new Vector3(wx, wy, 0));
        return new Vector2(p.x, p.y);
    }

    static void AimAt(float wx, float wy) => mousePos = ToScreen(wx, wy);

    static UiButton FindButton(string label)
    {
        foreach (var b in UnityEngine.Object.FindObjectsByType<UiButton>(FindObjectsInactive.Exclude))
            if (b.Label != null && b.Label.text.IndexOf(label, StringComparison.OrdinalIgnoreCase) >= 0) return b;
        return null;
    }

    /// <summary>Clicks a UI button with the virtual mouse, the way a player would.</summary>
    static IEnumerator Click(string label, Action<bool> found = null)
    {
        var b = FindButton(label);
        found?.Invoke(b != null);
        if (b == null) { Log($"  (no button \"{label}\")"); yield break; }
        var rt = (RectTransform)b.transform;
        var canvas = b.GetComponentInParent<Canvas>().rootCanvas;
        var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        var corners = new Vector3[4];
        rt.GetWorldCorners(corners);
        var centre = (corners[0] + corners[2]) * 0.5f;
        mousePos = RectTransformUtility.WorldToScreenPoint(cam, centre);
        yield return Frames(4);
        lmb = true;
        yield return Frames(3);
        lmb = false;
        yield return Frames(4);
    }

    static string ModalTitle()
    {
        var ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
        if (ui == null) return null;
        var f = typeof(UiRoot).GetField("modal", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var m = f?.GetValue(ui) as RectTransform;
        if (m == null) return null;
        var t = m.GetComponentInChildren<Text>();
        return t != null ? t.text : "?";
    }

    static bool b8Logged;

    /// <summary>Walks to the shop and presses E, the way a player would; steps closer when E opened something else.</summary>
    static IEnumerator OpenShop()
    {
        var spec = G.DistrictSpec;
        float[] ranges = { 1.2f, 0.6f, 0.3f };
        foreach (var r in ranges)
        {
            yield return WalkNear(spec.ShopX, spec.ShopY, r, "shop");
            yield return Press(Key.E);
            yield return Wait(1.0f);
            string title = ModalTitle();
            if (title == "Shop") yield break;
            if (!b8Logged)
            {
                b8Logged = true;
                float dv = (float)Math.Sqrt((Me.X - spec.VanX) * (Me.X - spec.VanX) + (Me.Y - spec.VanY) * (Me.Y - spec.VanY));
                float ds = (float)Math.Sqrt((Me.X - spec.ShopX) * (Me.X - spec.ShopX) + (Me.Y - spec.ShopY) * (Me.Y - spec.ShopY));
                Note("B8", $"E in front of the SHOP at ({Me.X:0.00},{Me.Y:0.00}) opened \"{title ?? "nothing"}\" (van {dv:0.00} tiles away, shop {ds:0.00})");
            }
            if (title != null) { yield return Press(Key.Escape); yield return Wait(0.5f); }
        }
    }

    /// <summary>With the shop open: scrolls the list until the tool's Buy button is in view, then clicks it.</summary>
    static IEnumerator BuyInShop(int toolId)
    {
        var t = G.Content.Tools[toolId];
        string label = t.Currency == Currency.Cash ? $"Buy ${UiKit.Money(t.Price)}" : $"Buy {UiKit.Money(t.Price)} data";
        var b = FindButton(label);
        if (b == null) { Log($"  (no button \"{label}\")"); yield break; }
        for (int k = 0; k < 14; k++)
        {
            b = FindButton(label); // the list is rebuilt whenever the game state changes
            if (b == null) break;
            var scroll = b.GetComponentInParent<ScrollRect>();
            if (scroll == null) break;
            var view = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
            var vc = new Vector3[4]; view.GetWorldCorners(vc);
            var bc = new Vector3[4]; ((RectTransform)b.transform).GetWorldCorners(bc);
            float mid = (bc[0].y + bc[2].y) * 0.5f;
            if (mid > vc[0].y + 20 && mid < vc[2].y - 20) break;
            scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + (mid < vc[0].y ? -0.1f : 0.1f));
            yield return Frames(2);
        }
        for (int attempt = 0; attempt < 3 && !G.Owned[toolId]; attempt++)
        {
            yield return Click(label);
            yield return Wait(0.4f);
        }
        Log($"  {t.Name}: owned {G.Owned[toolId]}");
    }

    static IEnumerator SelectByKey(int toolId)
    {
        var list = new List<int>();
        for (int i = 0; i < G.Content.Tools.Count; i++)
            if (G.Owned[i] && PlayerController.IsSelectable(G.Content.Tools[i].Behaviour)) list.Add(i);
        int slot = list.IndexOf(toolId);
        if (slot < 0 || slot > 8) { Log($"  tool {toolId} has no key"); yield break; }
        yield return Press(Key.Digit1 + slot);
        yield return Wait(0.3f);
    }

    static int Tx => (int)Math.Floor(Me.X);
    static int Ty => (int)Math.Floor(Me.Y);

    // ---------------------------------------------------------------- physics: which tiles have a collider

    static void ScanColliders()
    {
        if (physDistrict == G.District) return;
        physDistrict = G.District;
        physBlocked.Clear();
        var g = G.Grid;
        var me = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        int mismatch = 0, snowyBlocked = 0;
        var ex = new StringBuilder();
        for (int y = 0; y < g.Height; y++)
        for (int x = 0; x < g.Width; x++)
        {
            var hits = Physics2D.OverlapBoxAll(new Vector2(x + 0.5f, y + 0.5f), new Vector2(0.5f, 0.5f), 0);
            bool blocked = false;
            foreach (var h in hits)
            {
                if (h.isTrigger) continue;
                if (me != null && h.transform.IsChildOf(me.transform)) continue;
                if (h.attachedRigidbody != null && h.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic) continue;
                blocked = true;
                break;
            }
            if (!blocked) continue;
            int i = g.Index(x, y);
            physBlocked.Add(i);
            if (!g.IsSolid(x, y))
            {
                mismatch++;
                if (g.StartedSnowy(i)) { snowyBlocked++; if (snowyBlocked <= 12) ex.Append($" ({x},{y})d{g.Get(x, y)}"); }
            }
        }
        Log($"  colliders: {physBlocked.Count} tiles have a collider; {mismatch} of them are not solid in the snow grid; {snowyBlocked} of those have snow:{ex}");
        // Snowy tiles nobody can stand next to (every neighbour solid or a collider): 100 % impossible.
        int stuck = 0; var ex2 = new StringBuilder();
        int[] dx = { 1, -1, 0, 0 }, dy = { 0, 0, 1, -1 };
        for (int i = 0; i < g.Count; i++)
        {
            if (!g.StartedSnowy(i)) continue;
            int x = i % g.Width, y = i / g.Width;
            bool ok = false;
            for (int k = 0; k < 4 && !ok; k++)
            {
                int nx = x + dx[k], ny = y + dy[k];
                if (g.IsInside(nx, ny) && !g.IsSolid(nx, ny) && !physBlocked.Contains(g.Index(nx, ny))) ok = true;
            }
            if (!ok) { stuck++; if (stuck <= 12) ex2.Append($" ({x},{y})"); }
        }
        Verdict("M4/B6", stuck == 0, stuck == 0 ? $"{G.DistrictSpec.Name}: every snowy tile has a free tile next to it to dig from"
            : $"{G.DistrictSpec.Name}: {stuck} snowy tiles have no free tile next to them (100 % cannot be reached):{ex2}");
    }

    // ---------------------------------------------------------------- path finding and digging

    static readonly HashSet<int> avoid = new HashSet<int>();
    static bool Passable(int x, int y) => G.Grid.IsInside(x, y) && !G.Grid.IsSolid(x, y) && !physBlocked.Contains(G.Grid.Index(x, y)) && !avoid.Contains(G.Grid.Index(x, y));

    static int Cost(int x, int y)
    {
        var g = G.Grid;
        int c = 1;
        if (g.BlockAt(x, y) > 0) c += 3 * g.BlockAt(x, y);
        int over = g.Get(x, y) - G.WadeDepth;
        if (over > 0) c += 3 * over;
        return c;
    }

    /// <summary>A* from the player's tile to any goal tile; returns the tiles to step through (not the start).</summary>
    static List<Vector2Int> FindPath(Func<int, int, bool> isGoal, Vector2Int? hint = null)
    {
        var g = G.Grid;
        int W = g.Width, start = g.Index(Tx, Ty);
        var dist = new Dictionary<int, int> { [start] = 0 };
        var from = new Dictionary<int, int>();
        var open = new SortedSet<(int, int)>();
        int H(int i) => hint.HasValue ? Math.Abs(i % W - hint.Value.x) + Math.Abs(i / W - hint.Value.y) : 0;
        open.Add((H(start), start));
        int[] dx = { 1, -1, 0, 0 }, dy = { 0, 0, 1, -1 };
        int found = -1, guard = 0;
        while (open.Count > 0 && guard++ < 20000)
        {
            var top = open.Min; open.Remove(top);
            int i = top.Item2, x = i % W, y = i / W;
            if (isGoal(x, y)) { found = i; break; }
            for (int k = 0; k < 4; k++)
            {
                int nx = x + dx[k], ny = y + dy[k];
                if (!Passable(nx, ny)) continue;
                int ni = g.Index(nx, ny), nd = dist[i] + Cost(nx, ny);
                if (dist.TryGetValue(ni, out int old) && old <= nd) continue;
                if (dist.ContainsKey(ni)) open.Remove((old + H(ni), ni));
                dist[ni] = nd; from[ni] = i;
                open.Add((nd + H(ni), ni));
            }
        }
        if (found < 0) return null;
        var path = new List<Vector2Int>();
        for (int i = found; i != start; i = from[i]) path.Add(new Vector2Int(i % W, i / W));
        path.Reverse();
        return path;
    }

    static int stuckCount;
    public static float FeetY = 0.37f;

    /// <summary>Walks to the centre of an adjacent tile with WASD. False when blocked.</summary>
    static IEnumerator StepTo(Vector2Int t, Action<bool> done)
    {
        // The feet circle sits 0.25 above the body's centre; stand a little low so the feet fit inside the tile
        // (a body at the tile's centre pokes into the row above, see bug B7).
        float cx = t.x + 0.5f, cy = t.y + FeetY;
        float lastMove = Time.time;
        Vector2 lastPos = new Vector2(Me.X, Me.Y);
        while (true)
        {
            float dx = cx - Me.X, dy = cy - Me.Y;
            if (Math.Abs(dx) < 0.12f && Math.Abs(dy) < 0.09f) break;
            held.Remove(Key.W); held.Remove(Key.A); held.Remove(Key.S); held.Remove(Key.D);
            if (dx > 0.08f) held.Add(Key.D); else if (dx < -0.08f) held.Add(Key.A);
            if (dy > 0.06f) held.Add(Key.W); else if (dy < -0.06f) held.Add(Key.S);
            AimAt(cx + Math.Sign(dx) * 2, cy + Math.Sign(dy) * 2);
            yield return null;
            var pos = new Vector2(Me.X, Me.Y);
            if ((pos - lastPos).sqrMagnitude > 0.0004f) { lastPos = pos; lastMove = Time.time; }
            else if (Time.time - lastMove > 1.2f)
            {
                held.Remove(Key.W); held.Remove(Key.A); held.Remove(Key.S); held.Remove(Key.D);
                Log($"  STUCK walking from ({Me.X:0.00},{Me.Y:0.00}) to tile ({t.x},{t.y}) depth {G.Grid.Get(t.x, t.y)}");
                done(false);
                yield break;
            }
        }
        held.Remove(Key.W); held.Remove(Key.A); held.Remove(Key.S); held.Remove(Key.D);
        done(true);
    }

    /// <summary>Faces a neighbouring tile and holds the mouse button until it is at or below the target depth.</summary>
    static IEnumerator DigTile(int x, int y, int target, float timeout = 25f)
    {
        var g = G.Grid;
        float end = Time.time + timeout;
        while ((g.Get(x, y) > target || g.BlockAt(x, y) > 0) && Time.time < end)
        {
            if (Me.Carry.Count > 0 && G.Content.Tools[Me.Tool].TwoHanded) break;
            AimAt(x + 0.5f, y + 0.5f);
            lmb = true;
            yield return null;
        }
        lmb = false;
        yield return null;
    }

    /// <summary>Goes to a tile, digging a way where the snow is too deep. Digs corridors down to the wade depth.</summary>
    static IEnumerator GoTo(Func<int, int, bool> isGoal, Vector2Int hint, string what, Action<bool> done, int digTo = -1)
    {
        if (digTo < 0) digTo = G.WadeDepth;
        int replans = 0;
        while (replans < 12)
        {
            if (isGoal(Tx, Ty)) { done(true); yield break; }
            var path = FindPath(isGoal, hint);
            if (path == null) { Log($"  no path to {what}"); done(false); yield break; }
            bool ok = true;
            // Centre in the current tile first so facing and corners are clean.
            bool c = false;
            yield return StepTo(new Vector2Int(Tx, Ty), r => c = r);
            foreach (var t in path)
            {
                if (!G.Grid.CanWalk(t.x, t.y, G.WadeDepth)) yield return DigTile(t.x, t.y, digTo);
                if (!G.Grid.CanWalk(t.x, t.y, G.WadeDepth)) { ok = false; break; }
                bool stepped = false;
                yield return StepTo(t, r => stepped = r);
                if (!stepped)
                {
                    stuckCount++;
                    physBlocked.Add(G.Grid.Index(t.x, t.y));
                    Note("STUCK", $"could not walk into tile ({t.x},{t.y}) (depth {G.Grid.Get(t.x, t.y)}, not solid in the grid) from ({Me.X:0.00},{Me.Y:0.00}); treated as blocked");
                    ok = false;
                    break;
                }
            }
            if (ok && isGoal(Tx, Ty)) { done(true); yield break; }
            replans++;
        }
        done(false);
    }

    static IEnumerator WalkNear(float wx, float wy, float range, string what, Action<bool> done = null)
    {
        bool ok = false;
        yield return GoTo((x, y) => (x + 0.5f - wx) * (x + 0.5f - wx) + (y + 0.5f - wy) * (y + 0.5f - wy) <= range * range,
            new Vector2Int((int)wx, (int)wy), what, r => ok = r);
        if (!ok) Log($"  could not reach {what}");
        done?.Invoke(ok);
    }

    /// <summary>Stand next to a tile and dig it to 0 (reveals what is under it).</summary>
    static IEnumerator DigOut(int x, int y, string what)
    {
        bool ok = false;
        yield return GoTo((tx, ty) => Math.Abs(tx - x) + Math.Abs(ty - y) == 1, new Vector2Int(x, y), what, r => ok = r);
        if (!ok) { Log($"  could not get next to {what}"); yield break; }
        bool c = false;
        yield return StepTo(new Vector2Int(Tx, Ty), r => c = r);
        yield return DigTile(x, y, 0);
    }

    /// <summary>Dig out a valuable and walk over it.</summary>
    static IEnumerator TakeLoot(LootState l)
    {
        int x = (int)Math.Floor(l.X), y = (int)Math.Floor(l.Y);
        int before = Me.Pocket;
        yield return DigOut(x, y, "valuable");
        bool ok = false;
        yield return GoTo((tx, ty) => tx == x && ty == y, new Vector2Int(x, y), "valuable", r => ok = r);
        yield return Wait(0.3f);
        if (!l.Taken) Log($"  valuable at ({x},{y}) not taken (depth {G.Grid.Get(x, y)})");
    }

    static LootState NearestLoot(float maxDist = 999)
    {
        LootState best = null; float bd = maxDist * maxDist;
        foreach (var l in G.Loot)
        {
            if (l.Taken) continue;
            float dx = l.X - Me.X, dy = l.Y - Me.Y, d = dx * dx + dy * dy;
            if (d < bd) { bd = d; best = l; }
        }
        return best;
    }

    static DeviceState Dev(string name, bool key)
    {
        foreach (var d in G.Devices)
            if (G.Content.Devices[d.Spec].Name == name && d.IsKey == key && d.Status != DeviceStatus.Cracked) return d;
        return null;
    }

    // ---------------------------------------------------------------- the run

    static bool edges;
    static bool trailer;
    static bool prankOnly;

    public static string RunPrankTest(string runName) { prankOnly = true; return RunTrailer(runName); }

    public static string RunEdges(string runName)
    {
        edges = true;
        return Run(runName);
    }

    static IEnumerator Main()
    {
        Log(edges ? "Playtest bot: edge cases and likely mistakes, solo, real input. Test money is added where a case needs a tool."
                  : "Playtest bot: normal play in the Suburb, solo, real input (virtual keyboard and mouse).");
        yield return Wait(1f);
        yield return Phase(prankOnly ? PrankShot() : trailer ? TrailerPlay() : edges ? EdgePlay() : NormalPlay());
        Log("Run finished.");
        results?.WriteLine();
        foreach (var v in verdicts) results?.WriteLine(v);
        yield return Wait(1.5f);
        Stop();
    }

    // Runs a phase and logs an exception instead of dying silently.
    static IEnumerator Phase(IEnumerator inner)
    {
        var stack = new Stack<IEnumerator>();
        stack.Push(inner);
        while (stack.Count > 0 && running)
        {
            object cur;
            try
            {
                if (!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                cur = stack.Peek().Current;
            }
            catch (Exception e)
            {
                Log("BOT ERROR: " + e);
                yield break;
            }
            if (cur is IEnumerator nested) stack.Push(nested);
            else yield return cur;
        }
    }

    static IEnumerator NormalPlay()
    {
        // ---- N1 start a new game from the menu
        if (G == null || !S.InGame)
        {
            Step("N1", "Main menu: click New game (solo)");
            yield return Wait(1.5f);
            yield return Click("New game");
            yield return Wait(3f);
        }
        if (G == null || G.Grid == null) { Log("game did not start"); yield break; }
        Step("N1", "Game started");
        var spec = G.DistrictSpec;
        Verdict("N1", G.District == 0 && G.Cash == 0 && Me.Pocket == 0, $"new game in {spec.Name}, bank ${G.Cash}, tool {G.Content.Tools[Me.Tool].Name}");
        ScanColliders();
        yield return Wait(2f);

        // ---- N2/N3 walk on the start pad, bump into the deep snow around it
        Step("N2", "Walk around the cleared start pad");
        float x0 = Me.X;
        held.Add(Key.D); yield return Wait(1.2f); held.Remove(Key.D);
        held.Add(Key.S); yield return Wait(1.0f); held.Remove(Key.S);
        Verdict("N2", Math.Abs(Me.X - x0) > 0.5f, $"walked with D from x {x0:0.00} to {Me.X:0.00}");
        Step("N3", "Walk into the deep snow at the pad's edge (should stop)");
        held.Add(Key.D); yield return Wait(2.0f); held.Remove(Key.D);
        int tileX = Tx;
        Verdict("N3", G.Grid.Get(Tx, Ty) <= G.WadeDepth, $"stopped at tile ({Tx},{Ty}) depth {G.Grid.Get(Tx, Ty)}; next tile depth {G.Grid.Get(Tx + 1, Ty)}");

        // ---- M10 aim at your own tile
        Step("M10", "Aim right at the centre of the player's own tile and dig");
        {
            var g = G.Grid;
            int px = Tx, py = Ty;
            var before = new int[9];
            for (int k = 0; k < 9; k++) before[k] = g.Get(px - 1 + k % 3, py - 1 + k / 3);
            var pc = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            AimAt(Me.X + 0.6f, Me.Y); yield return Frames(5); // face right first, like a player who was digging right
            AimAt(px + 0.5f, py + 0.5f); yield return Frames(5);
            var shown = pc != null ? pc.Facing : Vector2.zero;
            lmb = true; yield return Frames(3); lmb = false; yield return Wait(0.6f);
            string changed = "";
            for (int k = 0; k < 9; k++) if (g.Get(px - 1 + k % 3, py - 1 + k / 3) != before[k]) changed += $" ({px - 1 + k % 3},{py - 1 + k / 3})";
            int sx = (int)shown.x, sy = (int)shown.y;
            bool own = g.Get(px, py) != before[4];
            string expect = $"({px + sx},{py + sy})";
            Verdict("M10", !own && (changed == "" || changed.Trim() == expect),
                $"shown facing ({sx},{sy}) → expected {expect}; tiles changed:{(changed == "" ? " none" : changed)}");
        }

        // ---- N4/N5 dig out the four coins at the pad's edge
        Step("N4", "Dig out the valuables around the start pad with the dustpan");
        for (int i = 0; i < 4; i++)
        {
            var l = NearestLoot(6f);
            if (l == null) break;
            int pocket = Me.Pocket;
            Step("N5", $"Dig to the {G.Content.Loot[l.Kind].Name} at ({(int)l.X},{(int)l.Y})");
            yield return TakeLoot(l);
            Verdict("N5", l.Taken && Me.Pocket > pocket, $"{G.Content.Loot[l.Kind].Name} taken, pocket ${pocket} → ${Me.Pocket}");
        }

        // ---- N6 bank, E1 bank again with an empty pocket
        Step("N6", "Walk to the $ and press E");
        yield return WalkNear(spec.BankX, spec.BankY, G.Rules.BankRange * 0.8f, "bank");
        int pocketBefore = Me.Pocket, bankBefore = G.Cash;
        yield return Press(Key.E);
        yield return Wait(0.5f);
        Verdict("N6", Me.Pocket == 0 && G.Cash == bankBefore + pocketBefore, $"banked ${pocketBefore}: bank ${bankBefore} → ${G.Cash}");
        Step("E1", "Press E at the $ again with an empty pocket");
        yield return Press(Key.E);
        yield return Wait(0.8f);
        Verdict("E1", G.Cash == bankBefore + pocketBefore, "no change; a toast should say the pocket is empty (see toast lines)");

        // ---- E2 open the shop with little money
        Step("E2", "Open the SHOP with too little money");
        yield return OpenShop();
        yield return Wait(0.3f);
        {
            var shovelBtn = FindButton("Buy $120");
            Verdict("E2", shovelBtn != null && !shovelBtn.Interactable, $"shovel button {(shovelBtn == null ? "not found" : shovelBtn.Interactable ? "clickable" : "greyed")} with ${G.Spendable(0)}");
            int cash = G.Cash;
            S.Buy(4); // a forced request for the snowblower
            yield return Frames(2);
            Verdict("E2", !G.Owned[4] && G.Cash == cash, "forced buy of the snowblower refused, money unchanged");
        }
        // E10: hold the mouse button with the shop open
        Step("E10", "Hold the mouse button on the snow while the shop is open");
        {
            int dugBefore = CountSnow();
            AimAt(Me.X + 1, Me.Y); // aim at a snowy neighbour
            mousePos = new Vector2(80, 80); // a corner of the screen, away from the shop's buttons
            lmb = true; yield return Wait(1.5f); lmb = false;
            Verdict("E10", CountSnow() == dugBefore, "no snow dug behind the open shop");
        }
        Step("M9", "Close the shop with Esc");
        yield return Press(Key.Escape);
        yield return Wait(0.6f);
        {
            var ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            Verdict("M9", ui != null && !ui.BlocksGameplay, "Esc closed the shop; gameplay not blocked");
            if (ui != null && ui.BlocksGameplay) { yield return Press(Key.Escape); yield return Wait(0.5f); }
        }

        // ---- E9 dig at a house wall and at the map edge
        Step("E9", "Dig against a solid tile (house / map edge)");
        {
            var g = G.Grid;
            int errors = 0;
            Application.logMessageReceived += Count;
            void Count(string c, string st, LogType t) { if (t == LogType.Exception || t == LogType.Error) errors++; }
            // Nearest solid tile next to a walkable one.
            bool found = false;
            for (int r = 1; r < 6 && !found; r++)
            for (int dx = -r; dx <= r && !found; dx++)
            for (int dy = -r; dy <= r && !found; dy++)
            {
                int sx = Tx + dx, sy = Ty + dy;
                if (!g.IsSolid(sx, sy)) continue;
                foreach (var n in new[] { new Vector2Int(sx + 1, sy), new Vector2Int(sx - 1, sy), new Vector2Int(sx, sy + 1), new Vector2Int(sx, sy - 1) })
                    if (g.IsInside(n.x, n.y) && g.CanWalk(n.x, n.y, G.WadeDepth) && !physBlocked.Contains(g.Index(n.x, n.y)) && FindPath((a, b) => a == n.x && b == n.y) != null)
                    {
                        bool ok = false;
                        yield return GoTo((a, b) => a == n.x && b == n.y, n, "wall", r2 => ok = r2);
                        bool c = false;
                        yield return StepTo(n, r2 => c = r2);
                        int snow = CountSnow();
                        AimAt(sx + 0.5f, sy + 0.5f);
                        lmb = true; yield return Wait(1.2f); lmb = false;
                        Verdict("E9", CountSnow() == snow && g.Get(sx, sy) == 0, $"dug at solid tile ({sx},{sy}) from ({n.x},{n.y}): nothing changed");
                        found = true;
                        break;
                    }
            }
            Application.logMessageReceived -= Count;
            Verdict("E9", errors == 0, $"{errors} errors in the console while digging at walls");
        }

        // ---- first device: the phone at (16,26), collecting valuables on the way
        var phone = Dev("Phone", false);
        DeviceState nearPhone = null;
        foreach (var d in G.Devices) if (d.Status == DeviceStatus.Buried && (nearPhone == null || Dist(d) < Dist(nearPhone))) nearPhone = d;
        Step("N8", $"Dig towards the nearest device ({G.Content.Devices[nearPhone.Spec].Name} at ({(int)nearPhone.X},{(int)nearPhone.Y})), picking up valuables near the way");
        yield return GrabLootOnTheWay(nearPhone.X, nearPhone.Y, 3);
        yield return DigOut((int)nearPhone.X, (int)nearPhone.Y, "device");
        yield return Wait(0.5f);
        Verdict("N8", nearPhone.Status == DeviceStatus.Loose, $"device shows after its tile is clear (status {nearPhone.Status})");
        Step("N9", "Press E next to the device");
        yield return WalkNear(nearPhone.X, nearPhone.Y, 1.0f, "device");
        yield return Press(Key.E);
        yield return Wait(0.4f);
        Verdict("N9", nearPhone.Status == DeviceStatus.Carried && Me.Carry.Contains(nearPhone.Id), $"carrying it ({nearPhone.Status})");

        // E6: drop and pick up again
        Step("E6", "Drop it with Q and pick it up again with E");
        yield return Press(Key.Q);
        yield return Wait(0.4f);
        bool dropped = nearPhone.Status == DeviceStatus.Loose;
        yield return Press(Key.E);
        yield return Wait(0.4f);
        Verdict("E6", dropped && nearPhone.Status == DeviceStatus.Carried, $"dropped (loose={dropped}), picked up again ({nearPhone.Status})");

        // N10 carry to the van and hand in
        Step("N10", "Carry it to the van and press E");
        yield return WalkNear(spec.VanX, spec.VanY, G.Rules.VanRange * 0.8f, "van");
        int cash0 = G.Cash, data0 = G.Data;
        yield return Press(Key.E);
        yield return Wait(0.5f);
        bool queued = nearPhone.Status == DeviceStatus.Queued || nearPhone.Status == DeviceStatus.Cracking;
        Verdict("N10", queued && Me.Carry.Count == 0, $"handed in, status {nearPhone.Status}");
        float crackStart = Time.time;

        // E7: E at the van with empty hands
        Step("E7", "Press E at the van with empty hands");
        yield return Press(Key.E);
        yield return Wait(1.5f);
        {
            var ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            Verdict("E7", ui != null && ui.BlocksGameplay, "the van screen opened");
            yield return Press(Key.Escape);
            yield return Wait(0.5f);
        }

        // While it cracks: clear the yard around the van, bank and shop ("clearing it out").
        Step("N14", "While the phone cracks: clear all the snow around the van, bank and shop");
        yield return ClearArea(1, 24, 8, 31);
        Step("N10", $"Cracking finished? status {nearPhone.Status}");
        while (nearPhone.Status != DeviceStatus.Cracked && Time.time - crackStart < 60) yield return Wait(0.5f);
        Verdict("N10", nearPhone.Status == DeviceStatus.Cracked && (G.Cash > cash0 || G.Data > data0),
            $"cracked in about {Time.time - crackStart:0} s (cracking time {G.Content.Devices[nearPhone.Spec].CrackFactor * 20:0} s); bank ${cash0} → ${G.Cash}, data {data0} → {G.Data}");

        // N11 read the file
        if (nearPhone.File >= 0)
        {
            Step("N11", "Open the van, Files tab, read the new file");
            yield return WalkNear(spec.VanX, spec.VanY, G.Rules.VanRange * 0.8f, "van");
            yield return Press(Key.E);
            yield return Wait(1f);
            yield return Click("Files");
            yield return Wait(1f);
            bool read = false;
            yield return Click("Read", r => read = r);
            yield return Wait(3f);
            Verdict("N11", read, "the file opened from the Files tab");
            yield return Press(Key.Escape);
            yield return Wait(0.5f);
            var ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            if (ui != null && ui.BlocksGameplay) { yield return Press(Key.Escape); yield return Wait(0.5f); }
        }

        // ---- more valuables until the shovel is affordable, then E3: pay with bank + pocket
        Step("N7", "Collect valuables until the shovel ($120) is affordable");
        float giveUp = Time.time + 420;
        while (G.Spendable(0) < 120 && Time.time < giveUp)
        {
            var l = NearestLoot();
            if (l == null) break;
            yield return TakeLoot(l);
            Log($"  pocket ${Me.Pocket}, bank ${G.Cash}");
        }
        Step("E3", "Go to the SHOP and buy the shovel (pocket first, then bank)");
        {
            int pocket = Me.Pocket, bank = G.Cash;
            yield return OpenShop();
            yield return Wait(0.3f);
            yield return Click("Buy $120");
            yield return Wait(1f);
            int fromPocket = Math.Min(pocket, 120);
            Verdict("N7", G.Owned[2], $"shovel owned={G.Owned[2]}");
            Verdict("E3", G.Owned[2] && Me.Pocket == pocket - fromPocket && G.Cash == bank - (120 - fromPocket),
                $"paid ${fromPocket} from the pocket and ${120 - fromPocket} from the bank (pocket ${pocket} → ${Me.Pocket}, bank ${bank} → ${G.Cash})");
            int cash = G.Cash;
            S.Buy(2); yield return Frames(2);
            Verdict("E4", G.Cash == cash, "buying the shovel again does nothing");
            yield return Press(Key.Escape);
            yield return Wait(0.6f);
        }
        Step("M8", "After buying: which tool is in the hand?");
        Note("M8", $"after buying, the tool in hand is {G.Content.Tools[Me.Tool].Name} (the shovel is not picked automatically)");
        yield return Press(Key.Digit2);
        yield return Wait(0.4f);
        string slot2 = G.Content.Tools[Me.Tool].Name;
        yield return Press(Key.Digit3);
        yield return Wait(0.4f);
        Verdict("M8", G.Content.Tools[Me.Tool].Name == "Shovel", $"key 2 selects {slot2}, key 3 selects {G.Content.Tools[Me.Tool].Name}");
        if (G.Content.Tools[Me.Tool].Name != "Shovel") { S.SelectTool(2); yield return Frames(2); }

        // ---- the key devices, leaving one found device on the ground (M1)
        var tablet = Dev("Tablet", false);
        var usb = Dev("USB stick", false);
        var key1 = Dev("USB stick", true);
        var key2 = Dev("Phone", true);
        Step("N8", $"Dig out the tablet at ({(int)tablet.X},{(int)tablet.Y}) with the shovel");
        yield return DigOut((int)tablet.X, (int)tablet.Y, "tablet");
        Step("M1", "Leave the tablet on the ground (a normal player may forget it)");
        Step("N8", $"Dig on to the first key device (USB stick at ({(int)key1.X},{(int)key1.Y}))");
        yield return DigOut((int)key1.X, (int)key1.Y, "key 1");
        yield return WalkNear(key1.X, key1.Y, 1.0f, "key 1");
        yield return Press(Key.E);
        yield return Wait(0.4f);
        Verdict("N9", key1.Status == DeviceStatus.Carried, $"key 1 carried ({key1.Status})");
        Step("N8", $"Carry it on to the second key device (phone at ({(int)key2.X},{(int)key2.Y})) and dig it out");
        yield return DigOut((int)key2.X, (int)key2.Y, "key 2");
        Step("E5", "Press E at the second key device while carrying the first");
        yield return WalkNear(key2.X, key2.Y, 1.0f, "key 2");
        yield return Press(Key.E);
        yield return Wait(0.4f);
        Verdict("E5", key2.Status == DeviceStatus.Loose && key1.Status == DeviceStatus.Carried && Me.Carry.Count == 1,
            $"hands full: key 2 stays {key2.Status}, still carrying key 1");

        Step("N10", "Take key 1 to the van, come back for key 2");
        yield return WalkNear(spec.VanX, spec.VanY, G.Rules.VanRange * 0.8f, "van");
        yield return Press(Key.E);
        yield return Wait(0.4f);
        Verdict("N10", key1.Status == DeviceStatus.Queued || key1.Status == DeviceStatus.Cracking, $"key 1 handed in ({key1.Status})");
        yield return WalkNear(key2.X, key2.Y, 1.0f, "key 2");
        yield return Press(Key.E);
        yield return Wait(0.4f);
        yield return WalkNear(spec.VanX, spec.VanY, G.Rules.VanRange * 0.8f, "van");
        yield return Press(Key.E);
        yield return Wait(0.4f);
        Verdict("N10", key2.Status == DeviceStatus.Queued || key2.Status == DeviceStatus.Cracking, $"key 2 handed in ({key2.Status})");

        // ---- E8 the locked gate, then N12/N13
        Step("E8", "Dig to the gate while the keys crack; press E there");
        yield return WalkNear(spec.GateX, spec.GateY, G.Rules.GateRange * 0.8f, "gate");
        if (!G.GateOpen)
        {
            yield return Press(Key.E);
            yield return Wait(0.8f);
            Verdict("E8", G.District == 0, $"locked gate: still in the Suburb, keys {G.KeysFound}/{spec.KeysNeeded} (see toast)");
        }
        else Note("E8", "the gate was already open when the bot reached it");
        float waitUntil = Time.time + 90;
        while (!G.GateOpen && Time.time < waitUntil) yield return Wait(0.5f);
        Verdict("N12", G.GateOpen, $"gate open with keys {G.KeysFound}/{spec.KeysNeeded}");

        // M1/M2: go back for the tablet? A normal player might not. Carry the USB stick instead (M2), tablet stays.
        if (usb != null && usb.Status == DeviceStatus.Buried)
        {
            Step("M2", $"Dig out the USB stick at ({(int)usb.X},{(int)usb.Y}) and carry it through the gate");
            yield return DigOut((int)usb.X, (int)usb.Y, "usb");
            yield return WalkNear(usb.X, usb.Y, 1.0f, "usb");
            yield return Press(Key.E);
            yield return Wait(0.4f);
            yield return WalkNear(spec.GateX, spec.GateY, G.Rules.GateRange * 0.8f, "gate");
        }
        int tabletId = tablet.Id, usbId = usb != null ? usb.Id : -1;
        var tabletStatus = tablet.Status;
        Step("N13", $"Press E at the open gate (the tablet is still {tabletStatus} in the Suburb)");
        yield return Press(Key.E);
        yield return Wait(4f);
        Verdict("N13", G.District == 1, $"now in {G.DistrictSpec.Name}");
        var t2 = G.Device(tabletId);
        Verdict("M1/B1", t2 != null, t2 == null ? $"the tablet found in the Suburb ({tabletStatus}) is gone after travelling: its cash and data are lost, with no warning"
            : $"tablet kept ({t2.Status})");
        if (usbId >= 0)
        {
            var u2 = G.Device(usbId);
            Verdict("M2", u2 != null && (u2.Status == DeviceStatus.Queued || u2.Status == DeviceStatus.Cracking || u2.Status == DeviceStatus.Cracked),
                $"the carried USB stick went into the van queue ({(u2 == null ? "gone" : u2.Status.ToString())})");
        }
        ScanColliders();
        // Start of Main Street: the start spot.
        Verdict("M3/B5", G.Grid.Get(Tx, Ty) <= G.WadeDepth, $"Main Street start tile ({Tx},{Ty}) depth {G.Grid.Get(Tx, Ty)}");
        yield return Wait(4f);
    }

    // ---------------------------------------------------------------- edge cases

    static IEnumerator EdgePlay()
    {
        if (S.InGame) { S.Leave(); yield return Wait(2f); }
        Step("SETUP", "Main menu: New game (solo)");
        yield return Click("New game");
        yield return Wait(3f);
        ScanColliders();
        var g = G.Grid;
        var spec = G.DistrictSpec;

        // ---- B7: a one-tile corridor with deep snow above and below
        Step("B7", "Dig a one-tile corridor east of the start pad (row 27, x 7-10), deep snow above and below");
        yield return GoTo((x, y) => x == 6 && y == 27, new Vector2Int(6, 27), "pad edge", r => { });
        for (int x = 7; x <= 10; x++)
        {
            bool c = false;
            yield return StepTo(new Vector2Int(x - 1, 27), r => c = r);
            yield return DigTile(x, 27, 1);
            yield return StepTo(new Vector2Int(x, 27), r => c = r);
        }
        Log($"  corridor: row 28 depths {g.Get(7, 28)}{g.Get(8, 28)}{g.Get(9, 28)}{g.Get(10, 28)}, row 26 depths {g.Get(7, 26)}{g.Get(8, 26)}{g.Get(9, 26)}{g.Get(10, 26)}");
        foreach (float feet in new[] { 0.56f, 0.5f, 0.37f })
        {
            FeetY = feet;
            bool c = false;
            yield return StepTo(new Vector2Int(6, 27), r => c = r);
            Step("B7", $"Stand at y = {Me.Y:0.00} (tile 27 + {Me.Y - 27:0.00}) and hold D for 2.5 s");
            float x0 = Me.X;
            held.Add(Key.D); yield return Wait(2.5f); held.Remove(Key.D);
            yield return Wait(0.3f);
            bool through = Me.X > 10.2f;
            Verdict("B7", through, through ? $"from y {Me.Y:0.00}: walked the whole corridor" :
                $"from y {Me.Y:0.00}: stopped at x {Me.X:0.00} after starting at {x0:0.00}, on clear ground, in a one-tile corridor under deep snow");
            // Walk back to the start of the corridor.
            yield return GoTo((x, y) => x == 6 && y == 27, new Vector2Int(6, 27), "pad edge", r => { });
        }
        FeetY = 0.37f;

        // ---- test money, then the tools the cases need
        G.Cash += 6000;
        G.Changed();
        Step("SETUP", "Test money: +$6000 in the bank (only for these cases)");
        yield return OpenShop();
        foreach (int id in new[] { 2, 4, 7 }) yield return BuyInShop(id);
        Verdict("SETUP", G.Owned[2] && G.Owned[4] && G.Owned[7], $"shovel {G.Owned[2]}, snowblower {G.Owned[4]}, flamethrower {G.Owned[7]} bought in the shop");
        yield return Press(Key.Escape);
        yield return Wait(0.5f);
        Note("M8", $"after buying, the tool in hand is still {G.Content.Tools[Me.Tool].Name}");
        yield return SelectByKey(2);

        // ---- E11 / B3: snowblower while carrying a device
        var phone = G.Devices.Find(d => G.Content.Devices[d.Spec].Name == "Phone" && !d.IsKey && (int)d.X == 16 && (int)d.Y == 26);
        Step("E11", $"Dig out the phone at ({(int)phone.X},{(int)phone.Y}) with the shovel and pick it up");
        yield return DigOut((int)phone.X, (int)phone.Y, "phone");
        yield return WalkNear(phone.X, phone.Y, 1.0f, "phone");
        yield return Press(Key.E);
        yield return Wait(0.3f);
        Step("E11", "Switch to the snowblower (two-handed) and hold the mouse button on snow");
        yield return SelectByKey(4);
        {
            int toasts = seenToasts.Count;
            // aim at a snowy neighbour
            Vector2Int? target = null;
            foreach (var n in new[] { new Vector2Int(Tx, Ty + 1), new Vector2Int(Tx + 1, Ty), new Vector2Int(Tx, Ty - 1), new Vector2Int(Tx - 1, Ty) })
                if (g.Get(n.x, n.y) > 0) { target = n; break; }
            if (target == null) Log("  no snowy neighbour for E11");
            else
            {
                int before = CountSnow();
                AimAt(target.Value.x + 0.5f, target.Value.y + 0.5f);
                lmb = true; yield return Wait(1.5f); lmb = false;
                yield return Wait(0.3f);
                bool dug = CountSnow() != before;
                Verdict("E11", !dug, $"the snowblower does not dig while carrying (snow changed: {dug})");
                Verdict("B3", seenToasts.Count > toasts, seenToasts.Count > toasts ? "a message said why" : "nothing tells the player why the snowblower does nothing (no toast, no sound)");
            }
        }

        // ---- E12: snow thrown onto a found device buries it again
        Step("E12", "Drop the phone on cleared ground, then blow snow onto it from 5 tiles away");
        {
            // Find a row where the bot can stand at x, there is snow at x+1 and the phone lies at x+5.
            yield return SelectByKey(2);
            yield return Press(Key.Q);
            yield return Wait(0.3f);
            int lx = (int)Math.Floor(phone.X), ly = (int)Math.Floor(phone.Y);
            // Stand 5 tiles away facing the phone: the blower hits the tile 4 before it and throws that snow onto it.
            Vector2Int? dirFound = null;
            foreach (var d in new[] { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) })
            {
                int hx = lx - 4 * d.x, hy = ly - 4 * d.y, sx2 = lx - 5 * d.x, sy2 = ly - 5 * d.y;
                if (g.Get(hx, hy) < 2 || !Passable(sx2, sy2) || g.IsProtected(lx, ly)) continue;
                avoid.Add(g.Index(hx, hy));
                bool can = FindPath((x, y) => x == sx2 && y == sy2) != null;
                avoid.Clear();
                if (can) { dirFound = d; break; }
            }
            if (dirFound == null) { Log("  no spot to blow from"); }
            else
            {
                var d = dirFound.Value;
                int hx = lx - 4 * d.x, hy = ly - 4 * d.y, sx2 = lx - 5 * d.x, sy2 = ly - 5 * d.y;
                Log($"  phone at ({lx},{ly}) {phone.Status}; blow from ({sx2},{sy2}) at snow ({hx},{hy}) depth {g.Get(hx, hy)}");
                avoid.Add(g.Index(hx, hy));
                bool ok = false;
                yield return GoTo((x, y) => x == sx2 && y == sy2, new Vector2Int(sx2, sy2), "blower spot", r => ok = r);
                avoid.Clear();
                yield return SelectByKey(4);
                bool c = false;
                yield return StepTo(new Vector2Int(sx2, sy2), r => c = r);
                int before = g.Get(lx, ly);
                AimAt(hx + 0.5f, hy + 0.5f);
                lmb = true; yield return Frames(3); lmb = false;
                yield return Wait(0.5f);
                Verdict("E12", g.Get(lx, ly) > before && phone.Status == DeviceStatus.Buried,
                    $"blown snow landed on the phone's tile (depth {before} → {g.Get(lx, ly)}); the phone is {phone.Status}");
            }
            yield return SelectByKey(2);
            yield return DigOut(lx, ly, "phone again");
            yield return Wait(0.3f);
            Verdict("E12", phone.Status == DeviceStatus.Loose, $"after digging it out again the phone is {phone.Status}");
        }

        // ---- E13: a friend standing where the snow lands gets buried, then can walk out
        Step("E13", "A second (still) player stands where the blower's snow lands");
        {
            Host.AddPlayer(G, 1, "Test friend");
            var f = G.Players[1];
            int lx = Tx + 5, ly = Ty;
            f.X = lx + 0.5f; f.Y = ly + 0.37f;
            G.Changed();
            yield return Wait(0.5f);
            yield return SelectByKey(4);
            int hit = Tx + 1;
            if (g.Get(hit, ly) == 0) { g.SetDepth(g.Index(hit, ly), 2); Log("  (put 2 snow on the hit tile so there is snow to throw)"); }
            AimAt(hit + 0.5f, ly + 0.5f);
            lmb = true; yield return Wait(0.3f); lmb = false;
            yield return Wait(0.2f);
            bool stuck = f.StuckLeft > 0;
            Verdict("E13", stuck, $"friend buried: stuck {f.StuckLeft:0.0} s, landing tile depth {g.Get(lx, ly)}");
            yield return Wait(2.5f);
            Verdict("E13", f.StuckLeft <= 0 && G.Grid.BlocksMove(f.X + 0.3f, f.Y + 0.25f, 0.252f, f.X, f.Y + 0.25f, G.WadeDepth, S.Config.wallTopGap) == false,
                "after 2 s the friend is free and can walk out of the snow that landed on them");
            Host.RemovePlayer(G, 1);
            G.Changed();
        }

        // ---- E14: ice blocks
        Step("E14", "Ice blocks: count shovel hits to break one, then the flamethrower and the snowblower");
        {
            var blocks = new List<Vector2Int>();
            for (int i = 0; i < g.Count; i++) if (g.BlockAt(i) > 0) blocks.Add(new Vector2Int(i % g.Width, i / g.Width));
            blocks.Sort((a, b) => (Math.Abs(a.x - Tx) + Math.Abs(a.y - Ty)).CompareTo(Math.Abs(b.x - Tx) + Math.Abs(b.y - Ty)));
            Log($"  {blocks.Count} ice blocks in {spec.Name}");
            if (blocks.Count >= 1)
            {
                var b = blocks[0];
                yield return SelectByKey(2);
                yield return GoTo((x, y) => Math.Abs(x - b.x) + Math.Abs(y - b.y) == 1, b, "ice block", r => { });
                bool c = false;
                yield return StepTo(new Vector2Int(Tx, Ty), r => c = r);
                int hits = 0;
                int hp = g.BlockAt(b.x, b.y);
                int chips = 0;
                Action<GameEvent> onChip = e => { if (e.Kind == EventKind.IceChipped && (int)e.X == b.x && (int)e.Y == b.y) chips++; };
                S.GameEvent += onChip;
                float until = Time.time + 15;
                AimAt(b.x + 0.5f, b.y + 0.5f);
                lmb = true;
                while (g.BlockAt(b.x, b.y) > 0 && Time.time < until) yield return null;
                lmb = false;
                S.GameEvent -= onChip;
                Verdict("E14", g.BlockAt(b.x, b.y) == 0 && chips == hp, $"block at ({b.x},{b.y}) with {hp} hit points broke after {chips} shovel hits");
                // Blower and flamethrower on the next ones.
                foreach (var tool in new[] { 4, 7 })
                {
                    Vector2Int? nb = null;
                    foreach (var o in blocks) if (g.BlockAt(o.x, o.y) > 0) { nb = o; break; }
                    if (nb == null) break;
                    var t = nb.Value;
                    yield return GoTo((x, y) => Math.Abs(x - t.x) + Math.Abs(y - t.y) == 1, t, "ice block", r => { });
                    yield return StepTo(new Vector2Int(Tx, Ty), r => c = r);
                    yield return SelectByKey(tool);
                    int before = g.BlockAt(t.x, t.y);
                    AimAt(t.x + 0.5f, t.y + 0.5f);
                    lmb = true; yield return Frames(2); lmb = false;
                    yield return Wait(0.6f);
                    if (tool == 4) Verdict("E14", g.BlockAt(t.x, t.y) == before, $"snowblower on the block at ({t.x},{t.y}): {before} → {g.BlockAt(t.x, t.y)} hit points (should not change)");
                    else Verdict("E14", g.BlockAt(t.x, t.y) == 0, $"flamethrower on the block at ({t.x},{t.y}): {before} → {g.BlockAt(t.x, t.y)} hit points (should melt at once)");
                }
            }
        }

        // ---- B2 / M11: the sled
        Step("M11", "Buy the sled; how many devices can be carried?");
        yield return OpenShop();
        yield return BuyInShop(3);
        yield return Press(Key.Escape);
        yield return Wait(0.4f);
        Verdict("M11/B2", G.CarryCapacity == G.Rules.SledCapacity,
            $"sled owned {G.Owned[3]}: carry capacity {G.CarryCapacity} (hands {G.Rules.HandCapacity} + sled {G.Rules.SledCapacity}); the plan and the shop say the sled carries {G.Rules.SledCapacity}");

        // ---- M7: E near the van with a device in hand and a loose device next to it
        Step("M7", "Carry the phone to the van while another found device lies next to the van, press E");
        {
            yield return SelectByKey(2);
            yield return WalkNear(phone.X, phone.Y, 1.0f, "phone");
            yield return Press(Key.E);
            yield return Wait(0.3f);
            yield return WalkNear(spec.VanX, spec.VanY, 1.5f, "van");
            // a second device dropped by the friend earlier is not available; use the bot's own: drop, take one step, press E
            var carried = Me.Carry.Count;
            yield return Press(Key.E);
            yield return Wait(0.4f);
            Verdict("M7", Me.Carry.Count == 0 && (phone.Status == DeviceStatus.Queued || phone.Status == DeviceStatus.Cracking),
                $"E at the van with a device in hand hands it in ({phone.Status}) rather than opening the van screen");
            var ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            if (ui != null && ui.BlocksGameplay) { yield return Press(Key.Escape); yield return Wait(0.4f); }
        }
        yield return Wait(2f);
    }

    static float Dist(DeviceState d) => (d.X - Me.X) * (d.X - Me.X) + (d.Y - Me.Y) * (d.Y - Me.Y);

    static int CountSnow()
    {
        int n = 0; var g = G.Grid;
        for (int i = 0; i < g.Count; i++) n += g.Get(i);
        return n;
    }

    // Picks up valuables within `detour` tiles of the straight line to the target, nearest first.
    static IEnumerator GrabLootOnTheWay(float tx, float ty, float detour)
    {
        for (int k = 0; k < 6; k++)
        {
            LootState best = null; float bd = float.MaxValue;
            foreach (var l in G.Loot)
            {
                if (l.Taken) continue;
                // distance from l to segment me→target
                Vector2 a = new Vector2(Me.X, Me.Y), b = new Vector2(tx, ty), p = new Vector2(l.X, l.Y);
                var ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.001f, ab.sqrMagnitude));
                float off = (a + ab * t - p).magnitude;
                if (off > detour || t >= 0.98f) continue;
                float d = (p - a).sqrMagnitude;
                if (d < bd) { bd = d; best = l; }
            }
            if (best == null) yield break;
            Step("N5", $"Valuable near the way: {G.Content.Loot[best.Kind].Name} at ({(int)best.X},{(int)best.Y})");
            yield return TakeLoot(best);
        }
    }

    /// <summary>Digs every snowy tile in a rectangle to 0, row by row.</summary>
    static IEnumerator ClearArea(int x0, int y0, int x1, int y1)
    {
        var g = G.Grid;
        for (int pass = 0; pass < 2; pass++)
        for (int y = y1; y >= y0; y--)
        for (int x = x0; x <= x1; x++)
        {
            if (g.Get(x, y) == 0 && g.BlockAt(x, y) == 0) continue;
            if (g.IsSolid(x, y)) continue;
            yield return DigOut(x, y, $"snow at ({x},{y})");
            var l = NearestLoot(1.5f);
            if (l != null && G.Grid.Get((int)l.X, (int)l.Y) == 0) yield return TakeLoot(l);
        }
        int left = 0;
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) if (!g.IsSolid(x, y) && g.Get(x, y) > 0) left++;
        Verdict("N14", left == 0, $"area ({x0},{y0})-({x1},{y1}) cleared: {left} snowy tiles left; district {g.ClearedShare * 100:0.0}% cleared");
    }

    // ---------------------------------------------------------------- trailer: every tool, shot by shot

    static StreamWriter shots;

    /// <summary>Records a showcase of every tool for the trailer, at 20 frames a second. Shots are marked in
    /// shots.txt (name, first and last frame) for tools/playtest/make_trailer.py. The bot moves the player between
    /// shots (a cut in the trailer) and gives itself test money; everything on screen is real play through real input.</summary>
    public static string RunTrailer(string runName)
    {
        trailer = true;
        CaptureEvery = 0.05f;
        var r = Run(runName);
        shots = new StreamWriter(Path.Combine(dir, "shots.txt"), false, Encoding.UTF8) { AutoFlush = true };
        return r;
    }

    static string shotName;
    static void ShotStart(string name) { shotName = name; shots?.WriteLine($"START {name} {frames}"); Log("SHOT " + name); }
    static void ShotEnd() { shots?.WriteLine($"END {shotName} {frames}"); }

    static IEnumerator Shot(string name, float seconds) { ShotStart(name); yield return Wait(seconds); ShotEnd(); }

    static void Teleport(float x, float y)
    {
        var pc = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        var rb = pc.GetComponent<Rigidbody2D>();
        rb.position = new Vector2(x, y);
        rb.linearVelocity = Vector2.zero;
        pc.transform.position = new Vector3(x, y, pc.transform.position.z);
        Host.SetPosition(G, S.LocalId, x, y);
        var camf = UnityEngine.Object.FindAnyObjectByType<CameraFollow>();
        if (camf != null) camf.transform.position = new Vector3(x, y, camf.transform.position.z);
    }

    /// <summary>Holds a move key and the mouse button with the aim kept just in front of the player.</summary>
    static IEnumerator UseWhileMoving(Key? move, Vector2 aim, float seconds)
    {
        float end = Time.time + seconds;
        if (move.HasValue) held.Add(move.Value);
        lmb = true;
        while (Time.time < end)
        {
            AimAt(Me.X + aim.x * 1.3f, Me.Y + 0.3f + aim.y * 1.3f);
            yield return null;
        }
        lmb = false;
        if (move.HasValue) held.Remove(move.Value);
        yield return Wait(0.1f);
    }

    static IEnumerator Hold(Key k, float seconds) { held.Add(k); yield return Wait(seconds); held.Remove(k); }

    static IEnumerator TrailerPlay()
    {
        if (S.InGame) { S.Leave(); yield return Wait(2f); }
        mousePos = new Vector2(-50, -50);
        yield return Shot("menu", 2.5f);
        yield return Click("New game");
        yield return Wait(3f);
        G.PranksOn = true;

        // ---- the start: a dustpan and a lot of snow
        AimAt(Me.X + 2, Me.Y);
        yield return Wait(0.6f);
        ShotStart("dustpan");
        Teleport(5.5f, 27.5f);
        yield return UseWhileMoving(Key.D, Vector2.right, 4f);
        ShotEnd();

        // ---- shop: test money, buy the shovel by hand
        G.Cash += 40000; G.Data += 5000; G.Changed();
        Teleport(5.6f, 28.4f);
        yield return Wait(0.5f);
        ShotStart("shop");
        yield return OpenShop();
        yield return Wait(0.6f);
        yield return BuyInShop(2);
        yield return Wait(0.8f);
        yield return BuyInShop(4);
        yield return Wait(0.8f);
        yield return BuyInShop(7);
        yield return Wait(1.0f);
        ShotEnd();
        yield return Press(Key.Escape);
        foreach (int id in new[] { 5, 6, 9, 11, 12, 15 }) { S.Buy(id); yield return Wait(0.15f); }
        yield return Wait(0.5f);

        // ---- shovel
        yield return SelectByKey(2);
        Teleport(10.5f, 26.5f);
        yield return Wait(0.6f);
        ShotStart("shovel");
        yield return UseWhileMoving(Key.D, Vector2.right, 4.5f);
        ShotEnd();

        // ---- snowblower
        yield return SelectByKey(4);
        Teleport(14.5f, 13.5f);
        yield return Wait(0.6f);
        ShotStart("blower");
        yield return UseWhileMoving(Key.D, Vector2.right, 4.2f);
        ShotEnd();

        // ---- salt
        yield return SelectByKey(5);
        Teleport(15.5f, 33.5f);
        yield return Wait(0.6f);
        ShotStart("salt");
        yield return UseWhileMoving(Key.D, Vector2.right, 3.5f);
        yield return Wait(1.5f);
        ShotEnd();

        // ---- flamethrower through ice
        yield return SelectByKey(7);
        Teleport(19.5f, 20.5f);
        yield return Wait(0.6f);
        ShotStart("flame");
        yield return UseWhileMoving(Key.D, Vector2.right, 4.5f);
        ShotEnd();

        // ---- plow truck down the main street
        Teleport(2.5f, 23.5f);
        yield return SelectByKey(6);
        yield return Wait(0.8f);
        ShotStart("plow");
        yield return Hold(Key.D, 4.5f);
        ShotEnd();
        yield return SelectByKey(7);

        // ---- heaters on the streets
        Teleport(8.5f, 30.5f);
        yield return Wait(0.6f);
        ShotStart("heaters");
        S.Buy(13);
        yield return Wait(5f);
        ShotEnd();

        // ---- plow bots
        Teleport(5.5f, 26.5f);
        yield return Wait(0.4f);
        ShotStart("bots");
        S.Buy(14);
        yield return Wait(5f);
        ShotEnd();

        // ---- sprinklers
        Teleport(22.5f, 26.6f);
        yield return Wait(0.6f);
        ShotStart("sprinkler");
        yield return Press(Key.E);
        yield return Wait(2.5f);
        ShotEnd();

        // ---- drone scan
        yield return SelectByKey(11);
        Teleport(30.5f, 12.5f);
        yield return Wait(0.6f);
        ShotStart("drone");
        AimAt(Me.X + 1, Me.Y);
        lmb = true; yield return Frames(4); lmb = false;
        yield return Wait(2.5f);
        ShotEnd();

        // ---- signal booster
        yield return SelectByKey(12);
        Teleport(27.5f, 12.5f);
        yield return Wait(0.6f);
        ShotStart("booster");
        AimAt(Me.X + 1, Me.Y);
        lmb = true; yield return Frames(4); lmb = false;
        yield return Wait(3f);
        ShotEnd();

        yield return PrankShot();

        // ---- key devices: flame them out, carry them to the van, crack them
        yield return SelectByKey(7);
        foreach (var at in new[] { new Vector2(46.5f, 6.5f), new Vector2(43.5f, 13.5f) })
        {
            Teleport(at.x, at.y);
            yield return Wait(0.6f);
            ShotStart("dig-device");
            yield return UseWhileMoving(null, Vector2.down, 1.0f);
            yield return Hold(Key.S, 0.45f);
            yield return Wait(0.3f);
            yield return Press(Key.E);
            yield return Wait(1.2f);
            ShotEnd();
            Teleport(4.5f, 27.0f);
            yield return Wait(0.7f);
            ShotStart("van");
            yield return Press(Key.E);
            yield return Wait(2.5f);
            ShotEnd();
        }

        // ---- the gate
        float waitUntil = Time.time + 60f;
        ShotStart("cracking");
        while (!G.GateOpen && Time.time < waitUntil) yield return Wait(0.5f);
        yield return Wait(2.5f);
        ShotEnd();
        Log($"  gate open {G.GateOpen}");
        Teleport(9.5f, 45.2f);
        yield return Wait(0.7f);
        ShotStart("gate");
        yield return Press(Key.E);
        yield return Wait(4f);
        ShotEnd();
    }

    static IEnumerator PrankShot()
    {
        // ---- pranks: a friend joins; snowball, then bury them with the blower
        if (prankOnly)
        {
            if (S.InGame) { S.Leave(); yield return Wait(2f); }
            yield return Click("New game");
            yield return Wait(3f);
            G.Owned[4] = true; G.Changed();
        }
        G.PranksOn = true;
        var blower = G.Content.Tools[4];
        Teleport(26.5f, 37.5f);
        Host.AddPlayer(G, 1, "Sam");
        Host.SetPosition(G, 1, 26.5f + 1 + Math.Max(1, blower.ThrowDistance), 37.5f);
        G.Changed();
        yield return SelectByKey(4);
        yield return Wait(0.8f);
        ShotStart("prank");
        AimAt(G.Players[1].X, G.Players[1].Y + 0.3f);
        yield return Wait(0.2f);
        yield return Press(Key.F);
        yield return Wait(0.9f);
        yield return Press(Key.F);
        yield return Wait(0.9f);
        G.Players[1].BuryImmuneLeft = 0;
        Log($"  before blow: me ({Me.X:0.00},{Me.Y:0.00}) tool {G.Content.Tools[Me.Tool].Name} carry {Me.Carry.Count} sam ({G.Players[1].X:0.00},{G.Players[1].Y:0.00}) front depth {G.Grid.Get(Tx + 1, Ty)} sam depth {G.Grid.Get((int)G.Players[1].X, (int)G.Players[1].Y)}");
        yield return UseWhileMoving(null, Vector2.right, 1.6f);
        Log($"  after blow: front depth {G.Grid.Get(Tx + 1, Ty)} sam depth {G.Grid.Get((int)G.Players[1].X, (int)G.Players[1].Y)} sam stuck {G.Players[1].StuckLeft:0.0}");
        yield return Wait(1.5f);
        ShotEnd();
        Host.RemovePlayer(G, 1);
        G.Changed();

    }
}
