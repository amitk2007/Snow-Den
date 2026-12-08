using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Footprints in the snow (look only, every machine draws its own): each player leaves a print every few steps on
/// snowy tiles. Prints live in one small mask texture (16 px per tile, one byte per pixel) that the Snow Layer shader
/// draws on the snow tops, so they cost one texture upload per frame at most and stay until that tile's snow changes
/// or the crew leaves the district.
/// </summary>
public class SnowPrints : MonoBehaviour
{
    static readonly int PrintsId = Shader.PropertyToID("_Prints");
    const int Ppu = 16;

    [SerializeField] private SpriteRenderer quad;
    [Tooltip("Distance walked between two prints, in tiles.")]
    [SerializeField] private float stepLength = 0.32f;
    [Tooltip("How far left and right of the walking line the two feet land, in tiles.")]
    [SerializeField] private float footSpread = 0.1f;
    [Tooltip("The shape of one print, bottom row first; '#' = pressed pixel. Turned to face the walking direction.")]
    [SerializeField] private string[] printShape = { "##", "##", ".#" };

    Texture2D mask;
    Core.SnowGrid shownGrid;
    byte[] pixels;
    int width, height;
    bool dirty;
    MaterialPropertyBlock block;
    readonly Vector2[] lastStep = new Vector2[Core.GameState.MaxPlayers];
    readonly bool[] hasLast = new bool[Core.GameState.MaxPlayers];
    readonly bool[] leftFoot = new bool[Core.GameState.MaxPlayers];

    void OnEnable()
    {
        if (Session.Current == null) return;
        Session.Current.GridChanged += OnChanged;
        Session.Current.GridReset += Rebuild;
        Rebuild();
    }

    void OnDisable()
    {
        if (Session.Current == null) return;
        Session.Current.GridChanged -= OnChanged;
        Session.Current.GridReset -= Rebuild;
    }

    void OnDestroy()
    {
        if (mask != null) Destroy(mask);
    }

    /// <summary>A new district (or a full resync): start with clean snow.</summary>
    public void Rebuild()
    {
        var g = Session.Current?.State?.Grid;
        if (g == null) return;
        shownGrid = g;
        if (mask == null || width != g.Width * Ppu || height != g.Height * Ppu)
        {
            if (mask != null) Destroy(mask);
            width = g.Width * Ppu;
            height = g.Height * Ppu;
            mask = new Texture2D(width, height, TextureFormat.R8, false, true)
            {
                filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "SnowPrints",
            };
            pixels = new byte[width * height];
        }
        else System.Array.Clear(pixels, 0, pixels.Length);
        for (int i = 0; i < hasLast.Length; i++) hasLast[i] = false;
        dirty = true;
        Upload();

        block ??= new MaterialPropertyBlock();
        quad.GetPropertyBlock(block);
        block.SetTexture(PrintsId, mask);
        quad.SetPropertyBlock(block);
    }

    // Snow on a tile changed (dug, thrown, melted): its prints go with it.
    void OnChanged(List<int> indices)
    {
        var g = Session.Current.State.Grid;
        if (pixels == null || g.Width * Ppu != width) return;
        foreach (int i in indices)
        {
            int tx = i % g.Width, ty = i / g.Width;
            for (int y = 0; y < Ppu; y++)
                System.Array.Clear(pixels, (ty * Ppu + y) * width + tx * Ppu, Ppu);
        }
        dirty = true;
    }

    void LateUpdate()
    {
        var s = Session.Current?.State;
        if (s?.Grid == null) return;
        if (s.Grid != shownGrid) Rebuild(); // a new district
        var g = s.Grid;
        for (int id = 0; id < s.Players.Length; id++)
        {
            var p = s.Players[id];
            if (!p.Active || p.Driving || p.RidingWith >= 0) { hasLast[id] = false; continue; }
            var at = new Vector2(p.X, p.Y);
            if (!hasLast[id]) { lastStep[id] = at; hasLast[id] = true; continue; }
            var walked = at - lastStep[id];
            if (walked.sqrMagnitude < stepLength * stepLength) continue;
            if (walked.sqrMagnitude > 4f) { lastStep[id] = at; continue; } // teleported (district change, respawn)
            lastStep[id] = at;
            int tx = Mathf.FloorToInt(at.x), ty = Mathf.FloorToInt(at.y);
            if (g.Get(tx, ty) == 0 || g.IsIce(tx, ty)) continue;
            var dir = walked.normalized;
            var side = new Vector2(-dir.y, dir.x) * (leftFoot[id] ? footSpread : -footSpread);
            leftFoot[id] = !leftFoot[id];
            Stamp(at + side, dir);
        }
        Upload();
    }

    void Stamp(Vector2 world, Vector2 dir)
    {
        int cx = Mathf.FloorToInt(world.x * Ppu), cy = Mathf.FloorToInt(world.y * Ppu);
        bool sideways = Mathf.Abs(dir.x) > Mathf.Abs(dir.y);
        for (int row = 0; row < printShape.Length; row++)
        {
            string line = printShape[row];
            for (int col = 0; col < line.Length; col++)
            {
                if (line[col] != '#') continue;
                int lx = col, ly = row;
                if (sideways) { lx = dir.x > 0 ? row : -row; ly = col; }
                else if (dir.y < 0) ly = -row;
                int x = cx + lx, y = cy + ly;
                if (x < 0 || y < 0 || x >= width || y >= height) continue;
                pixels[y * width + x] = 255;
            }
        }
        dirty = true;
    }

    void Upload()
    {
        if (!dirty || mask == null) return;
        dirty = false;
        mask.SetPixelData(pixels, 0);
        mask.Apply(false);
    }
}
