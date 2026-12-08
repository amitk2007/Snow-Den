using System.Collections.Generic;
using UnityEngine;

/// <summary>A short sprite animation that plays once and returns to its pool (snow puff, sparkle, steam).</summary>
public class FxAnim : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float frameSeconds = 0.06f;
    [SerializeField] private Vector2 drift = new Vector2(0, 0.4f);

    static readonly Dictionary<FxAnim, Stack<FxAnim>> pools = new Dictionary<FxAnim, Stack<FxAnim>>();
    FxAnim source;
    float time;
    Vector3 from;
    Vector3 to;
    bool arc;
    float arcSeconds;
    float arcHeight;
    bool landed;

    public static FxAnim Spawn(FxAnim prefab, Vector2 at)
    {
        if (prefab == null) return null;
        if (!pools.TryGetValue(prefab, out var pool)) pools[prefab] = pool = new Stack<FxAnim>();
        FxAnim fx = null;
        while (pool.Count > 0 && fx == null) fx = pool.Pop();
        if (fx == null)
        {
            fx = Instantiate(prefab);
            fx.source = prefab;
        }
        fx.transform.position = at;
        fx.time = 0;
        fx.arc = false;
        fx.landed = false;
        fx.gameObject.SetActive(true);
        return fx;
    }

    /// <summary>Flies from one point to another in an arc showing its first frame, then plays the rest of its frames
    /// where it lands (a thrown snowball or snow chunk splatting).</summary>
    public static void Throw(FxAnim prefab, Vector2 from, Vector2 to, float seconds, float height = 0.8f)
    {
        var fx = Spawn(prefab, from);
        if (fx == null) return;
        fx.arc = true;
        fx.from = from;
        fx.to = to;
        fx.arcSeconds = Mathf.Max(0.05f, seconds);
        fx.arcHeight = height;
    }

    void Update()
    {
        time += Time.deltaTime;
        if (arc)
        {
            float t = Mathf.Clamp01(time / arcSeconds);
            var p = Vector3.Lerp(from, to, t);
            p.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            transform.position = p;
            sprite.sprite = frames.Length > 0 ? frames[0] : null;
            if (t < 1f) return;
            if (frames.Length <= 1) { Release(); return; }
            // Landed: play the remaining frames on the spot.
            arc = false;
            landed = true;
            time = frameSeconds;
        }
        int f = (int)(time / frameSeconds);
        if (f >= frames.Length)
        {
            Release();
            return;
        }
        sprite.sprite = frames[f];
        if (!landed) transform.position += (Vector3)(drift * Time.deltaTime);
    }

    void Release()
    {
        gameObject.SetActive(false);
        if (source != null && pools.TryGetValue(source, out var pool)) pool.Push(this);
        else Destroy(gameObject);
    }
}
