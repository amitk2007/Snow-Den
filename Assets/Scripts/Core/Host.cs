using System;
using System.Collections.Generic;

namespace Core
{
    /// <summary>
    /// The host's "apply" layer: every change to the game state goes through one of these functions, in single player
    /// too. A request that is not allowed fails quietly and returns false.
    /// </summary>
    public static class Host
    {
        static readonly List<GridPos> shapeTiles = new List<GridPos>();

        // ------------------------------------------------------------------ districts and players

        public static void StartDistrict(GameState s, int index)
        {
            var spec = s.Content.Districts[index];
            var keep = new List<DeviceState>();
            foreach (var d in s.Devices)
            {
                if (d.Status == DeviceStatus.Queued || d.Status == DeviceStatus.Cracking)
                {
                    d.Status = DeviceStatus.Queued; // a mini-game in progress is left: the device waits again
                    d.CrackedBy = -1;
                    keep.Add(d);
                }
                // Carried and found-but-left devices go into the van's queue: nothing found is ever lost.
                else if (d.Status == DeviceStatus.Carried || d.Status == DeviceStatus.Loose)
                {
                    d.Status = DeviceStatus.Queued;
                    d.Carrier = -1;
                    keep.Add(d);
                }
            }
            s.Devices.Clear();
            s.Devices.AddRange(keep);
            foreach (var p in s.Players) p.Carry.Clear();

            s.District = index;
            s.Grid = new SnowGrid(spec.Width, spec.Height, s.Rules.MaxDepth);
            for (int y = 0; y < spec.Height; y++)
            for (int x = 0; x < spec.Width; x++)
            {
                int i = y * spec.Width + x;
                bool block = spec.IceBlock != null && spec.IceBlock[i];
                s.Grid.SetupTile(x, y, spec.StartDepth[i], spec.Solid[i], spec.Protected[i], block ? s.Rules.IceBlockHits : 0);
            }
            s.Grid.RecountStart();

            int nextId = 1;
            foreach (var d in s.Devices) if (d.Id >= nextId) nextId = d.Id + 1;
            nextId = Math.Max(nextId, (index + 1) * 1000);
            foreach (var sp in spec.Devices)
            {
                var d = new DeviceState
                {
                    Id = nextId++, Spec = sp.Spec, X = sp.X + 0.5f, Y = sp.Y + 0.5f, IsKey = sp.IsKey, File = sp.File,
                    Status = s.Grid.Get(sp.X, sp.Y) > 0 ? DeviceStatus.Buried : DeviceStatus.Loose,
                };
                s.Devices.Add(d);
            }

            s.Loot.Clear();
            foreach (var l in spec.Loot)
                s.Loot.Add(new LootState { Kind = l.Kind, X = l.X + 0.5f, Y = l.Y + 0.5f });

            s.KeysFound = 0;
            s.GateOpen = spec.KeysNeeded == 0 && !spec.HasWeatherMachine;
            s.ClearBonusPaid = false;
            s.HeatersOn = false;
            s.HeatersLeft = 0;
            s.Bots.Clear();
            s.Drones.Clear();
            s.Boosters.Clear();
            s.IceLeft.Clear();
            foreach (var p in s.Players)
            {
                Spawn(spec, p);
                p.Driving = false;
                p.RidingWith = -1;
            }
            s.Changed();
            s.Emit(EventKind.DistrictChanged, index);
        }

        public static bool AddPlayer(GameState s, int id, string name)
        {
            if (id < 0 || id >= GameState.MaxPlayers) return false;
            var p = s.Players[id];
            p.Active = true;
            p.Name = name ?? "";
            var spec = s.DistrictSpec;
            if (spec != null) Spawn(spec, p);
            p.Tool = FirstOwnedDigTool(s);
            s.Changed();
            return true;
        }

        /// <summary>Where a player starts in a district: next to the van, or between the bank and shop when there are
        /// both, so they are in view from the first second.</summary>
        static void Spawn(DistrictSpec spec, PlayerState p) => SpawnPoint(spec, p.Id, out p.X, out p.Y);

        /// <summary>Where player <paramref name="id"/> starts in a district. Every machine can work it out, so a client
        /// moves its own player there when the district changes.</summary>
        public static void SpawnPoint(DistrictSpec spec, int id, out float x, out float y)
        {
            x = spec.VanX + id * 0.6f - 0.9f;
            y = spec.VanY - 1.5f;
            if (spec.HasBank && spec.HasShop)
            {
                x = (spec.BankX + spec.ShopX) * 0.5f + id * 0.6f - 0.9f;
                y = Math.Min(spec.BankY, spec.ShopY) - 0.3f;
            }
        }

        public static void RemovePlayer(GameState s, int id)
        {
            var p = s.Players[id];
            DropAll(s, p);
            p.RidingWith = -1;
            p.Driving = false;
            UnseatPassengers(s, id);
            StopCrack(s, id);
            // Nobody loses money by leaving: an unbanked pocket goes to the crew's bank.
            s.Cash += p.Pocket;
            p.Pocket = 0;
            p.Active = false;
            s.Changed();
        }

        static int FirstOwnedDigTool(GameState s)
        {
            int best = 0;
            foreach (var t in s.Content.Tools)
                if (s.Owned[t.Id] && t.Behaviour == ToolBehaviour.Dig) best = t.Id;
            return best;
        }

        /// <summary>A player reports where they are. Positions are owned by each player's own machine.</summary>
        public static void SetPosition(GameState s, int id, float x, float y)
        {
            var p = s.Players[id];
            if (!p.Active || p.RidingWith >= 0) return; // a passenger goes where the truck goes
            Place(s, p, x, y);
            foreach (var rider in s.Players)
                if (rider.Active && rider.RidingWith == id) Place(s, rider, x, y);
        }

        static void Place(GameState s, PlayerState p, float x, float y)
        {
            p.X = x;
            p.Y = y;
            foreach (var did in p.Carry)
            {
                var d = s.Device(did);
                if (d != null) { d.X = x; d.Y = y; }
            }
        }

        // ------------------------------------------------------------------ plow truck passenger

        /// <summary>The passenger riding with this driver, or -1.</summary>
        public static int PassengerOf(GameState s, int driver)
        {
            foreach (var p in s.Players) if (p.Active && p.RidingWith == driver) return p.Id;
            return -1;
        }

        /// <summary>A driving player with a free seat within reach of this player, or -1.</summary>
        public static int TruckInReach(GameState s, PlayerState p)
        {
            if (p.Driving || p.RidingWith >= 0) return -1;
            float best = s.Content.Rules.BoardRange;
            int found = -1;
            foreach (var d in s.Players)
            {
                if (!d.Active || d.Id == p.Id || !d.Driving || PassengerOf(s, d.Id) >= 0) continue;
                float dist = (float)Math.Sqrt((d.X - p.X) * (d.X - p.X) + (d.Y - p.Y) * (d.Y - p.Y));
                if (dist <= best) { best = dist; found = d.Id; }
            }
            return found;
        }

        /// <summary>
        /// E next to a driving plow truck: climb in as its one passenger. E while riding: get out beside it. The
        /// passenger moves with the truck and can still throw snowballs and use their tool.
        /// </summary>
        public static bool Board(GameState s, int id)
        {
            var p = s.Players[id];
            if (!p.Active) return false;
            if (p.RidingWith >= 0)
            {
                p.RidingWith = -1;
                p.X += s.Rules.BoardStepOut; // step out beside the truck
                s.Emit(EventKind.Boarded, id, -1);
                s.Changed();
                return true;
            }
            int truck = TruckInReach(s, p);
            if (truck < 0) return false;
            p.RidingWith = truck;
            Place(s, p, s.Players[truck].X, s.Players[truck].Y);
            s.Emit(EventKind.Boarded, id, truck);
            s.Changed();
            return true;
        }

        static void UnseatPassengers(GameState s, int driver)
        {
            foreach (var r in s.Players)
            {
                if (!r.Active || r.RidingWith != driver) continue;
                r.RidingWith = -1;
                r.X += s.Rules.BoardStepOut;
                s.Emit(EventKind.Boarded, r.Id, -1);
            }
        }

        public static bool SelectTool(GameState s, int id, int tool)
        {
            if (tool < 0 || tool >= s.Owned.Length || !s.Owned[tool]) return false;
            var p = s.Players[id];
            p.Tool = tool;
            bool driving = s.Content.Tools[tool].Behaviour == ToolBehaviour.Plow && p.RidingWith < 0;
            if (p.Driving && !driving) UnseatPassengers(s, id); // the truck is put away
            p.Driving = driving;
            s.Changed();
            return true;
        }

        // ------------------------------------------------------------------ tools

        /// <summary>Uses the player's selected tool towards an aim point (world units, 1 unit = 1 tile).</summary>
        public static bool UseTool(GameState s, int id, float aimX, float aimY)
        {
            var p = s.Players[id];
            if (!p.Active || s.Grid == null) return false;
            if (p.StuckLeft > 0 || p.FrozenLeft > 0) return false;
            var tool = s.Content.Tools[p.Tool];
            if (!s.Owned[tool.Id]) return false;
            if (p.ToolReadyAt.TryGetValue(tool.Id, out float ready) && s.Time < ready - 0.02f) return false;
            if (tool.TwoHanded && HandsFull(s, p)) return false;

            // Tools reach the tile right in front of the player's own tile, in the direction of the aim.
            int px = (int)Math.Floor(p.X), py = (int)Math.Floor(p.Y);
            ToolShapes.Facing(aimX - (px + 0.5f), aimY - (py + 0.5f), out int dx, out int dy);
            var front = new GridPos(px + dx, py + dy);

            bool used;
            switch (tool.Behaviour)
            {
                case ToolBehaviour.Dig:
                case ToolBehaviour.Blower:
                case ToolBehaviour.Plow:
                case ToolBehaviour.Flame:
                    used = Dig(s, p, tool, front, dx, dy);
                    break;
                case ToolBehaviour.Salt:
                    used = Salt(s, p, tool, front, dx, dy);
                    break;
                case ToolBehaviour.Drone:
                    used = LaunchDrone(s, id);
                    break;
                case ToolBehaviour.Booster:
                    s.Boosters.Clear();
                    s.Boosters.Add(new BoosterState { X = p.X, Y = p.Y });
                    s.Changed();
                    s.Emit(EventKind.Placed, id, tool.Id, 0, p.X, p.Y);
                    used = true;
                    break;
                default:
                    used = false;
                    break;
            }
            if (used) p.ToolReadyAt[tool.Id] = s.Time + tool.Cooldown;
            return used;
        }

        /// <summary>True when the player's hands are taken by a device (no sled to put it on): two-handed tools wait.</summary>
        public static bool HandsFull(GameState s, PlayerState p) =>
            p.Carry.Count > 0 && !s.Has(ToolBehaviour.Sled);

        static bool Dig(GameState s, PlayerState p, ToolSpec tool, GridPos front, int dx, int dy)
        {
            shapeTiles.Clear();
            ToolShapes.Tiles(tool.Shape, front, dx, dy, tool.Reach, shapeTiles);
            var g = s.Grid;
            bool any = false;
            int amount = tool.Behaviour == ToolBehaviour.Flame ? g.MaxDepth : tool.DepthPerHit;
            foreach (var t in shapeTiles)
            {
                if (!g.IsInside(t)) continue;
                if (g.BlockAt(t.X, t.Y) > 0)
                {
                    // Ice blocks: one hit point per hit whatever the tool; the flamethrower melts them at once and
                    // the blower only moves loose snow.
                    if (tool.Behaviour == ToolBehaviour.Blower) continue;
                    int hits = tool.Behaviour == ToolBehaviour.Flame ? SnowGrid.MaxBlock : 1;
                    if (g.Chip(t.X, t.Y, hits) == 0) continue;
                    any = true;
                    bool broke = g.BlockAt(t.X, t.Y) == 0;
                    s.Emit(EventKind.IceChipped, p.Id, broke ? 1 : 0, 0, t.X, t.Y);
                    if (broke) Reveal(s, t.X, t.Y, tool.Behaviour == ToolBehaviour.Flame);
                    continue;
                }
                int removed = g.Lower(t.X, t.Y, amount);
                if (removed > 0)
                {
                    any = true;
                    s.Emit(EventKind.Dug, p.Id, tool.Id, (dx + 1) + (dy + 1) * 3, t.X, t.Y);
                    if (tool.MovesSnow && tool.ThrowDistance > 0) Throw(s, p, t, dx, dy, tool.ThrowDistance, removed);
                }
                if (g.Get(t.X, t.Y) == 0) Reveal(s, t.X, t.Y, tool.Behaviour == ToolBehaviour.Flame);
            }
            if (any) CheckClearBonus(s);
            return true;
        }

        static void Throw(GameState s, PlayerState from, GridPos t, int dx, int dy, int distance, int amount)
        {
            int lx = t.X + dx * distance, ly = t.Y + dy * distance;
            var g = s.Grid;
            if (!g.IsInside(lx, ly) || g.IsSolid(lx, ly) || g.IsProtected(lx, ly)) return;
            int cap = g.Get(lx, ly) == 0 ? s.Rules.ReSnowMax : g.MaxDepth;
            if (g.Raise(lx, ly, amount, cap) > 0) HideDevices(s, lx, ly);

            if (!s.PranksOn) return;
            foreach (var q in s.Players)
            {
                if (!q.Active || q.Id == from.Id) continue;
                if ((int)Math.Floor(q.X) != lx || (int)Math.Floor(q.Y) != ly) continue;
                if (q.BuryImmuneLeft > 0 || q.StuckLeft > 0) continue;
                q.StuckLeft = s.Rules.BurySeconds;
                q.BuryImmuneLeft = s.Rules.BurySeconds + s.Rules.BuryImmuneSeconds;
                s.Changed();
                s.Emit(EventKind.Buried, q.Id);
            }
        }

        static bool Salt(GameState s, PlayerState p, ToolSpec tool, GridPos front, int dx, int dy)
        {
            shapeTiles.Clear();
            ToolShapes.Tiles(tool.Shape, front, dx, dy, tool.Reach, shapeTiles);
            bool any = false;
            foreach (var t in shapeTiles)
            {
                if (!s.Grid.IsInside(t) || s.Grid.Get(t.X, t.Y) == 0) continue;
                int i = s.Grid.Index(t.X, t.Y);
                if (!s.Grid.IsSalted(i)) s.Emit(EventKind.Salted, p.Id, 0, 0, t.X, t.Y);
                s.Grid.SetSalt(i, true);
                any = true;
            }
            return any;
        }

        static void Reveal(GameState s, int x, int y, bool thaw)
        {
            foreach (var d in s.Devices)
            {
                if (d.Status != DeviceStatus.Buried) continue;
                if ((int)Math.Floor(d.X) != x || (int)Math.Floor(d.Y) != y) continue;
                d.Status = DeviceStatus.Loose;
                if (thaw) d.Thawed = true;
                s.Changed();
                s.Emit(EventKind.DeviceFound, d.Id, 0, 0, d.X, d.Y);
            }
        }

        // Snow thrown onto a loose device buries it again; it shows up as soon as the tile is cleared.
        static void HideDevices(GameState s, int x, int y)
        {
            foreach (var d in s.Devices)
            {
                if (d.Status != DeviceStatus.Loose) continue;
                if ((int)Math.Floor(d.X) != x || (int)Math.Floor(d.Y) != y) continue;
                d.Status = DeviceStatus.Buried;
                s.Changed();
            }
        }

        static void CheckClearBonus(GameState s)
        {
            if (s.ClearBonusPaid || s.Grid.ClearedShare < 0.999f) return;
            s.ClearBonusPaid = true;
            s.Cash += s.Rules.ClearBonusCash;
            s.Changed();
            s.Emit(EventKind.ClearBonus, s.Rules.ClearBonusCash);
        }

        // ------------------------------------------------------------------ carrying, van, shop

        public static bool Pickup(GameState s, int id)
        {
            var p = s.Players[id];
            if (!p.Active || p.StuckLeft > 0) return false;
            if (p.Carry.Count >= s.CarryCapacity) return false;
            DeviceState best = null;
            float bestDist = s.Rules.PickupRange * s.Rules.PickupRange;
            foreach (var d in s.Devices)
            {
                if (d.Status != DeviceStatus.Loose) continue;
                float dx = d.X - p.X, dy = d.Y - p.Y, dist = dx * dx + dy * dy;
                if (dist <= bestDist) { bestDist = dist; best = d; }
            }
            if (best == null) return false;
            best.Status = DeviceStatus.Carried;
            best.Carrier = id;
            p.Carry.Add(best.Id);
            s.Changed();
            s.Emit(EventKind.DevicePicked, best.Id, id);
            return true;
        }

        public static bool Drop(GameState s, int id)
        {
            var p = s.Players[id];
            if (p.Carry.Count == 0) return false;
            DropAll(s, p);
            return true;
        }

        static void DropAll(GameState s, PlayerState p)
        {
            for (int k = 0; k < p.Carry.Count; k++)
            {
                var d = s.Device(p.Carry[k]);
                if (d == null) continue;
                d.Status = DeviceStatus.Loose;
                d.Carrier = -1;
                d.X = p.X + (k % 3 - 1) * 0.4f;
                d.Y = p.Y - 0.3f - (k / 3) * 0.4f;
                s.Emit(EventKind.DeviceDropped, d.Id);
            }
            p.Carry.Clear();
            s.Changed();
        }

        public static bool NearVan(GameState s, PlayerState p)
        {
            var spec = s.DistrictSpec;
            if (spec == null) return false;
            float dx = p.X - spec.VanX, dy = p.Y - spec.VanY;
            return dx * dx + dy * dy <= s.Rules.VanRange * s.Rules.VanRange;
        }

        /// <summary>Puts every device the player carries into the van's cracking queue.</summary>
        public static bool Deposit(GameState s, int id)
        {
            var p = s.Players[id];
            if (p.Carry.Count == 0 || !NearVan(s, p)) return false;
            foreach (var did in p.Carry)
            {
                var d = s.Device(did);
                if (d == null) continue;
                d.Status = DeviceStatus.Queued;
                d.Carrier = -1;
            }
            p.Carry.Clear();
            s.Changed();
            return true;
        }

        public static bool Buy(GameState s, int tool) => Buy(s, -1, tool);

        /// <summary>
        /// Buys a tool for the crew. Cash comes from the buyer's own pocket first, then from the crew's bank.
        /// </summary>
        public static bool Buy(GameState s, int buyer, int tool)
        {
            if (tool < 0 || tool >= s.Owned.Length || s.Owned[tool]) return false;
            var t = s.Content.Tools[tool];
            if (t.Currency == Currency.Cash)
            {
                if (s.Spendable(buyer) < t.Price) return false;
                int fromPocket = 0;
                if (buyer >= 0 && buyer < GameState.MaxPlayers)
                {
                    fromPocket = Math.Min(s.Players[buyer].Pocket, t.Price);
                    s.Players[buyer].Pocket -= fromPocket;
                }
                s.Cash -= t.Price - fromPocket;
            }
            else
            {
                if (s.Data < t.Price) return false;
                s.Data -= t.Price;
            }
            s.Owned[tool] = true;
            s.Changed();
            s.Emit(EventKind.Bought, tool);
            if (t.Behaviour == ToolBehaviour.Heaters || t.Behaviour == ToolBehaviour.Bots) Activate(s, t);
            // A new snow tool goes straight into the buyer's hands, so they feel it at once. The plow truck waits:
            // taking it out starts driving.
            if (buyer >= 0 && buyer < GameState.MaxPlayers && s.Players[buyer].Active && IsHandTool(t.Behaviour))
                SelectTool(s, buyer, tool);
            return true;
        }

        static bool IsHandTool(ToolBehaviour b) =>
            b == ToolBehaviour.Dig || b == ToolBehaviour.Blower || b == ToolBehaviour.Salt || b == ToolBehaviour.Flame;

        /// <summary>Turns on a bought hack (heaters, plow bots) in the current district.</summary>
        public static bool ActivateHack(GameState s, int tool)
        {
            if (tool < 0 || tool >= s.Owned.Length || !s.Owned[tool]) return false;
            return Activate(s, s.Content.Tools[tool]);
        }

        static bool Activate(GameState s, ToolSpec t)
        {
            var spec = s.DistrictSpec;
            if (spec == null) return false;
            if (t.Behaviour == ToolBehaviour.Heaters)
            {
                if (s.HeatersOn) return false;
                s.HeatersOn = true;
                s.HeatersLeft = s.Rules.HeaterSeconds;
            }
            else if (t.Behaviour == ToolBehaviour.Bots)
            {
                if (s.Bots.Count > 0) return false;
                for (int i = 0; i < s.Rules.BotCount; i++)
                    s.Bots.Add(new BotState { X = spec.VanX + s.Rules.BotStartX + i, Y = spec.VanY + s.Rules.BotStartY });
            }
            else return false;
            s.Changed();
            s.Emit(EventKind.HackOn, t.Id);
            return true;
        }

        public static bool TriggerSprinkler(GameState s, int id)
        {
            var p = s.Players[id];
            var spec = s.DistrictSpec;
            if (spec == null || !s.Has(ToolBehaviour.Sprinklers)) return false;
            foreach (var sp in spec.Sprinklers)
            {
                float dx = sp.X + 0.5f - p.X, dy = sp.Y + 0.5f - p.Y;
                if (dx * dx + dy * dy > s.Rules.SprinklerReach * s.Rules.SprinklerReach) continue;
                int r = s.Rules.SprinklerRadius;
                for (int y = sp.Y - r; y <= sp.Y + r; y++)
                for (int x = sp.X - r; x <= sp.X + r; x++)
                {
                    if (!s.Grid.IsInside(x, y) || s.Grid.IsSolid(x, y) || s.Grid.BlockAt(x, y) > 0) continue;
                    if ((x - sp.X) * (x - sp.X) + (y - sp.Y) * (y - sp.Y) > r * r + r) continue;
                    s.Grid.Lower(x, y, s.Grid.MaxDepth);
                    Reveal(s, x, y, false);
                    int i = s.Grid.Index(x, y);
                    s.Grid.SetIce(i, true);
                    s.IceLeft[i] = s.Rules.IceSeconds;
                }
                CheckClearBonus(s);
                s.Emit(EventKind.Sprinkler, 0, 0, 0, sp.X, sp.Y);
                return true;
            }
            return false;
        }

        public static bool NearGate(GameState s, PlayerState p)
        {
            var spec = s.DistrictSpec;
            if (spec == null) return false;
            float dx = p.X - spec.GateX, dy = p.Y - spec.GateY;
            return dx * dx + dy * dy <= s.Rules.GateRange * s.Rules.GateRange;
        }

        /// <summary>Moves the whole crew to the next district once the gate is open.</summary>
        public static bool Travel(GameState s, int id)
        {
            var p = s.Players[id];
            if (!s.GateOpen || !NearGate(s, p)) return false;
            if (s.District + 1 >= s.Content.Districts.Count) return false;
            StartDistrict(s, s.District + 1);
            return true;
        }

        public static bool ChooseEnding(GameState s, int id, int choice)
        {
            var spec = s.DistrictSpec;
            var p = s.Players[id];
            if (spec == null || !spec.HasWeatherMachine || s.Ending >= 0) return false;
            if (!s.GateOpen) return false;
            float dx = p.X - spec.MachineX, dy = p.Y - spec.MachineY;
            if (dx * dx + dy * dy > s.Rules.MachineRange * s.Rules.MachineRange) return false;
            s.Ending = choice == 0 ? 0 : 1;
            s.Changed();
            s.Emit(EventKind.Ending, s.Ending);
            return true;
        }

        // ------------------------------------------------------------------ pranks

        public static bool Prank(GameState s, int from, PrankKind kind, int target)
        {
            if (!s.PranksOn || from == target || target < 0 || target >= GameState.MaxPlayers) return false;
            var a = s.Players[from];
            var b = s.Players[target];
            if (!a.Active || !b.Active) return false;

            if (kind == PrankKind.Snowball)
            {
                if (s.Time < a.SnowballReadyAt) return false;
                float dx = b.X - a.X, dy = b.Y - a.Y;
                if (dx * dx + dy * dy > s.Rules.SnowballRange * s.Rules.SnowballRange) return false;
                a.SnowballReadyAt = s.Time + s.Rules.SnowballCooldown;
                if (b.Carry.Count > 0) DropAll(s, b);
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                if (len < 0.001f) len = 1f;
                s.Emit(EventKind.SnowballHit, from, target, 0, dx / len, dy / len);
                return true;
            }

            int key = (int)kind * 8 + target;
            if (a.PrankReadyAt.TryGetValue(key, out float ready) && s.Time < ready) return false;
            switch (kind)
            {
                case PrankKind.Popup:
                    if (!HasLaptop(s)) return false;
                    a.PrankReadyAt[key] = s.Time + s.Rules.PopupCooldown;
                    s.Emit(EventKind.Popup, target, from);
                    return true;
                case PrankKind.Ringtone:
                    if (!HasLaptop(s)) return false;
                    a.PrankReadyAt[key] = s.Time + s.Rules.RingtoneCooldown;
                    b.FrozenLeft = s.Rules.RingtoneSeconds;
                    s.Changed();
                    s.Emit(EventKind.Ringtone, target, from);
                    return true;
                case PrankKind.Scramble:
                    if (!s.Has(ToolBehaviour.Drone)) return false;
                    a.PrankReadyAt[key] = s.Time + s.Rules.ScrambleCooldown;
                    b.ScrambleLeft = s.Rules.ScrambleSeconds;
                    s.Changed();
                    s.Emit(EventKind.Scramble, target, from);
                    return true;
            }
            return false;
        }

        static bool HasLaptop(GameState s)
        {
            foreach (var t in s.Content.Tools)
                if (t.Behaviour == ToolBehaviour.Cracker && t.CrackSlots > 1 && s.Owned[t.Id]) return true;
            return false;
        }

        /// <summary>A stuck player mashing a key digs out sooner.</summary>
        public static void Struggle(GameState s, int id, float amount)
        {
            var p = s.Players[id];
            if (p.StuckLeft <= 0) return;
            p.StuckLeft = Math.Max(0, p.StuckLeft - amount);
            s.Changed();
        }

        // ------------------------------------------------------------------ time

        public static void Tick(GameState s, float dt)
        {
            s.Time += dt;
            if (s.Grid == null) return;
            TickPlayers(s, dt);
            TickLoot(s);
            TickBoosters(s);
            TickSalt(s, dt);
            TickIce(s, dt);
            TickHeaters(s, dt);
            TickBots(s, dt);
            TickDrones(s, dt);
        }

        static void TickPlayers(GameState s, float dt)
        {
            foreach (var p in s.Players)
            {
                if (!p.Active) continue;
                bool was = p.StuckLeft > 0 || p.FrozenLeft > 0 || p.ScrambleLeft > 0;
                p.StuckLeft = Math.Max(0, p.StuckLeft - dt);
                p.BuryImmuneLeft = Math.Max(0, p.BuryImmuneLeft - dt);
                p.FrozenLeft = Math.Max(0, p.FrozenLeft - dt);
                p.ScrambleLeft = Math.Max(0, p.ScrambleLeft - dt);
                bool now = p.StuckLeft > 0 || p.FrozenLeft > 0 || p.ScrambleLeft > 0;
                if (was != now) s.Changed();
            }
        }

        // Valuables lie under the snow: walking over one picks it up once its tile is dug clear.
        static void TickLoot(GameState s)
        {
            if (s.Loot.Count == 0) return;
            float range = s.Rules.LootPickupRange;
            foreach (var p in s.Players)
            {
                if (!p.Active || p.StuckLeft > 0) continue;
                foreach (var l in s.Loot)
                {
                    if (l.Taken) continue;
                    float dx = l.X - p.X, dy = l.Y - p.Y;
                    if (dx * dx + dy * dy > range * range) continue;
                    if (s.Grid.Get((int)Math.Floor(l.X), (int)Math.Floor(l.Y)) > 0) continue;
                    l.Taken = true;
                    int value = l.Kind >= 0 && l.Kind < s.Content.Loot.Count ? s.Content.Loot[l.Kind].Value : 0;
                    p.Pocket += value;
                    s.Changed();
                    s.Emit(EventKind.LootPicked, p.Id, value, l.Kind, l.X, l.Y);
                }
            }
        }

        public static bool NearBank(GameState s, PlayerState p)
        {
            var spec = s.DistrictSpec;
            if (spec == null || !spec.HasBank) return false;
            float dx = p.X - spec.BankX, dy = p.Y - spec.BankY;
            return dx * dx + dy * dy <= s.Rules.BankRange * s.Rules.BankRange;
        }

        public static bool NearShop(GameState s, PlayerState p)
        {
            var spec = s.DistrictSpec;
            if (spec == null || !spec.HasShop) return false;
            float dx = p.X - spec.ShopX, dy = p.Y - spec.ShopY;
            return dx * dx + dy * dy <= s.Rules.BankRange * s.Rules.BankRange;
        }

        public enum Station { None, Van, Bank, Shop }

        /// <summary>
        /// Which station E uses here. The bank and shop have small spots at their doors and win when the player stands at
        /// one (the closer of the two); the van, with its wider reach, is used otherwise.
        /// </summary>
        public static Station NearestStation(GameState s, PlayerState p)
        {
            var spec = s.DistrictSpec;
            if (spec == null) return Station.None;
            var best = Station.None;
            float bestDist = float.MaxValue;
            void Try(Station st, bool has, float x, float y, float range)
            {
                if (!has) return;
                float dx = p.X - x, dy = p.Y - y, d = dx * dx + dy * dy;
                if (d <= range * range && d < bestDist) { bestDist = d; best = st; }
            }
            Try(Station.Bank, spec.HasBank, spec.BankX, spec.BankY, s.Rules.BankRange);
            Try(Station.Shop, spec.HasShop, spec.ShopX, spec.ShopY, s.Rules.BankRange);
            if (best != Station.None) return best;
            Try(Station.Van, true, spec.VanX, spec.VanY, s.Rules.VanRange);
            return best;
        }

        /// <summary>Puts a player's pocket into the crew's bank, so everyone can spend it.</summary>
        public static bool Bank(GameState s, int id)
        {
            var p = s.Players[id];
            if (!p.Active || p.Pocket <= 0 || !NearBank(s, p)) return false;
            int amount = p.Pocket;
            s.Cash += amount;
            p.Pocket = 0;
            s.Changed();
            s.Emit(EventKind.Banked, id, amount);
            return true;
        }

        static void TickBoosters(GameState s)
        {
            if (s.Boosters.Count == 0) return;
            float r2 = s.Rules.BoosterRange * s.Rules.BoosterRange;
            foreach (var d in s.Devices)
            {
                if (d.Status != DeviceStatus.Loose) continue;
                foreach (var b in s.Boosters)
                {
                    float dx = d.X - b.X, dy = d.Y - b.Y;
                    if (dx * dx + dy * dy > r2) continue;
                    d.Status = DeviceStatus.Queued;
                    s.Changed();
                    break;
                }
            }
        }

        // ------------------------------------------------------------------ cracking at the van (mini-games)

        /// <summary>A player at the van takes the next waiting device into its mini-game. Returns the device id, or -1
        /// when they cannot: not at the van, stuck, frozen, riding, already cracking, nothing waiting, or no free slot.</summary>
        public static int StartCrack(GameState s, int player)
        {
            var next = NextCrack(s, player);
            if (next == null) return -1;
            next.Status = DeviceStatus.Cracking;
            next.CrackedBy = player;
            s.Changed();
            s.Emit(EventKind.CrackStarted, next.Id, player);
            return next.Id;
        }

        /// <summary>Whether <see cref="StartCrack"/> would give this player a device now (clients ask before sending E).</summary>
        public static bool CanStartCrack(GameState s, int player) => NextCrack(s, player) != null;

        static DeviceState NextCrack(GameState s, int player)
        {
            var p = s.Players[player];
            if (!p.Active || p.RidingWith >= 0 || p.StuckLeft > 0 || p.FrozenLeft > 0 || !NearVan(s, p)) return null;
            int busy = 0;
            DeviceState next = null;
            foreach (var d in s.Devices)
            {
                if (d.Status == DeviceStatus.Cracking)
                {
                    if (d.CrackedBy == player) return null;
                    busy++;
                }
                else if (d.Status == DeviceStatus.Queued && next == null) next = d;
            }
            return busy < s.CrackSlots ? next : null;
        }

        /// <summary>After a save is loaded: nobody is in a mini-game yet, so a device saved mid-crack (or by the old
        /// countdown) waits in the van again.</summary>
        public static void AfterLoad(GameState s)
        {
            foreach (var d in s.Devices)
                if (d.Status == DeviceStatus.Cracking)
                {
                    d.Status = DeviceStatus.Queued;
                    d.CrackedBy = -1;
                }
        }

        /// <summary>The cracker won the device's mini-game: it pays out. Only counts once, and only for that player.</summary>
        public static bool WinCrack(GameState s, int player, int device)
        {
            var d = s.Device(device);
            if (d == null || d.Status != DeviceStatus.Cracking || d.CrackedBy != player) return false;
            d.CrackedBy = -1;
            Finish(s, d);
            return true;
        }

        /// <summary>The cracker lost a try: the device stays theirs and the next try is easier.</summary>
        public static void FailCrack(GameState s, int player, int device)
        {
            var d = s.Device(device);
            if (d == null || d.Status != DeviceStatus.Cracking || d.CrackedBy != player) return;
            d.Fails++;
            s.Changed();
            s.Emit(EventKind.CrackFailed, device, player);
        }

        /// <summary>The player leaves their mini-game: the device waits in the van again.</summary>
        public static void StopCrack(GameState s, int player)
        {
            foreach (var d in s.Devices)
            {
                if (d.Status != DeviceStatus.Cracking || d.CrackedBy != player) continue;
                d.Status = DeviceStatus.Queued;
                d.CrackedBy = -1;
                s.Changed();
            }
        }

        /// <summary>How long and tough the device's mini-game is: its factor, eased by the laptop, thawing and failed
        /// tries, never below the floor.</summary>
        public static float CrackDifficulty(GameState s, DeviceState d)
        {
            var r = s.Rules;
            float ease = 1f - (HasLaptop(s) ? r.LaptopEase : 0f) - (d.Thawed ? r.ThawEase : 0f) - d.Fails * r.FailEase;
            return s.Content.Devices[d.Spec].CrackFactor * Math.Max(r.MinEase, ease);
        }

        static void Finish(GameState s, DeviceState d)
        {
            var spec = s.Content.Devices[d.Spec];
            d.Status = DeviceStatus.Cracked;
            s.Cash += spec.Cash;
            s.Data += spec.Data;
            s.Emit(EventKind.Cracked, d.Id, spec.Cash, spec.Data);
            if (d.File >= 0 && d.File < s.FilesUnlocked.Length && !s.FilesUnlocked[d.File])
            {
                s.FilesUnlocked[d.File] = true;
                s.Emit(EventKind.FileUnlocked, d.File);
            }
            if (d.IsKey && d.Id / 1000 == s.District + 1)
            {
                s.KeysFound++;
                var district = s.DistrictSpec;
                if (!s.GateOpen && s.KeysFound >= district.KeysNeeded)
                {
                    s.GateOpen = true;
                    s.Emit(EventKind.GateOpened, s.District);
                }
            }
            s.Changed();
        }

        static void TickSalt(GameState s, float dt)
        {
            s.SaltClock += dt;
            if (s.SaltClock < s.Rules.SaltMeltSeconds) return;
            s.SaltClock = 0;
            var g = s.Grid;
            bool any = false;
            for (int i = 0; i < g.Count; i++)
            {
                if (!g.IsSalted(i)) continue;
                int x = i % g.Width, y = i / g.Width;
                g.Lower(x, y, 1);
                if (g.Get(i) == 0) Reveal(s, x, y, false);
                any = true;
            }
            if (any) CheckClearBonus(s);
        }

        static readonly List<int> iceDone = new List<int>();

        static void TickIce(GameState s, float dt)
        {
            if (s.IceLeft.Count == 0) return;
            iceDone.Clear();
            var keys = new List<int>(s.IceLeft.Keys);
            foreach (var k in keys)
            {
                float left = s.IceLeft[k] - dt;
                if (left <= 0) iceDone.Add(k);
                else s.IceLeft[k] = left;
            }
            foreach (var k in iceDone)
            {
                s.IceLeft.Remove(k);
                s.Grid.SetIce(k, false);
            }
        }

        static void TickHeaters(GameState s, float dt)
        {
            if (!s.HeatersOn || s.HeatersLeft <= 0) return;
            var spec = s.DistrictSpec;
            float step = s.Rules.HeaterSeconds / s.Rules.MaxDepth;
            float before = s.HeatersLeft;
            s.HeatersLeft -= dt;
            if (Math.Floor(before / step) == Math.Floor(Math.Max(0, s.HeatersLeft) / step) && s.HeatersLeft > 0) return;
            var g = s.Grid;
            for (int i = 0; i < g.Count; i++)
            {
                if (spec.Street == null || !spec.Street[i]) continue;
                int x = i % g.Width, y = i / g.Width;
                g.Lower(x, y, 1);
                if (g.Get(i) == 0) Reveal(s, x, y, false);
            }
            CheckClearBonus(s);
            if (s.HeatersLeft <= 0) s.Changed();
        }

        static void TickBots(GameState s, float dt)
        {
            if (s.Bots.Count == 0) return;
            var g = s.Grid;
            for (int b = 0; b < s.Bots.Count; b++)
            {
                var bot = s.Bots[b];
                int bx = (int)Math.Floor(bot.X), by = (int)Math.Floor(bot.Y);
                if (g.Get(bx, by) > 0)
                {
                    bot.StepLeft -= dt;
                    if (bot.StepLeft > 0) continue;
                    bot.StepLeft = s.Rules.BotStepSeconds;
                    g.Lower(bx, by, 1);
                    if (g.Get(bx, by) == 0) { Reveal(s, bx, by, false); CheckClearBonus(s); }
                    continue;
                }
                if (!NearestSnow(g, bx, by, 24 + b * 4, b, out int tx, out int ty)) continue;
                float dx = tx + 0.5f - bot.X, dy = ty + 0.5f - bot.Y;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                float move = s.Rules.BotSpeed * dt;
                if (len <= move) { bot.X = tx + 0.5f; bot.Y = ty + 0.5f; }
                else { bot.X += dx / len * move; bot.Y += dy / len * move; }
            }
        }

        /// <summary>Sends up the player's snow drone (one per player in the air at a time).</summary>
        static bool LaunchDrone(GameState s, int id)
        {
            foreach (var d in s.Drones)
                if (d.Owner == id) return false;
            var p = s.Players[id];
            s.Drones.Add(new DroneState { Owner = id, X = p.X, Y = p.Y, Left = s.Rules.DroneSeconds, StepLeft = s.Rules.DroneStepSeconds });
            s.Changed();
            s.Emit(EventKind.DroneLaunched, id);
            return true;
        }

        /// <summary>Each drone clears the snow it hovers over when that is near its owner, else flies to the snow
        /// nearest its owner, else back to its owner. It lands when its time is up or its owner leaves.</summary>
        static void TickDrones(GameState s, float dt)
        {
            var g = s.Grid;
            float leash = s.Rules.DroneLeash;
            for (int i = s.Drones.Count - 1; i >= 0; i--)
            {
                var d = s.Drones[i];
                var owner = s.Players[d.Owner];
                d.Left -= dt;
                if (d.Left <= 0 || !owner.Active)
                {
                    s.Drones.RemoveAt(i);
                    s.Changed();
                    s.Emit(EventKind.DroneLaunched, d.Owner, 1);
                    continue;
                }
                int bx = (int)Math.Floor(d.X), by = (int)Math.Floor(d.Y);
                float ox = d.X - owner.X, oy = d.Y - owner.Y;
                if (ox * ox + oy * oy <= leash * leash && Check(g, bx, by, out _, out _))
                {
                    d.StepLeft -= dt;
                    if (d.StepLeft > 0) continue;
                    d.StepLeft = s.Rules.DroneStepSeconds;
                    g.Lower(bx, by, 1);
                    if (g.Get(bx, by) == 0) { Reveal(s, bx, by, false); CheckClearBonus(s); }
                    continue;
                }
                d.StepLeft = s.Rules.DroneStepSeconds;
                int cx = (int)Math.Floor(owner.X), cy = (int)Math.Floor(owner.Y);
                float gx = owner.X, gy = owner.Y;
                if (Check(g, cx, cy, out int tx, out int ty) || NearestSnow(g, cx, cy, (int)leash, d.Owner, out tx, out ty))
                {
                    gx = tx + 0.5f;
                    gy = ty + 0.5f;
                }
                float dx = gx - d.X, dy = gy - d.Y;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                float move = s.Rules.DroneSpeed * dt;
                if (len <= move) { d.X = gx; d.Y = gy; }
                else { d.X += dx / len * move; d.Y += dy / len * move; }
            }
            if (s.Drones.Count > 0) s.Changed(); // flying drones are sent every state tick, so friends see them move
        }

        static bool NearestSnow(SnowGrid g, int cx, int cy, int maxR, int bias, out int tx, out int ty)
        {
            for (int r = 1; r <= maxR; r++)
            {
                for (int k = -r; k <= r; k++)
                {
                    int a = bias % 2 == 0 ? k : -k;
                    if (Check(g, cx + a, cy - r, out tx, out ty)) return true;
                    if (Check(g, cx + a, cy + r, out tx, out ty)) return true;
                    if (Check(g, cx - r, cy + a, out tx, out ty)) return true;
                    if (Check(g, cx + r, cy + a, out tx, out ty)) return true;
                }
            }
            tx = ty = 0;
            return false;
        }

        static bool Check(SnowGrid g, int x, int y, out int tx, out int ty)
        {
            tx = x; ty = y;
            return g.IsInside(x, y) && !g.IsSolid(x, y) && g.Get(x, y) > 0;
        }
    }
}
