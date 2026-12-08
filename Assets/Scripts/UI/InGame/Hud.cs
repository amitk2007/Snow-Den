using System.Collections.Generic;
using System.Text;
using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The in-game HUD: wallet, district progress, password fragments, minimap, toolbar, cracking slots, the "E" prompt,
/// toasts and the big banner. Built from the UI kit at start; values refresh every frame.
/// </summary>
public class Hud : MonoBehaviour
{
    [SerializeField] private UiKit kit;
    [SerializeField] private RectTransform root;
    [SerializeField] private SnowView snowView;
    [SerializeField] private Sprite cashIcon;
    [SerializeField] private Sprite dataIcon;
    [SerializeField] private Sprite keyIcon;
    [SerializeField] private Sprite white;
    [Tooltip("Colours the snow map for the minimap (Snow-Den/Minimap shader).")]
    [SerializeField] private Material minimapMaterial;

    Text cash, bank, data, district, cleared, keys, prompt, carry, cracking, hint, goal;
    RawImage minimap;
    RectTransform minimapRect, toolbar, toasts, topLeft;
    Vector2Int screenSize;
    readonly List<RectTransform> dots = new List<RectTransform>();
    readonly List<(Text text, float until)> toastList = new List<(Text, float)>();
    RectTransform bannerRect;
    Text bannerTitle, bannerSub;
    float bannerUntil;
    int toolbarVersion = -1;
    int toolbarTool = -1;
    float nextBeep;

    void Start()
    {
        Build();
    }

    void Build()
    {
        // Top left: wallet and district.
        var tl = kit.Column(root, 6, TextAnchor.UpperLeft, 0);
        topLeft = tl;
        Anchor(tl, new Vector2(0, 1), new Vector2(24, -20));
        var tlFit = tl.gameObject.AddComponent<ContentSizeFitter>();
        tlFit.horizontalFit = tlFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var panel = kit.Panel(tl, true);
        var col = kit.Column(panel.transform, 4, TextAnchor.UpperLeft, 14);
        UiKit.Fill((RectTransform)col);
        panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        panel.gameObject.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        var lg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        lg.padding = new RectOffset(16, 16, 12, 12);
        lg.childControlHeight = lg.childControlWidth = true;
        lg.childForceExpandHeight = lg.childForceExpandWidth = false;
        Destroy(col.gameObject);
        var r1 = kit.Row(panel.transform, 8);
        kit.Icon(r1, cashIcon, 30);
        cash = kit.Label(r1, "0", 30, kit.cashColour, TextAnchor.MiddleLeft, 150);
        bank = kit.Label(r1, "", 20, kit.cashColour, TextAnchor.MiddleLeft, 190);
        kit.Icon(r1, dataIcon, 30);
        data = kit.Label(r1, "0", 30, kit.dataColour, TextAnchor.MiddleLeft, 120);
        district = kit.Label(panel.transform, "", 20, kit.mutedColour);
        goal = kit.Label(panel.transform, "", 20, kit.cashColour);
        var r2 = kit.Row(panel.transform, 8);
        cleared = kit.Label(r2, "", 20, kit.textColour, TextAnchor.MiddleLeft, 170);
        kit.Icon(r2, keyIcon, 24);
        keys = kit.Label(r2, "", 20, kit.textColour, TextAnchor.MiddleLeft, 80);
        cracking = kit.Label(panel.transform, "", 20, kit.dataColour);
        carry = kit.Label(panel.transform, "", 20, kit.mutedColour);

        // Top right: minimap.
        var mmPanel = kit.Panel(root, true);
        minimapRect = (RectTransform)mmPanel.transform;
        Anchor(minimapRect, new Vector2(1, 1), new Vector2(-24, -20));
        var mmGo = new GameObject("Minimap", typeof(RectTransform), typeof(RawImage));
        mmGo.transform.SetParent(mmPanel.transform, false);
        minimap = mmGo.GetComponent<RawImage>();
        var mr = (RectTransform)mmGo.transform;
        mr.anchorMin = mr.anchorMax = new Vector2(0.5f, 0.5f);
        minimap.material = minimapMaterial;
        minimap.color = Color.white;

        // Bottom: toolbar and prompt.
        toolbar = kit.Row(root, 6, TextAnchor.MiddleCenter);
        Anchor(toolbar, new Vector2(0.5f, 0), new Vector2(0, 20));
        var fit = toolbar.gameObject.AddComponent<ContentSizeFitter>();
        fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        prompt = kit.Label(root, "", 26, kit.textColour, TextAnchor.MiddleCenter);
        prompt.horizontalOverflow = HorizontalWrapMode.Overflow;
        Anchor((RectTransform)prompt.transform, new Vector2(0.5f, 0), new Vector2(0, 170));
        var promptOutline = prompt.gameObject.AddComponent<Outline>();
        promptOutline.effectColor = new Color(0.15f, 0.1f, 0.15f);
        promptOutline.effectDistance = new Vector2(3, -3);
        var promptShadow = prompt.gameObject.AddComponent<Outline>();
        promptShadow.effectColor = new Color(0.15f, 0.1f, 0.15f);
        promptShadow.effectDistance = new Vector2(-3, 3);
        ((RectTransform)prompt.transform).sizeDelta = new Vector2(1200, 40);
        hint = kit.Label(root, "", 18, kit.mutedColour, TextAnchor.LowerRight);
        Anchor((RectTransform)hint.transform, new Vector2(1, 0), new Vector2(-24, 20));
        ((RectTransform)hint.transform).sizeDelta = new Vector2(760, 200);
        // Readable over white snow: the same dark outline as the prompt.
        foreach (var d in new[] { new Vector2(2, -2), new Vector2(-2, 2) })
        {
            var o = hint.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.15f, 0.1f, 0.15f);
            o.effectDistance = d;
        }

        // Toasts (top centre) and banner (middle).
        toasts = kit.Column(root, 6, TextAnchor.UpperCenter);
        Anchor(toasts, new Vector2(0.5f, 1), new Vector2(0, -24));
        var bannerPanel = kit.Panel(root, true);
        bannerRect = (RectTransform)bannerPanel.transform;
        Anchor(bannerRect, new Vector2(0.5f, 0.68f), Vector2.zero);
        bannerRect.sizeDelta = new Vector2(900, 130);
        var bc = kit.Column(bannerPanel.transform, 4, TextAnchor.MiddleCenter, 12);
        UiKit.Fill(bc);
        bannerTitle = kit.Label(bc, "", 40, kit.textColour, TextAnchor.MiddleCenter);
        bannerSub = kit.Label(bc, "", 22, kit.mutedColour, TextAnchor.MiddleCenter);
        bannerRect.gameObject.SetActive(false);
    }

    static void Anchor(RectTransform rt, Vector2 anchor, Vector2 offset)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = offset;
    }

    public void Toast(string text)
    {
        if (toasts == null) return;
        var t = kit.Label(toasts, text, 24, kit.textColour, TextAnchor.MiddleCenter, 1200);
        var outline = t.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.15f, 0.1f, 0.15f);
        outline.effectDistance = new Vector2(2, -2);
        toastList.Add((t, Time.time + 3.5f));
        if (toastList.Count > 5)
        {
            Destroy(toastList[0].text.gameObject);
            toastList.RemoveAt(0);
        }
    }

    public void ShowBanner(string title, string sub, float seconds = 3.5f)
    {
        if (bannerRect == null) return;
        bannerTitle.text = title;
        bannerSub.text = sub;
        bannerUntil = Time.time + seconds;
        bannerRect.gameObject.SetActive(true);
    }

    void Update()
    {
        var session = Session.Current;
        var s = session?.State;
        if (s?.Grid == null || cash == null) return;

        // Resolution changed (settings, window resize): lay the panels out again so wrapped lines do not overlap.
        var size = new Vector2Int(Screen.width, Screen.height);
        if (size != screenSize)
        {
            screenSize = size;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(topLeft);
        }
        var me = s.Players[session.LocalId];
        var spec = s.DistrictSpec;

        cash.text = UiKit.Money(me.Pocket);
        bank.text = "bank " + UiKit.Money(s.Cash);
        goal.text = GoalText(s, me, spec);
        data.text = UiKit.Money(s.Data);
        district.text = spec != null ? $"{spec.Index + 1}. {spec.Name}" : "";
        cleared.text = $"Cleared {Mathf.FloorToInt(s.Grid.ClearedShare * 100)}%";
        keys.text = spec != null ? (spec.KeysNeeded > 0 ? $"{s.KeysFound}/{spec.KeysNeeded}" : "-") : "";

        var sb = new StringBuilder();
        int queued = 0;
        foreach (var d in s.Devices)
        {
            if (d.Status == DeviceStatus.Cracking && d.CrackedBy >= 0)
                sb.Append(sb.Length > 0 ? " · " : "").Append($"{s.Players[d.CrackedBy].Name} cracking the {s.Content.Devices[d.Spec].Name}");
            if (d.Status == DeviceStatus.Queued) queued++;
        }
        if (queued > 0) sb.Insert(0, $"{queued} waiting in the van" + (sb.Length > 0 ? " · " : ""));
        cracking.text = sb.Length > 0 ? sb.ToString() : $"Van slots: {s.CrackSlots}";
        carry.text = me.Carry.Count > 0 ? $"Carrying {me.Carry.Count}/{s.CarryCapacity}" : "";

        prompt.text = PromptText(s, me, spec);
        hint.text = "WASD move · Mouse aim · LMB use tool\nE interact · Q drop · Wheel/1-9 tools\nRMB snowball · T pranks · Esc menu";

        UpdateToolbar(session, s, me);
        UpdateMinimap(s);
        UpdateDetector(session, s, me);

        for (int i = toastList.Count - 1; i >= 0; i--)
        {
            if (Time.time < toastList[i].until) continue;
            Destroy(toastList[i].text.gameObject);
            toastList.RemoveAt(i);
        }
        if (bannerRect.gameObject.activeSelf && Time.time > bannerUntil) bannerRect.gameObject.SetActive(false);
    }

    static string PromptText(GameState s, PlayerState me, DistrictSpec spec)
    {
        if (spec == null) return "";
        if (me.StuckLeft > 0) return "Buried! Mash SPACE";
        if (me.RidingWith >= 0) return $"Riding with {s.Players[me.RidingWith].Name} · E: get out";
        bool nearVan = Host.NearVan(s, me);
        if (me.Carry.Count > 0 && nearVan) return "E: put devices in the van";
        if (PlayerController.NearestLooseDevice(s, me) != null)
            return me.Carry.Count < s.CarryCapacity ? "E: pick up" : "Hands full: take it to the van";
        switch (Host.NearestStation(s, me))
        {
            case Host.Station.Bank:
                return me.Pocket > 0 ? $"E: bank your pocket (${me.Pocket}) for the whole crew" : "Bank: your pocket is empty";
            case Host.Station.Shop:
                return "E: open the shop";
            case Host.Station.Van:
                int waiting = s.CountWith(DeviceStatus.Queued);
                if (Host.CanStartCrack(s, me.Id)) return $"E: crack the next device ({waiting} waiting)";
                string van = spec.HasShop ? "E: open the van (files, hacks)" : "E: open the van (shop, files, hacks)";
                return waiting > 0 ? van + " · cracking slots busy" : van;
        }
        int truck = Host.TruckInReach(s, me);
        if (truck >= 0) return $"E: ride in {s.Players[truck].Name}'s plow truck";
        if (spec.HasWeatherMachine && Near(me, spec.MachineX, spec.MachineY, 3f))
            return s.GateOpen ? "E: use the weather machine" : "The weather machine needs its admin login";
        if (s.Has(ToolBehaviour.Sprinklers))
            foreach (var sp in spec.Sprinklers)
                if (Near(me, sp.X + 0.5f, sp.Y + 0.5f, 2.5f)) return "E: trigger the sprinkler";
        if (Host.NearGate(s, me)) return s.GateOpen ? "E: go to the next district" : $"Gate locked: {s.KeysFound}/{spec.KeysNeeded} password fragments";
        return "";
    }

    // What to do next, so the money loop is clear from the first second.
    static string GoalText(GameState s, PlayerState me, DistrictSpec spec)
    {
        if (spec == null) return "";
        if (me.Pocket > 0) return "Bank your pocket at the $ so the crew can use it";
        foreach (var l in s.Loot) if (!l.Taken) return spec.HasShop ? "Collect coins and valuables · buy tools at the SHOP" : "Collect coins and valuables";
        return "";
    }

    static bool Near(PlayerState p, float x, float y, float r)
    {
        float dx = p.X - x, dy = p.Y - y;
        return dx * dx + dy * dy <= r * r;
    }

    void UpdateToolbar(Session session, GameState s, PlayerState me)
    {
        if (toolbarVersion == s.Version && toolbarTool == me.Tool) return;
        toolbarVersion = s.Version;
        toolbarTool = me.Tool;
        UiKit.Clear(toolbar);
        int n = 0;
        for (int i = 0; i < session.Library.tools.Count; i++)
        {
            var t = session.Library.tools[i];
            if (!s.Owned[i] || !PlayerController.IsSelectable(t.behaviour)) continue;
            n++;
            var slot = kit.Panel(toolbar, i != me.Tool);
            UiKit.Size(slot.gameObject, 76, 76);
            var ic = kit.Icon(slot.transform, t.icon, 48);
            ((RectTransform)ic.transform).anchoredPosition = new Vector2(0, 4);
            var num = kit.Label(slot.transform, n.ToString(), 16, kit.mutedColour, TextAnchor.LowerRight);
            UiKit.Fill((RectTransform)num.transform).offsetMax = new Vector2(-6, 0);
            if (i == me.Tool)
            {
                var name = kit.Label(slot.transform, t.displayName, 16, kit.textColour, TextAnchor.UpperCenter);
                var rt = (RectTransform)name.transform;
                rt.anchorMin = new Vector2(0.5f, 1);
                rt.anchorMax = new Vector2(0.5f, 1);
                rt.anchoredPosition = new Vector2(0, 22);
                rt.sizeDelta = new Vector2(240, 24);
            }
        }
    }

    void UpdateMinimap(GameState s)
    {
        if (snowView.Map == null) return;
        minimap.texture = snowView.Map;
        var g = s.Grid;
        float scale = 220f / Mathf.Max(g.Width, g.Height);
        var size = new Vector2(g.Width * scale, g.Height * scale);
        ((RectTransform)minimap.transform).sizeDelta = size;
        minimapRect.sizeDelta = size + new Vector2(20, 20);

        int needed = 0;
        void Dot(float x, float y, Color c, float px)
        {
            if (dots.Count <= needed)
            {
                var go = new GameObject("Dot", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(minimap.transform, false);
                go.GetComponent<Image>().sprite = white;
                dots.Add((RectTransform)go.transform);
            }
            var d = dots[needed++];
            d.gameObject.SetActive(true);
            d.GetComponent<Image>().color = c;
            d.sizeDelta = new Vector2(px, px);
            d.anchoredPosition = new Vector2(x * scale - size.x / 2, y * scale - size.y / 2);
        }
        var spec = s.DistrictSpec;
        Dot(spec.VanX, spec.VanY, kit.cashColour, 10);
        Dot(spec.GateX, spec.GateY, s.GateOpen ? Color.green : kit.warnColour, 10);
        foreach (var d in s.Devices)
            if (d.Status == DeviceStatus.Loose) Dot(d.X, d.Y, kit.dataColour, 6);
        for (int i = 0; i < GameState.MaxPlayers; i++)
        {
            var p = s.Players[i];
            if (p.Active) Dot(p.X, p.Y, i == Session.Current.LocalId ? Color.white : new Color(1f, 0.6f, 0.9f), 8);
        }
        for (int i = needed; i < dots.Count; i++) dots[i].gameObject.SetActive(false);
    }

    void UpdateDetector(Session session, GameState s, PlayerState me)
    {
        if (session.Library.tools[me.Tool].behaviour != ToolBehaviour.Detector) return;
        float best = float.MaxValue;
        foreach (var d in s.Devices)
        {
            if (d.Status != DeviceStatus.Buried) continue;
            float dx = d.X - me.X, dy = d.Y - me.Y;
            best = Mathf.Min(best, Mathf.Sqrt(dx * dx + dy * dy));
        }
        float range = session.Config.detectorRange;
        if (best > range || Time.time < nextBeep) return;
        nextBeep = Time.time + Mathf.Lerp(0.12f, 1.1f, best / range);
        AudioManager.Current?.Play(AudioManager.Current.Library.detectorBeep, 0.6f);
    }
}
