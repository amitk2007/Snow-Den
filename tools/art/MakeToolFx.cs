// One-off editor step (run with the MCP's script_run, entry MakeToolFx.Run): imports the tool effect strips drawn by
// tools/art/draw_tool_fx.py as sliced pixel sprites and makes an FxAnim prefab for each, copied from Steam.prefab.
// After this the prefabs are hand-owned like any other.
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class MakeToolFx
{
    struct Fx
    {
        public string Name; public int Frame; public float Seconds; public Vector2 Drift; public float Scale;
        public Fx(string n, int f, float s, Vector2 d, float sc = 1f) { Name = n; Frame = f; Seconds = s; Drift = d; Scale = sc; }
    }

    static readonly Fx[] All =
    {
        new Fx("Fire", 16, 0.06f, new Vector2(0, 0.5f)),
        new Fx("Smoke", 16, 0.1f, new Vector2(0, 0.6f)),
        new Fx("SnowChunk", 16, 0.07f, Vector2.zero),
        new Fx("Salt", 16, 0.07f, Vector2.zero),
        new Fx("Radar", 32, 0.12f, Vector2.zero, 5f),
        new Fx("Signal", 16, 0.1f, new Vector2(0, 0.3f), 1.5f),
        new Fx("Water", 16, 0.08f, Vector2.zero),
        new Fx("HeatShimmer", 16, 0.12f, new Vector2(0, 0.3f)),
        new Fx("IceShards", 16, 0.06f, Vector2.zero),
    };

    public static string Run()
    {
        var log = new System.Text.StringBuilder();
        foreach (var fx in All)
        {
            string png = $"Assets/Art/Made/FX/{fx.Name}.png";
            AssetDatabase.ImportAsset(png, ImportAssetOptions.ForceSynchronousImport);
            var imp = (TextureImporter)AssetImporter.GetAtPath(png);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Multiple;
            imp.spritePixelsPerUnit = 16;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(png);
            int n = tex.width / fx.Frame;
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(imp);
            provider.InitSpriteEditorDataProvider();
            var rects = new SpriteRect[n];
            for (int i = 0; i < n; i++)
                rects[i] = new SpriteRect
                {
                    name = $"{fx.Name}_{i}",
                    rect = new Rect(i * fx.Frame, 0, fx.Frame, fx.Frame),
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    spriteID = GUID.Generate(),
                };
            provider.SetSpriteRects(rects);
            provider.Apply();
            imp.SaveAndReimport();

            var sprites = AssetDatabase.LoadAllAssetsAtPath(png).OfType<Sprite>()
                .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();

            string prefabPath = $"Assets/Prefabs/FX/{fx.Name}.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
                AssetDatabase.CopyAsset("Assets/Prefabs/FX/Steam.prefab", prefabPath);
            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            root.name = fx.Name;
            root.transform.localScale = Vector3.one * fx.Scale;
            var anim = root.GetComponent<FxAnim>();
            var so = new SerializedObject(anim);
            var frames = so.FindProperty("frames");
            frames.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) frames.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
            so.FindProperty("frameSeconds").floatValue = fx.Seconds;
            so.FindProperty("drift").vector2Value = fx.Drift;
            so.ApplyModifiedPropertiesWithoutUndo();
            var sr = root.GetComponent<SpriteRenderer>();
            sr.sprite = sprites[0];
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            log.AppendLine($"{fx.Name}: {sprites.Length} frames");
        }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
