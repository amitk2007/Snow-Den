using System;
using System.Collections.Generic;
using System.Text;
using Core;
using UnityEditor;
using UnityEngine;

// Test cases M3-M6 and B5/B6 (docs/TEST_CASES.md): checks every district's data with the real content.
public static class MapChecks
{
    public static string Run()
    {
        var lib = AssetDatabase.LoadAssetAtPath<ContentLibrary>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("t:ContentLibrary")[0]));
        var config = GameAssets.Config;
        var content = lib.Build(config);
        var sb = new StringBuilder();
        for (int di = 0; di < content.Districts.Count; di++)
        {
            var s = new GameState(content);
            for (int i = 0; i < 4; i++) Host.AddPlayer(s, i, "P" + i);
            Host.StartDistrict(s, di);
            var spec = s.DistrictSpec;
            var g = s.Grid;
            int W = g.Width, H = g.Height;
            sb.AppendLine($"== {di} {spec.Name} {W}x{H} keysNeeded={spec.KeysNeeded} wade={s.WadeDepth}");

            // Spawn spots (B5 / M3).
            foreach (var p in s.Players)
            {
                int tx = (int)Math.Floor(p.X), ty = (int)Math.Floor(p.Y);
                string inside = g.IsInside(tx, ty) ? "" : " OUTSIDE";
                int d = g.Get(tx, ty);
                bool solid = g.IsSolid(tx, ty);
                if (d > s.WadeDepth || solid || inside != "" || g.BlockAt(tx, ty) > 0)
                    sb.AppendLine($"  SPAWN P{p.Id} at ({p.X:0.0},{p.Y:0.0}) tile ({tx},{ty}) depth={d} solid={solid} block={g.BlockAt(tx, ty)}{inside}");
            }

            // Flood fill over tiles a player can stand on once dug (not solid), from player 0.
            var comp = new int[W * H];
            int sx = (int)Math.Floor(s.Players[0].X), sy = (int)Math.Floor(s.Players[0].Y);
            var q = new Queue<int>();
            if (g.IsInside(sx, sy) && !g.IsSolid(sx, sy)) { comp[g.Index(sx, sy)] = 1; q.Enqueue(g.Index(sx, sy)); }
            // Walkable now without digging (depth <= wade, no block): second fill.
            var free = new bool[W * H];
            var q2 = new Queue<int>();
            if (g.IsInside(sx, sy) && g.CanWalk(sx, sy, s.WadeDepth)) { free[g.Index(sx, sy)] = true; q2.Enqueue(g.Index(sx, sy)); }
            int[] dx = { 1, -1, 0, 0 }, dy = { 0, 0, 1, -1 };
            while (q.Count > 0)
            {
                int i = q.Dequeue(); int x = i % W, y = i / W;
                for (int k = 0; k < 4; k++)
                {
                    int nx = x + dx[k], ny = y + dy[k];
                    if (!g.IsInside(nx, ny) || g.IsSolid(nx, ny)) continue;
                    int ni = g.Index(nx, ny);
                    if (comp[ni] != 0) continue;
                    comp[ni] = 1; q.Enqueue(ni);
                }
            }
            while (q2.Count > 0)
            {
                int i = q2.Dequeue(); int x = i % W, y = i / W;
                for (int k = 0; k < 4; k++)
                {
                    int nx = x + dx[k], ny = y + dy[k];
                    if (!g.IsInside(nx, ny) || !g.CanWalk(nx, ny, s.WadeDepth)) continue;
                    int ni = g.Index(nx, ny);
                    if (free[ni]) continue;
                    free[ni] = true; q2.Enqueue(ni);
                }
            }
            int freeCount = 0; foreach (var f in free) if (f) freeCount++;
            sb.AppendLine($"  start area walkable without digging: {freeCount} tiles");

            // M4 / B6: snowy tiles nobody can reach.
            int unreachable = 0; var ex = new List<string>();
            for (int i = 0; i < W * H; i++)
                if (g.StartedSnowy(i) && comp[i] == 0) { unreachable++; if (ex.Count < 8) ex.Add($"({i % W},{i / W})"); }
            sb.AppendLine($"  snowy tiles: {g.SnowyAtStart}, unreachable: {unreachable} ({100f * unreachable / Math.Max(1, g.SnowyAtStart):0.00} %) {string.Join(" ", ex)}");

            // Stations reachable (M3).
            void Station(string name, bool has, float x, float y, float range)
            {
                if (!has) return;
                bool ok = false, okFree = false;
                for (int i = 0; i < W * H; i++)
                {
                    float cx = i % W + 0.5f, cy = i / W + 0.5f;
                    if ((cx - x) * (cx - x) + (cy - y) * (cy - y) > range * range) continue;
                    if (comp[i] != 0) ok = true;
                    if (free[i]) okFree = true;
                }
                sb.AppendLine($"  {name} at ({x:0.0},{y:0.0}): reachable={ok} withoutDigging={okFree}");
            }
            Station("van", true, spec.VanX, spec.VanY, s.Rules.VanRange);
            Station("bank", spec.HasBank, spec.BankX, spec.BankY, s.Rules.BankRange);
            Station("shop", spec.HasShop, spec.ShopX, spec.ShopY, s.Rules.BankRange);
            Station("gate", !spec.HasWeatherMachine || true, spec.GateX, spec.GateY, s.Rules.GateRange);
            if (spec.HasWeatherMachine) Station("machine", true, spec.MachineX, spec.MachineY, 3f);

            // M5 / M6: devices.
            int keys = 0;
            foreach (var d in s.Devices)
            {
                int tx = (int)Math.Floor(d.X), ty = (int)Math.Floor(d.Y);
                if (d.IsKey) keys++;
                bool reach = false;
                for (int k = 0; k < 4; k++)
                {
                    int nx = tx + dx[k], ny = ty + dy[k];
                    if (g.IsInside(nx, ny) && comp[g.Index(nx, ny)] != 0) reach = true;
                }
                bool pickReach = g.IsInside(tx, ty) && comp[g.Index(tx, ty)] != 0;
                if (!reach || !pickReach || g.IsSolid(tx, ty) || g.IsProtected(tx, ty))
                    sb.AppendLine($"  DEVICE {d.Id} {content.Devices[d.Spec].Name} at ({tx},{ty}) solid={g.IsSolid(tx, ty)} protected={g.IsProtected(tx, ty)} digReach={reach} standReach={pickReach} status={d.Status}");
            }
            sb.AppendLine($"  devices={s.Devices.Count} keyDevices={keys} needed={spec.KeysNeeded}" + (keys < spec.KeysNeeded ? "  NOT ENOUGH KEYS" : ""));

            int lootBad = 0, lootTotal = 0, lootValue = 0;
            foreach (var l in s.Loot)
            {
                int tx = (int)Math.Floor(l.X), ty = (int)Math.Floor(l.Y);
                lootTotal++; lootValue += content.Loot[l.Kind].Value;
                if (!g.IsInside(tx, ty) || g.IsSolid(tx, ty) || comp[g.Index(tx, ty)] == 0 || g.Get(tx, ty) == 0)
                {
                    lootBad++;
                    if (lootBad <= 5) sb.AppendLine($"  LOOT at ({tx},{ty}) solid={g.IsSolid(tx, ty)} depth={g.Get(tx, ty)} reach={(g.IsInside(tx, ty) ? comp[g.Index(tx, ty)] : -1)}");
                }
            }
            sb.AppendLine($"  loot={lootTotal} value=${lootValue} bad={lootBad}");
        }
        return sb.ToString();
    }
}
