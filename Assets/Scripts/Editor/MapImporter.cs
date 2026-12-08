using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>
/// TEMPORARY (milestones 1-7): turns the district PNG layers in docs/maps/ into district scenes and District assets.
/// Run by hand from the menu. It only creates what does not exist yet and never overwrites a scene or asset, so hand
/// edits are safe. Delete this file once the owner has approved every district.
/// </summary>
public static class MapImporter
{
    const string MapsFolder = "docs/maps";
    const string SceneFolder = "Assets/Scenes/Districts";
    const string DefFolder = "Assets/Data/Districts";
    const string TileFolder = "Assets/Tiles";
    const string Town = "Assets/ThirdParty/Kenney/TinyTown/Tiles/tile_{0:0000}.png";
    const string City = "Assets/ThirdParty/Kenney/TinyCity/Tiles/tile_{0:0000}.png";
    const string Factory = "Assets/ThirdParty/Kenney/TinyFactory/Tiles/tile_{0:0000}.png";

    [Serializable] class DistrictList { public DistrictEntry[] districts; }
    [Serializable] class DistrictEntry
    {
        public string name;
        public string display;
        public string intro;
        public string[] devices;
        public int keysNeeded;
        public bool weatherMachine;
    }

    static readonly Dictionary<Color32, string> GroundColours = new Dictionary<Color32, string>
    {
        { C(99, 199, 77), "grass" }, { C(90, 105, 136), "road" }, { C(192, 203, 220), "sidewalk" }, { C(184, 111, 80), "path" },
        { C(115, 62, 57), "dirt" }, { C(228, 166, 114), "plaza" }, { C(58, 68, 102), "factory" }, { C(139, 155, 180), "parking" },
    };

    static readonly Dictionary<Color32, string> ObjectColours = new Dictionary<Color32, string>
    {
        { C(228, 59, 68), "house_red" }, { C(139, 155, 180), "house_grey" }, { C(162, 38, 51), "shop_brick" }, { C(184, 111, 80), "shop_brown" },
        { C(62, 137, 72), "tree" }, { C(99, 199, 77), "bush" }, { C(115, 62, 57), "fence" }, { C(0, 153, 219), "car" }, { C(254, 231, 97), "lamp" },
        { C(38, 43, 68), "machine_block" }, { C(247, 118, 34), "crate" }, { C(18, 78, 137), "rack" }, { C(254, 174, 52), "barrier" },
        { C(255, 0, 255), "device" }, { C(255, 255, 0), "key" }, { C(255, 255, 255), "van" }, { C(0, 255, 255), "gate" },
        { C(44, 232, 245), "sprinkler" }, { C(255, 128, 0), "weather" }, { C(0, 255, 0), "start" },
        { C(159, 232, 255), "ice_block" },
    };

    static readonly HashSet<string> Buildings = new HashSet<string> { "house_red", "house_grey", "shop_brick", "shop_brown", "machine_block" };

    static Color32 C(byte r, byte g, byte b) => new Color32(r, g, b, 255);

    [MenuItem("Snow-Den/Import District Maps (temporary)")]
    public static void ImportAll()
    {
        var list = JsonUtility.FromJson<DistrictList>(File.ReadAllText(Path.Combine(MapsFolder, "districts.json")));
        var library = AssetDatabase.LoadAssetAtPath<ContentLibrary>("Assets/Data/Config/ContentLibrary.asset");
        var report = new List<string>();
        for (int i = 0; i < list.districts.Length; i++)
            report.Add(Import(list.districts[i], i, library));
        AssetDatabase.SaveAssets();
        Debug.Log("Map import:\n" + string.Join("\n", report));
    }

    /// <summary>
    /// Districts imported before ice blocks existed: copies only the ice block markers from objects.png into each
    /// district's data. Touches nothing else.
    /// </summary>
    [MenuItem("Snow-Den/Update Ice Blocks From Maps (temporary)")]
    public static void UpdateIceBlocks()
    {
        var list = JsonUtility.FromJson<DistrictList>(File.ReadAllText(Path.Combine(MapsFolder, "districts.json")));
        var report = new List<string>();
        for (int n = 0; n < list.districts.Length; n++)
        {
            var e = list.districts[n];
            var def = AssetDatabase.LoadAssetAtPath<DistrictDef>($"{DefFolder}/{n + 1:00}_{e.name}.asset");
            if (def == null || def.flags == null) { report.Add($"{e.name}: no district data, skipped"); continue; }
            var objects = Load(Path.Combine(MapsFolder, e.name, "objects.png"));
            int w = def.size.x, count = 0;
            for (int y = 0; y < def.size.y; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    Color32 o = objects.GetPixel(x, y);
                    o.a = 255;
                    bool ice = ObjectColours.TryGetValue(o, out var name) && name == "ice_block" &&
                               (def.flags[i] & (DistrictDef.FlagSolid | DistrictDef.FlagProtected)) == 0;
                    def.flags[i] = (byte)(ice ? def.flags[i] | DistrictDef.FlagIceBlock : def.flags[i] & ~DistrictDef.FlagIceBlock);
                    if (ice) count++;
                }
            EditorUtility.SetDirty(def);
            report.Add($"{e.name}: {count} ice blocks");
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Ice blocks: " + string.Join(", ", report));
    }

    static string Import(DistrictEntry e, int index, ContentLibrary library)
    {
        string scenePath = $"{SceneFolder}/{e.name}.unity";
        string defPath = $"{DefFolder}/{index + 1:00}_{e.name}.asset";
        if (File.Exists(scenePath) || File.Exists(defPath)) return $"{e.name}: already imported, skipped";

        var ground = Load(Path.Combine(MapsFolder, e.name, "ground.png"));
        var snow = Load(Path.Combine(MapsFolder, e.name, "snow.png"));
        var objects = Load(Path.Combine(MapsFolder, e.name, "objects.png"));
        int w = ground.width, h = ground.height;

        string[,] obj = new string[w, h];
        string[,] gnd = new string[w, h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color32 g = ground.GetPixel(x, y);
                g.a = 255;
                gnd[x, y] = GroundColours.TryGetValue(g, out var gn) ? gn : "grass";
                Color32 o = objects.GetPixel(x, y);
                if (o.a < 128) continue;
                o.a = 255;
                obj[x, y] = ObjectColours.TryGetValue(o, out var on) ? on : null;
            }

        var def = ScriptableObject.CreateInstance<DistrictDef>();
        def.displayName = e.display;
        def.sceneName = e.name;
        def.size = new Vector2Int(w, h);
        def.keysNeeded = e.keysNeeded;
        def.hasWeatherMachine = e.weatherMachine;
        def.intro = e.intro;
        def.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Made/Music/GameTheme.wav");
        def.startDepth = new byte[w * h];
        def.flags = new byte[w * h];

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        var root = new GameObject("District");
        SceneManager.MoveGameObjectToScene(root, scene);
        var ds = root.AddComponent<DistrictScene>();
        ds.def = def;
        var grid = new GameObject("Grid", typeof(Grid));
        grid.transform.SetParent(root.transform, false);
        var groundMap = MakeTilemap(grid.transform, "Ground", -100, false, false);
        var buildMap = MakeTilemap(grid.transform, "Buildings", 0, true, true);
        var propMap = MakeTilemap(grid.transform, "Props", 0, true, true);
        var canopyMap = MakeTilemap(grid.transform, CanopyName, CanopyOrder, false, false);

        var rnd = new System.Random(index * 31 + 7);
        var keys = new List<Vector2Int>();
        var spawns = new List<Vector2Int>();
        var sprinklers = new List<Transform>();
        Vector2Int van = new Vector2Int(3, h / 2 + 3);
        var done = new bool[w, h];

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                var cell = new Vector3Int(x, y, 0);
                string gn = gnd[x, y];
                groundMap.SetTile(cell, GroundTile(gn, rnd));
                if (gn == "road") def.flags[i] |= DistrictDef.FlagStreet;
                def.startDepth[i] = (byte)Mathf.Clamp(Mathf.RoundToInt(((Color32)snow.GetPixel(x, y)).r / 60f), 0, 4);

                string o = obj[x, y];
                if (o == null || done[x, y]) continue;
                if (Buildings.Contains(o))
                {
                    int bw = 1, bh = 1;
                    while (x + bw < w && obj[x + bw, y] == o && !done[x + bw, y]) bw++;
                    while (y + bh < h && Enumerable.Range(x, bw).All(xx => obj[xx, y + bh] == o)) bh++;
                    DrawBuilding(buildMap, o, x, y, bw, bh, rnd);
                    for (int yy = y; yy < y + bh; yy++)
                        for (int xx = x; xx < x + bw; xx++)
                        {
                            done[xx, yy] = true;
                            def.flags[yy * w + xx] |= DistrictDef.FlagSolid;
                        }
                    continue;
                }
                switch (o)
                {
                    case "tree": case "bush": case "fence": case "crate": case "rack": case "barrier":
                        propMap.SetTile(cell, GetTile("Objects", o, PropSprite(o), UnityEngine.Tilemaps.Tile.ColliderType.Grid));
                        if (o == "tree" && y + 1 < h) canopyMap.SetTile(cell + Vector3Int.up, TreeTop());
                        def.flags[i] |= DistrictDef.FlagSolid;
                        break;
                    case "lamp":
                        propMap.SetTile(cell, GetTile("Objects", "lamp_pole", string.Format(City, 98), UnityEngine.Tilemaps.Tile.ColliderType.Grid));
                        if (y + 1 < h) canopyMap.SetTile(cell + Vector3Int.up, LampHead());
                        def.flags[i] |= DistrictDef.FlagSolid;
                        break;
                    case "car":
                        propMap.SetTile(cell, GetTile("Objects", "car_bl", string.Format(City, 122), UnityEngine.Tilemaps.Tile.ColliderType.Grid));
                        if (x + 1 < w)
                        {
                            propMap.SetTile(cell + Vector3Int.right, GetTile("Objects", "car_br", string.Format(City, 123), UnityEngine.Tilemaps.Tile.ColliderType.Grid));
                            def.flags[i + 1] |= DistrictDef.FlagSolid;
                        }
                        if (y + 1 < h)
                        {
                            propMap.SetTile(cell + Vector3Int.up, GetTile("Objects", "car_tl", string.Format(City, 110), UnityEngine.Tilemaps.Tile.ColliderType.None));
                            if (x + 1 < w) propMap.SetTile(cell + new Vector3Int(1, 1, 0), GetTile("Objects", "car_tr", string.Format(City, 111), UnityEngine.Tilemaps.Tile.ColliderType.None));
                        }
                        def.flags[i] |= DistrictDef.FlagSolid;
                        break;
                    case "ice_block": def.flags[i] |= DistrictDef.FlagIceBlock; break;
                    case "device": spawns.Add(new Vector2Int(x, y)); break;
                    case "key": keys.Add(new Vector2Int(x, y)); break;
                    case "van": van = new Vector2Int(x, y); break;
                    case "gate":
                        var gate = Place("Assets/Prefabs/World/Gate.prefab", root.transform, new Vector3(x + 1f, y + 0.15f, 0));
                        ds.gate = gate.GetComponent<GateView>();
                        def.gate = new Vector2(x + 1f, y + 0.5f);
                        break;
                    case "sprinkler":
                        sprinklers.Add(Place("Assets/Prefabs/World/Sprinkler.prefab", root.transform, new Vector3(x + 0.5f, y + 0.1f, 0)).transform);
                        def.sprinklers.Add(new Vector2Int(x, y));
                        break;
                    case "weather":
                        ds.machine = Place("Assets/Prefabs/World/WeatherMachine.prefab", root.transform, new Vector3(x + 1.5f, y + 0.3f, 0)).transform;
                        def.machine = new Vector2(x + 1.5f, y + 0.5f);
                        for (int xx = x; xx < x + 3 && xx < w; xx++) def.flags[y * w + xx] |= DistrictDef.FlagSolid;
                        break;
                }
            }

        // Van: 3 x 2 tiles from its marker; the area round it is protected (never snowed on).
        ds.van = Place("Assets/Prefabs/World/Van.prefab", root.transform, new Vector3(van.x + 1.5f, van.y + 0.15f, 0)).transform;
        def.van = new Vector2(van.x + 1.5f, van.y + 1f);
        for (int yy = van.y - 1; yy <= van.y + 2; yy++)
            for (int xx = van.x - 1; xx <= van.x + 3; xx++)
                if (xx >= 0 && yy >= 0 && xx < w && yy < h) def.flags[yy * w + xx] |= DistrictDef.FlagProtected;
        ds.sprinklers = sprinklers.ToArray();

        for (int i = 0; i < def.startDepth.Length; i++)
            if ((def.flags[i] & (DistrictDef.FlagSolid | DistrictDef.FlagProtected)) != 0) def.startDepth[i] = 0;

        // Devices: key spawns take the key files (first in the district's file folder), then the rest.
        var files = AssetDatabase.FindAssets("t:FileDef", new[] { $"Assets/Data/Files/{e.name}" })
            .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p).Select(AssetDatabase.LoadAssetAtPath<FileDef>).ToList();
        var all = keys.Select(k => (k, true)).Concat(spawns.Select(s => (s, false))).ToList();
        for (int n = 0; n < all.Count; n++)
        {
            string deviceName = e.devices[n % e.devices.Length];
            def.devices.Add(new DistrictDef.Spawn
            {
                device = library.devices.FirstOrDefault(d => d.name == deviceName),
                tile = all[n].Item1,
                isKey = all[n].Item2,
                file = n < files.Count ? files[n] : null,
            });
        }

        Directory.CreateDirectory(DefFolder);
        AssetDatabase.CreateAsset(def, defPath);
        Directory.CreateDirectory(SceneFolder);
        // The composite colliders were made before the tiles were placed; build their shapes now so they save filled.
        foreach (var sceneRoot in scene.GetRootGameObjects())
            foreach (var composite in sceneRoot.GetComponentsInChildren<CompositeCollider2D>(true)) composite.GenerateGeometry();
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorSceneManager.CloseScene(scene, true);
        if (!library.districts.Contains(def)) library.districts.Add(def);
        EditorUtility.SetDirty(library);
        return $"{e.name}: {w}x{h}, {keys.Count} keys, {spawns.Count} devices, {sprinklers.Count} sprinklers";
    }

    static Texture2D Load(string path)
    {
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        t.LoadImage(File.ReadAllBytes(path));
        return t;
    }

    static Tilemap MakeTilemap(Transform grid, string name, int order, bool individual, bool collide)
    {
        var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        go.transform.SetParent(grid, false);
        var r = go.GetComponent<TilemapRenderer>();
        r.sortingOrder = order;
        r.mode = individual ? TilemapRenderer.Mode.Individual : TilemapRenderer.Mode.Chunk;
        if (collide)
        {
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            var tc = go.AddComponent<TilemapCollider2D>();
            tc.compositeOperation = Collider2D.CompositeOperation.Merge;
            go.AddComponent<CompositeCollider2D>();
        }
        return go.GetComponent<Tilemap>();
    }

    static GameObject Place(string prefabPath, Transform parent, Vector3 at)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.transform.position = at;
        return go;
    }

    static TileBase GroundTile(string kind, System.Random rnd)
    {
        switch (kind)
        {
            case "grass": return rnd.NextDouble() < 0.2 ? GetTile("Ground", "grass_tufts", string.Format(Town, 1)) : GetTile("Ground", "grass", string.Format(Town, 0));
            case "road": return GetTile("Ground", "road", string.Format(City, 75));
            case "sidewalk": return GetTile("Ground", "sidewalk", string.Format(City, 88));
            case "path": return GetTile("Ground", "stone_path", string.Format(Town, 43));
            case "dirt": return GetTile("Ground", "dirt", string.Format(Town, 25));
            case "plaza": return GetTile("Ground", "plaza", string.Format(Town, 109));
            case "factory": return GetTile("Ground", "factory_floor", string.Format(Factory, 3));
            default: return GetTile("Ground", "parking", string.Format(City, 100));
        }
    }

    /// <summary>
    /// Districts imported before the money loop: puts a Bank and a Shop building on the row above the van's clear pad
    /// (facing it), and scatters valuables over the district with a few on and next to the pad, so the first find is
    /// within a step or two of the start. Rerunning replaces what it placed before.
    /// </summary>
    [MenuItem("Snow-Den/Add Bank, Shop And Valuables (temporary)")]
    public static void AddBankShopLoot()
    {
        var list = JsonUtility.FromJson<DistrictList>(File.ReadAllText(Path.Combine(MapsFolder, "districts.json")));
        var library = AssetDatabase.LoadAssetAtPath<ContentLibrary>("Assets/Data/Config/ContentLibrary.asset");
        var report = new List<string>();
        for (int n = 0; n < list.districts.Length; n++)
        {
            var e = list.districts[n];
            var def = AssetDatabase.LoadAssetAtPath<DistrictDef>($"{DefFolder}/{n + 1:00}_{e.name}.asset");
            string scenePath = $"{SceneFolder}/{e.name}.unity";
            if (def == null || !File.Exists(scenePath)) { report.Add($"{e.name}: missing, skipped"); continue; }
            int w = def.size.x, h = def.size.y;
            int vx = Mathf.FloorToInt(def.van.x), vy = Mathf.FloorToInt(def.van.y);

            // The clear pad around the van.
            int minX = vx, maxX = vx, minY = vy, maxY = vy;
            for (int y = vy - 4; y <= vy + 4; y++)
                for (int x = vx - 4; x <= vx + 4; x++)
                {
                    if (x < 0 || y < 0 || x >= w || y >= h) continue;
                    if ((def.flags[y * w + x] & DistrictDef.FlagProtected) == 0) continue;
                    minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x);
                    minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                }
            int top = maxY + 1;
            var bankTile = new Vector2Int(minX, top);
            var shopTile = new Vector2Int(maxX - 1, top);

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            DistrictScene ds = null;
            Tilemap props = null, canopy = null;
            foreach (var sceneRoot in scene.GetRootGameObjects())
            {
                if (sceneRoot.TryGetComponent(out DistrictScene found)) ds = found;
                foreach (var tm in sceneRoot.GetComponentsInChildren<Tilemap>(true))
                {
                    if (tm.name == "Props") props = tm;
                    if (tm.name == CanopyName) canopy = tm;
                }
            }
            if (ds == null) { report.Add($"{e.name}: no DistrictScene"); EditorSceneManager.CloseScene(scene, true); continue; }

            foreach (var b in new[] { bankTile, shopTile })
            {
                for (int y = b.y; y < b.y + 2; y++)
                    for (int x = b.x; x < b.x + 2; x++)
                    {
                        if (x < 0 || y < 0 || x >= w || y >= h) continue;
                        int i = y * w + x;
                        def.flags[i] = DistrictDef.FlagSolid;
                        def.startDepth[i] = 0;
                    }
                // Props and tree tops under or just above the building go.
                for (int y = b.y; y < b.y + 3; y++)
                    for (int x = b.x; x < b.x + 2; x++)
                    {
                        props?.SetTile(new Vector3Int(x, y, 0), null);
                        canopy?.SetTile(new Vector3Int(x, y, 0), null);
                    }
            }

            if (ds.bank != null) UnityEngine.Object.DestroyImmediate(ds.bank.gameObject);
            if (ds.shop != null) UnityEngine.Object.DestroyImmediate(ds.shop.gameObject);
            ds.bank = Place("Assets/Prefabs/World/Bank.prefab", ds.transform, new Vector3(bankTile.x + 1f, bankTile.y, 0)).transform;
            ds.shop = Place("Assets/Prefabs/World/Shop.prefab", ds.transform, new Vector3(shopTile.x + 1f, shopTile.y, 0)).transform;
            def.hasBank = true;
            def.bank = new Vector2(bankTile.x + 1f, top - 0.6f);
            def.hasShop = true;
            def.shop = new Vector2(shopTile.x + 1f, top - 0.6f);

            int placed = PlaceLoot(def, library, n, minX, maxX, minY, maxY, vx, vy);
            EditorUtility.SetDirty(def);
            EditorUtility.SetDirty(ds);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            EditorSceneManager.CloseScene(scene, true);
            report.Add($"{e.name}: bank {bankTile}, shop {shopTile}, {placed} valuables");
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Bank, shop and valuables: " + string.Join(", ", report));
    }

    static int PlaceLoot(DistrictDef def, ContentLibrary library, int index, int minX, int maxX, int minY, int maxY, int vx, int vy)
    {
        def.loot.Clear();
        if (library.loot.Count == 0) return 0;
        int w = def.size.x, h = def.size.y;
        var rnd = new System.Random(1000 + index * 17);
        var taken = new HashSet<Vector2Int>();
        // Valuables always lie under snow: only snowy tiles that are not solid, protected or ice.
        bool Free(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && def.startDepth[y * w + x] > 0 &&
                                   (def.flags[y * w + x] & (DistrictDef.FlagSolid | DistrictDef.FlagProtected | DistrictDef.FlagIceBlock)) == 0 &&
                                   !taken.Contains(new Vector2Int(x, y));
        void Add(LootDef kind, int x, int y)
        {
            def.loot.Add(new DistrictDef.LootSpot { kind = kind, tile = new Vector2Int(x, y) });
            taken.Add(new Vector2Int(x, y));
        }
        var coin = library.loot[0];
        var note = library.loot.Count > 1 ? library.loot[1] : coin;

        // The first finds: in the snow right at the edge of the start pad (one dig from it), shallowest first.
        var edge = new List<Vector2Int>();
        for (int y = minY - 1; y <= maxY + 1; y++)
            for (int x = minX - 1; x <= maxX + 1; x++)
                if ((x == minX - 1 || x == maxX + 1 || y == minY - 1 || y == maxY + 1) && Free(x, y)) edge.Add(new Vector2Int(x, y));
        int Depth(Vector2Int t) => def.startDepth[t.y * w + t.x];
        int Dist(Vector2Int t) => (t.x - vx) * (t.x - vx) + (t.y - vy) * (t.y - vy);
        edge.Sort((a, b) => Depth(a) != Depth(b) ? Depth(a).CompareTo(Depth(b)) : Dist(a).CompareTo(Dist(b)));
        var firstKinds = new[] { coin, coin, note, coin };
        int first = 0;
        foreach (var p in edge)
        {
            if (first >= firstKinds.Length) break;
            bool near = false;
            foreach (var t in taken) if (Mathf.Abs(t.x - p.x) <= 1 && Mathf.Abs(t.y - p.y) <= 1) { near = true; break; }
            if (near) continue;
            Add(firstKinds[first++], p.x, p.y);
        }

        // The rest spread over the district by weight, at least two tiles apart.
        float total = 0;
        foreach (var l in library.loot) total += l.weight;
        int want = 70 + index * 12; // TUNE: valuables per district (Suburb 70, Data Center 130)
        for (int tries = 0; def.loot.Count < want && tries < want * 60; tries++)
        {
            int x = rnd.Next(1, w - 1), y = rnd.Next(1, h - 1);
            if (!Free(x, y)) continue;
            bool crowded = false;
            foreach (var t in taken) if (Mathf.Abs(t.x - x) <= 1 && Mathf.Abs(t.y - y) <= 1) { crowded = true; break; }
            if (crowded) continue;
            float pick = (float)rnd.NextDouble() * total;
            LootDef kind = library.loot[library.loot.Count - 1];
            foreach (var l in library.loot) { if (pick < l.weight) { kind = l; break; } pick -= l.weight; }
            Add(kind, x, y);
        }
        return def.loot.Count;
    }

    const string CanopyName = "Canopy";
    const int CanopyOrder = 100; // above players, snow and props; below the HUD

    static TileBase TreeTop() => GetTile("Objects", "tree_top", string.Format(Town, 4), UnityEngine.Tilemaps.Tile.ColliderType.None);
    static TileBase LampHead() => GetTile("Objects", "lamp_head", string.Format(City, 86), UnityEngine.Tilemaps.Tile.ColliderType.None);

    /// <summary>
    /// Districts imported before the canopy layer: adds a Canopy tilemap drawn above the players, puts the top half
    /// of every tree on it and moves the lamp heads onto it. Touches nothing else in the scenes.
    /// </summary>
    [MenuItem("Snow-Den/Add Tree Tops To Districts (temporary)")]
    public static void AddCanopies()
    {
        var list = JsonUtility.FromJson<DistrictList>(File.ReadAllText(Path.Combine(MapsFolder, "districts.json")));
        var report = new List<string>();
        foreach (var e in list.districts)
        {
            string scenePath = $"{SceneFolder}/{e.name}.unity";
            if (!File.Exists(scenePath)) { report.Add($"{e.name}: no scene"); continue; }
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            Tilemap props = null, canopy = null;
            foreach (var sceneRoot in scene.GetRootGameObjects())
                foreach (var tm in sceneRoot.GetComponentsInChildren<Tilemap>(true))
                {
                    if (tm.name == "Props") props = tm;
                    if (tm.name == CanopyName) canopy = tm;
                }
            if (props == null) { report.Add($"{e.name}: no Props tilemap"); EditorSceneManager.CloseScene(scene, true); continue; }
            if (canopy == null) canopy = MakeTilemap(props.transform.parent, CanopyName, CanopyOrder, false, false);
            var tree = TreeTop();
            var lamp = LampHead();
            int trees = 0, lamps = 0;
            var bounds = props.cellBounds;
            foreach (var cell in bounds.allPositionsWithin)
            {
                var t = props.GetTile(cell);
                if (t == null) continue;
                if (t.name == "tree") { canopy.SetTile(cell + Vector3Int.up, tree); trees++; }
                if (t.name == "lamp_head") { props.SetTile(cell, null); canopy.SetTile(cell, lamp); lamps++; }
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            EditorSceneManager.CloseScene(scene, true);
            report.Add($"{e.name}: {trees} tree tops, {lamps} lamp heads");
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Canopy: " + string.Join(", ", report));
    }

    static string PropSprite(string o)
    {
        switch (o)
        {
            case "tree": return string.Format(Town, 16);
            case "bush": return string.Format(Town, 5);
            case "fence": return string.Format(Town, 81);
            case "crate": return string.Format(Factory, 73);
            case "rack": return string.Format(Factory, 84);
            default: return string.Format(Factory, 118);
        }
    }

    static void DrawBuilding(Tilemap map, string kind, int x, int y, int w, int h, System.Random rnd)
    {
        // Bottom row: wall with a door in the middle and windows; rows above: roof.
        int[] wall; int door, window; string fmt = City;
        int[,] roof; string roofFmt = City;
        switch (kind)
        {
            case "house_red": wall = new[] { 73, 73, 73 }; door = 85; window = 84; fmt = Town; roof = new[,] { { 52, 53, 54 }, { 64, 65, 66 }, { 64, 65, 66 } }; roofFmt = Town; break;
            case "house_grey": wall = new[] { 77, 77, 77 }; door = 89; window = 88; fmt = Town; roof = new[,] { { 48, 49, 50 }, { 60, 61, 62 }, { 60, 61, 62 } }; roofFmt = Town; break;
            case "shop_brick": wall = new[] { 48, 49, 53 }; door = 52; window = 50; roof = new[,] { { 0, 1, 2 }, { 12, 13, 14 }, { 24, 25, 26 } }; break;
            case "shop_brown": wall = new[] { 54, 55, 59 }; door = 58; window = 56; roof = new[,] { { 6, 7, 8 }, { 18, 19, 20 }, { 30, 31, 32 } }; break;
            default: wall = null; door = 0; window = 0; roof = new[,] { { 6, 7, 8 }, { 18, 19, 20 }, { 30, 31, 32 } }; break;
        }
        int[] machines = { 75, 87, 99, 111 };
        for (int i = 0; i < w; i++)
        {
            string path;
            if (wall == null) path = string.Format(Factory, machines[(x + i) % machines.Length]);
            else
            {
                int id = i == w / 2 ? door : (i % 2 == 1 && rnd.NextDouble() < 0.6 ? window : wall[i == 0 ? 0 : i == w - 1 ? 2 : 1]);
                path = string.Format(fmt, id);
            }
            map.SetTile(new Vector3Int(x + i, y, 0), GetTile("Objects", Path.GetFileNameWithoutExtension(path) + "_" + kind, path, UnityEngine.Tilemaps.Tile.ColliderType.Grid));
        }
        for (int j = 1; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                int row = j == h - 1 ? 0 : j == 1 ? 2 : 1;
                int col = i == 0 ? 0 : i == w - 1 ? 2 : 1;
                string path = string.Format(roofFmt, roof[row, col]);
                map.SetTile(new Vector3Int(x + i, y + j, 0), GetTile("Objects", Path.GetFileNameWithoutExtension(path) + "_" + kind, path, UnityEngine.Tilemaps.Tile.ColliderType.Grid));
            }
    }

    static readonly Dictionary<string, Tile> cache = new Dictionary<string, Tile>();

    static Tile GetTile(string folder, string name, string spritePath, UnityEngine.Tilemaps.Tile.ColliderType collider = UnityEngine.Tilemaps.Tile.ColliderType.None)
    {
        string path = $"{TileFolder}/{folder}/{name}.asset";
        if (cache.TryGetValue(path, out var t) && t != null) return t;
        t = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (t == null)
        {
            t = ScriptableObject.CreateInstance<Tile>();
            t.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            t.colliderType = collider;
            Directory.CreateDirectory($"{TileFolder}/{folder}");
            AssetDatabase.CreateAsset(t, path);
        }
        cache[path] = t;
        return t;
    }
}
