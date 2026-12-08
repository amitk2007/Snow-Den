# Playtest timeline: run1

Video: `playtest.mp4` (20 fps from frames taken every 0.1 s, so 2x speed; 892 frames, 0:44.6 long). `video` is the time in the video, `real` the time in the game.

| video | real | what |
|---|---|---|
| 00:00.0 | 00:00.0 | Playtest bot: normal play in the Suburb, solo, real input (virtual keyboard and mouse). |
| 00:00.4 | 00:00.7 | N1 Main menu: click New game (solo)  —  |
| 00:01.1 | 00:02.2 |   event DistrictChanged a=0 b=0 c=0 at (0,0) |
| 00:02.7 | 00:05.6 | N1 Game started  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (3.6,29.1) |
| 00:02.7 | 00:05.6 |   >> PASS N1: new game in The Suburb, bank $0, tool Dustpan |
| 00:02.7 | 00:05.6 |   colliders: 15 tiles have a collider; 7 of them are not solid in the snow grid; 4 of those have snow: (7,46)d2 (8,46)d3 (9,46)d3 (10,46)d2 |
| 00:02.7 | 00:05.6 |   >> PASS M4/B6: The Suburb: every snowy tile has a free tile next to it to dig from |
| 00:03.7 | 00:07.6 | N2 Walk around the cleared start pad  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (3.6,29.1) |
| 00:04.8 | 00:09.8 |   >> PASS N2: walked with D from x 3.60 to 6.73 |
| 00:04.8 | 00:09.8 | N3 Walk into the deep snow at the pad's edge (should stop)  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.7,26.3) |
| 00:05.8 | 00:11.8 |   >> PASS N3: stopped at tile (6,26) depth 0; next tile depth 2 |
| 00:05.8 | 00:11.8 | M10 Aim right at the centre of the player's own tile and dig  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.7,26.3) |
| 00:06.1 | 00:12.4 |   >> FAIL M10: shown facing (1,0) → expected (7,26); tiles changed: (6,25) |
| 00:06.1 | 00:12.4 | N4 Dig out the valuables around the start pad with the dustpan  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.7,26.3) |
| 00:06.1 | 00:12.4 | N5 Dig to the Coin at (4,25)  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.7,26.3) |
| 00:06.6 | 00:13.5 |   event LootPicked a=0 b=3 c=0 at (4.5,25.5) |
| 00:06.7 | 00:13.6 |   toast: "Coin: +$3 (in your pocket)" |
| 00:06.9 | 00:14.0 |   >> PASS N5: Coin taken, pocket $0 → $3 |
| 00:06.9 | 00:14.0 | N5 Dig to the Banknote at (7,28)  — bank $0 pocket $3 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (4.6,25.6) |
| 00:07.8 | 00:15.8 |   event LootPicked a=0 b=10 c=1 at (7.5,28.5) |
| 00:07.8 | 00:15.8 |   toast: "Banknote: +$10 (in your pocket)" |
| 00:08.0 | 00:16.3 |   >> PASS N5: Banknote taken, pocket $3 → $13 |
| 00:08.0 | 00:16.3 | N5 Dig to the Coin at (4,30)  — bank $0 pocket $13 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (7.4,28.4) |
| 00:08.8 | 00:17.9 |   event LootPicked a=0 b=3 c=0 at (4.5,30.5) |
| 00:08.8 | 00:18.0 |   toast: "Coin: +$3 (in your pocket)" |
| 00:09.1 | 00:18.4 |   >> PASS N5: Coin taken, pocket $13 → $16 |
| 00:09.1 | 00:18.4 | N5 Dig to the Coin at (1,28)  — bank $0 pocket $16 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (4.5,30.4) |
| 00:09.9 | 00:20.0 |   event LootPicked a=0 b=3 c=0 at (1.5,28.5) |
| 00:09.9 | 00:20.0 |   toast: "Coin: +$3 (in your pocket)" |
| 00:10.5 | 00:21.2 |   STUCK walking from (2.20,28.56) to tile (1,28) depth 0 |
| 00:10.5 | 00:21.2 |   >> NOTE STUCK: could not walk into tile (1,28) (depth 0, not solid in the grid) from (2.20,28.56); treated as blocked |
| 00:10.5 | 00:21.2 |   no path to valuable |
| 00:10.6 | 00:21.5 |   >> PASS N5: Coin taken, pocket $16 → $19 |
| 00:10.6 | 00:21.5 | N6 Walk to the $ and press E  — bank $0 pocket $19 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (2.2,28.6) |
| 00:10.6 | 00:21.5 |   event Banked a=0 b=19 c=0 at (0,0) |
| 00:10.6 | 00:21.5 |   toast: "You banked $19 for the crew" |
| 00:10.9 | 00:22.0 |   >> PASS N6: banked $19: bank $0 → $19 |
| 00:10.9 | 00:22.0 | E1 Press E at the $ again with an empty pocket  — bank $19 pocket $0 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (2.2,28.6) |
| 00:10.9 | 00:22.1 |   toast: "Your pocket is empty. Pick up coins and valuables in the snow." |
| 00:11.3 | 00:22.8 |   >> PASS E1: no change; a toast should say the pocket is empty (see toast lines) |
| 00:11.3 | 00:22.8 | E2 Open the SHOP with too little money  — bank $19 pocket $0 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (2.2,28.6) |
| 00:12.4 | 00:25.0 |   >> PASS E2: shovel button greyed with $19 |
| 00:12.4 | 00:25.0 |   >> PASS E2: forced buy of the snowblower refused, money unchanged |
| 00:12.4 | 00:25.0 | E10 Hold the mouse button on the snow while the shop is open  — bank $19 pocket $0 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (5.4,28.6) |
| 00:13.1 | 00:26.5 |   >> PASS E10: no snow dug behind the open shop |
| 00:13.1 | 00:26.5 | M9 Close the shop with Esc  — bank $19 pocket $0 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (5.4,28.6) |
| 00:13.4 | 00:27.1 |   >> PASS M9: Esc closed the shop; gameplay not blocked |
| 00:13.4 | 00:27.1 | E9 Dig against a solid tile (house / map edge)  — bank $19 pocket $0 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (5.4,28.6) |
| 00:14.4 | 00:29.0 |   >> PASS E9: dug at solid tile (3,30) from (4,30): nothing changed |
| 00:14.4 | 00:29.0 |   >> PASS E9: 0 errors in the console while digging at walls |
| 00:14.4 | 00:29.0 | N8 Dig towards the nearest device (Phone at (16,26)), picking up valuables near the way  — bank $19 pocket $0 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (4.5,30.5) |
| 00:14.4 | 00:29.0 | N5 Valuable near the way: Wallet at (10,30)  — bank $19 pocket $0 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (4.5,30.5) |
| 00:16.4 | 00:33.1 |   event LootPicked a=0 b=40 c=2 at (10.5,30.5) |
| 00:16.4 | 00:33.1 |   toast: "Wallet: +$40 (in your pocket)" |
| 00:16.7 | 00:33.6 | N5 Valuable near the way: Coin at (12,31)  — bank $19 pocket $40 data 0 cleared 0.3% keys 0/2 tool Dustpan carry 0 at (10.4,30.4) |
| 00:17.4 | 00:35.0 |   event LootPicked a=0 b=3 c=0 at (12.5,31.5) |
| 00:17.4 | 00:35.1 |   toast: "Coin: +$3 (in your pocket)" |
| 00:17.6 | 00:35.5 | N5 Valuable near the way: Wallet at (13,33)  — bank $19 pocket $43 data 0 cleared 0.3% keys 0/2 tool Dustpan carry 0 at (12.5,31.4) |
| 00:18.8 | 00:37.9 |   event LootPicked a=0 b=40 c=2 at (13.5,33.5) |
| 00:18.8 | 00:38.0 |   toast: "Wallet: +$40 (in your pocket)" |
| 00:20.0 | 00:40.3 |   STUCK walking from (13.86,31.54) to tile (14,31) depth 1 |
| 00:20.0 | 00:40.3 |   >> NOTE STUCK: could not walk into tile (14,31) (depth 1, not solid in the grid) from (13.86,31.54); treated as blocked |
| 00:20.7 | 00:41.7 |   STUCK walking from (13.16,31.54) to tile (12,31) depth 0 |
| 00:20.7 | 00:41.7 |   >> NOTE STUCK: could not walk into tile (12,31) (depth 0, not solid in the grid) from (13.16,31.54); treated as blocked |
| 00:22.3 | 00:44.8 |   STUCK walking from (15.88,31.52) to tile (16,31) depth 1 |
| 00:22.3 | 00:44.8 |   >> NOTE STUCK: could not walk into tile (16,31) (depth 1, not solid in the grid) from (15.88,31.52); treated as blocked |
| 00:24.5 | 00:49.2 |   event DeviceFound a=1005 b=0 c=0 at (16.5,26.5) |
| 00:24.5 | 00:49.2 |   toast: "Found: Phone" |
| 00:24.7 | 00:49.7 |   >> PASS N8: device shows after its tile is clear (status Loose) |
| 00:24.7 | 00:49.7 | N9 Press E next to the device  — bank $19 pocket $83 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 0 at (17.5,26.6) |
| 00:24.7 | 00:49.7 |   event DevicePicked a=1005 b=0 c=0 at (0,0) |
| 00:24.9 | 00:50.1 |   >> PASS N9: carrying it (Carried) |
| 00:24.9 | 00:50.1 | E6 Drop it with Q and pick it up again with E  — bank $19 pocket $83 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 1 at (17.5,26.6) |
| 00:24.9 | 00:50.1 |   event DeviceDropped a=1005 b=0 c=0 at (0,0) |
| 00:25.1 | 00:50.6 |   event DevicePicked a=1005 b=0 c=0 at (0,0) |
| 00:25.4 | 00:51.0 |   >> PASS E6: dropped (loose=True), picked up again (Carried) |
| 00:25.4 | 00:51.0 | N10 Carry it to the van and press E  — bank $19 pocket $83 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 1 at (17.5,26.6) |
| 00:28.7 | 00:57.7 |   STUCK walking from (11.17,30.52) to tile (10,30) depth 0 |
| 00:28.7 | 00:57.7 |   >> NOTE STUCK: could not walk into tile (10,30) (depth 0, not solid in the grid) from (11.17,30.52); treated as blocked |
| 00:29.7 | 00:59.7 |   STUCK walking from (10.20,29.54) to tile (9,29) depth 1 |
| 00:29.7 | 00:59.7 |   >> NOTE STUCK: could not walk into tile (9,29) (depth 1, not solid in the grid) from (10.20,29.54); treated as blocked |
| 00:31.1 | 01:02.4 |   event CrackStarted a=1005 b=0 c=0 at (0,0) |
| 00:31.3 | 01:02.9 |   >> PASS N10: handed in, status Cracking |
| 00:31.3 | 01:02.9 | E7 Press E at the van with empty hands  — bank $19 pocket $83 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 0 at (6.5,28.5) |
| 00:32.1 | 01:04.5 |   >> PASS E7: the van screen opened |
| 00:32.4 | 01:05.0 | N14 While the phone cracks: clear all the snow around the van, bank and shop  — bank $19 pocket $83 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 0 at (6.5,28.5) |
| 00:41.1 | 01:22.4 |   event Cracked a=1005 b=30 c=3 at (0,0) |
| 00:41.1 | 01:22.4 |   event FileUnlocked a=5 b=0 c=0 at (0,0) |
| 00:41.1 | 01:22.5 |   toast: "Cracked: +30 cash  +3 data" |
| 00:41.1 | 01:22.5 |   toast: "New file: group_chat.txt (read it in the van)" |
