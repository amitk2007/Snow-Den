using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows the current district's valuables: the item itself when the snow on it is shallow enough to walk in and
/// pick it up, a sparkle when it is still buried deeper. One prefab instance per valuable, hidden once taken.
/// </summary>
public class LootView : MonoBehaviour
{
    [SerializeField] private LootItem prefab;
    [Tooltip("Height of the idle bob, in tiles.")]
    [SerializeField] private float bobHeight = 0.06f;
    [Tooltip("Bob cycles per second.")]
    [SerializeField] private float bobSpeed = 1.5f;

    readonly List<LootItem> items = new List<LootItem>();
    Core.SnowGrid shownGrid;

    void LateUpdate()
    {
        var session = Session.Current;
        var s = session?.State;
        if (s?.Grid == null) return;
        if (s.Grid != shownGrid) Rebuild(session);

        int wade = s.WadeDepth;
        float t = Time.time;
        for (int i = 0; i < items.Count && i < s.Loot.Count; i++)
        {
            var l = s.Loot[i];
            var item = items[i];
            if (l.Taken)
            {
                if (item.gameObject.activeSelf) item.gameObject.SetActive(false);
                continue;
            }
            if (!item.gameObject.activeSelf) item.gameObject.SetActive(true);
            bool reachable = s.Grid.Get(Mathf.FloorToInt(l.X), Mathf.FloorToInt(l.Y)) <= wade;
            item.item.enabled = reachable;
            item.sparkle.enabled = !reachable || Mathf.Repeat(t * 0.7f + i * 0.37f, 1f) < 0.25f;
            float bob = reachable ? Mathf.Sin((t + i * 0.3f) * bobSpeed * Mathf.PI * 2f) * bobHeight : 0f;
            item.item.transform.localPosition = new Vector3(0, bob, 0);
        }
    }

    void Rebuild(Session session)
    {
        var s = session.State;
        shownGrid = s.Grid;
        while (items.Count < s.Loot.Count) items.Add(Instantiate(prefab, transform));
        for (int i = 0; i < items.Count; i++)
        {
            bool used = i < s.Loot.Count;
            items[i].gameObject.SetActive(used);
            if (!used) continue;
            var l = s.Loot[i];
            items[i].transform.position = new Vector3(l.X, l.Y - 0.25f, 0);
            var def = l.Kind >= 0 && l.Kind < session.Library.loot.Count ? session.Library.loot[l.Kind] : null;
            items[i].item.sprite = def != null ? def.sprite : null;
        }
    }
}
