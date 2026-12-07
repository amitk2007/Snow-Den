using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows the snow grid with the Snow Layer shader: writes each tile's depth, ice, salt and ice block hit points into a
/// small texture (one pixel per tile) that the material reads. The quad covers the district, with one extra row on top for raised snow.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SnowView : MonoBehaviour
{
    static readonly int SnowMapId = Shader.PropertyToID("_SnowMap");
    static readonly int RectId = Shader.PropertyToID("_SnowMapRect");
    static readonly int BlockMaxId = Shader.PropertyToID("_BlockMax");

    [SerializeField] private SpriteRenderer quad;

    Texture2D map;
    Color32[] pixels;
    MaterialPropertyBlock block;
    float meltLeft = -1f;

    public Texture2D Map => map;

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

    public void Rebuild()
    {
        var s = Session.Current?.State;
        if (s?.Grid == null) return;
        var g = s.Grid;
        if (map == null || map.width != g.Width || map.height != g.Height)
        {
            if (map != null) Destroy(map);
            map = new Texture2D(g.Width, g.Height, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "SnowMap",
            };
            pixels = new Color32[g.Width * g.Height];
        }
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Encode(g, i);
        map.SetPixels32(pixels);
        map.Apply(false);

        transform.position = Vector3.zero;
        transform.localScale = new Vector3(g.Width, g.Height + 1, 1);
        block ??= new MaterialPropertyBlock();
        quad.GetPropertyBlock(block);
        block.SetTexture(SnowMapId, map);
        block.SetVector(RectId, new Vector4(0, 0, g.Width, g.Height));
        block.SetFloat(BlockMaxId, s.Rules.IceBlockHits);
        quad.SetPropertyBlock(block);
    }

    void OnChanged(List<int> indices)
    {
        var g = Session.Current.State.Grid;
        if (map == null || pixels.Length != g.Count) { Rebuild(); return; }
        foreach (int i in indices) pixels[i] = Encode(g, i);
        map.SetPixels32(pixels);
        map.Apply(false);
    }

    static Color32 Encode(Core.SnowGrid g, int i)
    {
        return new Color32((byte)(g.Get(i) * 60), (byte)(g.IsIce(i) ? 255 : 0), (byte)(g.IsSalted(i) ? 255 : 0),
            (byte)(g.BlockAt(i) * 36));
    }

    /// <summary>The "Off" ending: every tile melts away over a few seconds (view only).</summary>
    public void MeltAll(float seconds)
    {
        meltLeft = seconds;
        meltTotal = seconds;
    }

    float meltTotal;

    void Update()
    {
        if (meltLeft < 0 || map == null) return;
        meltLeft -= Time.deltaTime;
        float t = 1f - Mathf.Clamp01(meltLeft / meltTotal);
        int keep = Mathf.RoundToInt(Mathf.Lerp(4, 0, t));
        for (int i = 0; i < pixels.Length; i++)
        {
            int d = pixels[i].r / 60;
            if (d > keep) pixels[i].r = (byte)(keep * 60);
        }
        map.SetPixels32(pixels);
        map.Apply(false);
        if (meltLeft <= 0) meltLeft = -1;
    }
}
