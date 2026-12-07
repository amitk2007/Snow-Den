using System;
using Core;
using UnityEngine;

/// <summary>The van's tabs: shop (snow tools for cash, tech tools for data), files, and hacks.</summary>
public static class VanScreens
{
    public static void Shop(UiKit kit, RectTransform list, Session session)
    {
        var s = session.State;
        int me = session.LocalId;
        int spendable = s.Spendable(me);
        var head = kit.Row(list, 16, TextAnchor.MiddleLeft);
        kit.Label(head, $"Pocket ${UiKit.Money(s.Players[me].Pocket)}", 26, kit.cashColour, TextAnchor.MiddleLeft, 340);
        kit.Label(head, $"Bank ${UiKit.Money(s.Cash)}", 26, kit.cashColour, TextAnchor.MiddleLeft, 340);
        kit.Label(head, $"Data {UiKit.Money(s.Data)}", 26, kit.dataColour, TextAnchor.MiddleLeft, 300);
        for (int tier = 0; tier <= 3; tier++)
        {
            string[] names = { "Start", "Early", "Mid", "Late" };
            kit.Label(list, "— " + names[tier] + " —", 22, kit.mutedColour, TextAnchor.MiddleCenter, 1180);
            for (int i = 0; i < session.Library.tools.Count; i++)
            {
                var t = session.Library.tools[i];
                if (t.tier != tier) continue;
                int id = i;
                var row = kit.Row(list, 12, TextAnchor.MiddleLeft);
                kit.Icon(row, t.icon, 48);
                var col = kit.Column(row, 2, TextAnchor.MiddleLeft);
                kit.Label(col, t.displayName, 24, kit.textColour, TextAnchor.MiddleLeft, 720);
                var desc = kit.Label(col, t.description, 18, kit.mutedColour, TextAnchor.MiddleLeft, 720);
                desc.horizontalOverflow = HorizontalWrapMode.Wrap;
                if (s.Owned[i])
                {
                    kit.Label(row, "Owned", 22, new Color(0.5f, 0.9f, 0.5f), TextAnchor.MiddleCenter, 300);
                    continue;
                }
                bool cash = t.currency == Currency.Cash;
                bool afford = cash ? spendable >= t.price : s.Data >= t.price;
                var b = kit.Button(row, cash ? $"Buy ${UiKit.Money(t.price)}" : $"Buy {UiKit.Money(t.price)} data", () => session.Buy(id), 300);
                b.Interactable = afford;
                b.Label.color = !afford ? new Color(0.35f, 0.38f, 0.48f) : cash ? kit.cashColour : kit.dataColour;
            }
        }
    }

    public static void Files(UiKit kit, RectTransform list, Session session, Action<int> open)
    {
        var s = session.State;
        int found = 0;
        for (int i = 0; i < session.Library.files.Count; i++)
        {
            if (!s.FilesUnlocked[i]) continue;
            found++;
            int id = i;
            var f = session.Library.files[i];
            var row = kit.Row(list, 12, TextAnchor.MiddleLeft);
            kit.Label(row, f.title, 22, string.IsNullOrEmpty(f.fragment) ? kit.textColour : kit.dataColour, TextAnchor.MiddleLeft, 860);
            kit.Button(row, "Read", () => open(id), 200);
        }
        kit.Label(list, $"{found} of {session.Library.files.Count} files found. Crack devices to find more.", 20, kit.mutedColour, TextAnchor.MiddleCenter, 1180);
    }

    public static void Hacks(UiKit kit, RectTransform list, Session session)
    {
        var s = session.State;
        bool any = false;
        for (int i = 0; i < session.Library.tools.Count; i++)
        {
            var t = session.Library.tools[i];
            if (t.behaviour != ToolBehaviour.Heaters && t.behaviour != ToolBehaviour.Bots && t.behaviour != ToolBehaviour.Sprinklers) continue;
            any = true;
            int id = i;
            var row = kit.Row(list, 12, TextAnchor.MiddleLeft);
            kit.Icon(row, t.icon, 48);
            kit.Label(row, t.displayName, 24, kit.textColour, TextAnchor.MiddleLeft, 400);
            if (!s.Owned[i])
            {
                kit.Label(row, "Not bought yet (shop)", 20, kit.mutedColour, TextAnchor.MiddleLeft, 400);
                continue;
            }
            if (t.behaviour == ToolBehaviour.Sprinklers)
            {
                kit.Label(row, "Stand next to a sprinkler and press E", 20, kit.mutedColour, TextAnchor.MiddleLeft, 600);
                continue;
            }
            bool running = t.behaviour == ToolBehaviour.Heaters ? s.HeatersOn : s.Bots.Count > 0;
            var b = kit.Button(row, running ? "Running in this district" : "Turn on here", () => session.ActivateHack(id), 400);
            b.Interactable = !running;
        }
        if (!any) kit.Label(list, "No hacks.", 20, kit.mutedColour);
    }
}
