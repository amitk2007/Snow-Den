# Playtest timeline: run2

Video: `playtest.mp4` (20 fps from frames taken every 0.1 s, so 2x speed; 2772 frames, 2:18.6 long). `video` is the time in the video, `real` the time in the game.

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
| 00:04.8 | 00:09.8 |   >> PASS N2: walked with D from x 3.60 to 6.69 |
| 00:04.8 | 00:09.8 | N3 Walk into the deep snow at the pad's edge (should stop)  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.7,26.3) |
| 00:05.8 | 00:11.8 |   >> PASS N3: stopped at tile (6,26) depth 0; next tile depth 2 |
| 00:05.8 | 00:11.8 | M10 Aim right at the centre of the player's own tile and dig  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.7,26.3) |
| 00:06.1 | 00:12.4 |   >> FAIL M10: shown facing (1,0) → expected (7,26); tiles changed: (6,25) |
| 00:06.1 | 00:12.4 | N4 Dig out the valuables around the start pad with the dustpan  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.7,26.3) |
| 00:06.1 | 00:12.4 | N5 Dig to the Coin at (4,25)  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.7,26.3) |
| 00:06.6 | 00:13.5 |   event LootPicked a=0 b=3 c=0 at (4.5,25.5) |
| 00:06.7 | 00:13.6 |   toast: "Coin: +$3 (in your pocket)" |
| 00:06.9 | 00:14.0 |   >> PASS N5: Coin taken, pocket $0 → $3 |
| 00:06.9 | 00:14.0 | N5 Dig to the Coin at (3,21)  — bank $0 pocket $3 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (4.5,25.4) |
| 00:09.0 | 00:18.2 |   event LootPicked a=0 b=3 c=0 at (3.5,21.5) |
| 00:09.0 | 00:18.2 |   toast: "Coin: +$3 (in your pocket)" |
| 00:09.2 | 00:18.7 |   >> PASS N5: Coin taken, pocket $3 → $6 |
| 00:09.2 | 00:18.7 | N6 Walk to the $ and press E  — bank $0 pocket $6 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (3.5,21.4) |
| 00:10.6 | 00:21.4 |   event Banked a=0 b=6 c=0 at (0,0) |
| 00:10.6 | 00:21.5 |   toast: "You banked $6 for the crew" |
| 00:10.8 | 00:22.0 |   >> PASS N6: banked $6: bank $0 → $6 |
| 00:10.8 | 00:22.0 | E1 Press E at the $ again with an empty pocket  — bank $6 pocket $0 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (2.5,28.3) |
| 00:10.9 | 00:22.0 |   toast: "Your pocket is empty. Pick up coins and valuables in the snow." |
| 00:11.3 | 00:22.8 |   >> PASS E1: no change; a toast should say the pocket is empty (see toast lines) |
| 00:11.3 | 00:22.8 | E2 Open the SHOP with too little money  — bank $6 pocket $0 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (2.5,28.3) |
| 00:12.3 | 00:24.8 |   >> FAIL E2: shovel button not found with $6 |
| 00:12.3 | 00:24.8 |   >> PASS E2: forced buy of the snowblower refused, money unchanged |
| 00:12.3 | 00:24.8 | E10 Hold the mouse button on the snow while the shop is open  — bank $6 pocket $0 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (5.5,28.3) |
| 00:13.0 | 00:26.3 |   >> PASS E10: no snow dug behind the open shop |
| 00:13.0 | 00:26.3 | M9 Close the shop with Esc  — bank $6 pocket $0 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (5.5,28.3) |
| 00:13.3 | 00:26.9 |   >> PASS M9: Esc closed the shop; gameplay not blocked |
| 00:13.3 | 00:26.9 | E9 Dig against a solid tile (house / map edge)  — bank $6 pocket $0 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (5.5,28.3) |
| 00:14.3 | 00:28.9 |   >> PASS E9: dug at solid tile (3,30) from (3,29): nothing changed |
| 00:14.3 | 00:28.9 |   >> PASS E9: 0 errors in the console while digging at walls |
| 00:14.3 | 00:28.9 | N8 Dig towards the nearest device (Phone at (16,26)), picking up valuables near the way  — bank $6 pocket $0 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (3.6,29.3) |
| 00:14.3 | 00:28.9 | N5 Valuable near the way: Coin at (4,30)  — bank $6 pocket $0 data 0 cleared 0.1% keys 0/2 tool Dustpan carry 0 at (3.6,29.3) |
| 00:14.7 | 00:29.7 |   event LootPicked a=0 b=3 c=0 at (4.5,30.5) |
| 00:14.7 | 00:29.7 |   toast: "Coin: +$3 (in your pocket)" |
| 00:14.9 | 00:30.1 | N5 Valuable near the way: Banknote at (7,28)  — bank $6 pocket $3 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (4.4,30.3) |
| 00:15.7 | 00:31.7 |   event LootPicked a=0 b=10 c=1 at (7.5,28.5) |
| 00:15.7 | 00:31.7 |   toast: "Banknote: +$10 (in your pocket)" |
| 00:16.0 | 00:32.2 | N5 Valuable near the way: Wallet at (10,30)  — bank $6 pocket $13 data 0 cleared 0.2% keys 0/2 tool Dustpan carry 0 at (7.5,28.4) |
| 00:17.6 | 00:35.5 |   event LootPicked a=0 b=40 c=2 at (10.5,30.5) |
| 00:17.6 | 00:35.5 |   toast: "Wallet: +$40 (in your pocket)" |
| 00:17.8 | 00:35.9 | N5 Valuable near the way: Coin at (12,31)  — bank $6 pocket $53 data 0 cleared 0.3% keys 0/2 tool Dustpan carry 0 at (10.4,30.3) |
| 00:18.6 | 00:37.4 |   event LootPicked a=0 b=3 c=0 at (12.5,31.5) |
| 00:18.6 | 00:37.5 |   toast: "Coin: +$3 (in your pocket)" |
| 00:18.8 | 00:37.9 | N5 Valuable near the way: Wallet at (13,33)  — bank $6 pocket $56 data 0 cleared 0.3% keys 0/2 tool Dustpan carry 0 at (12.5,31.3) |
| 00:20.0 | 00:40.3 |   event LootPicked a=0 b=40 c=2 at (13.5,33.5) |
| 00:20.0 | 00:40.3 |   toast: "Wallet: +$40 (in your pocket)" |
| 00:22.3 | 00:45.0 |   event DeviceFound a=1005 b=0 c=0 at (16.5,26.5) |
| 00:22.4 | 00:45.0 |   toast: "Found: Phone" |
| 00:22.6 | 00:45.5 |   >> PASS N8: device shows after its tile is clear (status Loose) |
| 00:22.6 | 00:45.5 | N9 Press E next to the device  — bank $6 pocket $96 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 0 at (16.4,27.4) |
| 00:22.6 | 00:45.5 |   event DevicePicked a=1005 b=0 c=0 at (0,0) |
| 00:22.8 | 00:45.9 |   >> PASS N9: carrying it (Carried) |
| 00:22.8 | 00:45.9 | E6 Drop it with Q and pick it up again with E  — bank $6 pocket $96 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 1 at (16.4,27.4) |
| 00:22.8 | 00:45.9 |   event DeviceDropped a=1005 b=0 c=0 at (0,0) |
| 00:23.0 | 00:46.3 |   event DevicePicked a=1005 b=0 c=0 at (0,0) |
| 00:23.2 | 00:46.7 |   >> PASS E6: dropped (loose=True), picked up again (Carried) |
| 00:23.2 | 00:46.7 | N10 Carry it to the van and press E  — bank $6 pocket $96 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 1 at (16.4,27.4) |
| 00:25.7 | 00:51.6 |   event CrackStarted a=1005 b=0 c=0 at (0,0) |
| 00:25.9 | 00:52.2 |   >> PASS N10: handed in, status Cracking |
| 00:25.9 | 00:52.2 | E7 Press E at the van with empty hands  — bank $6 pocket $96 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 0 at (6.6,28.4) |
| 00:26.7 | 00:53.7 |   >> PASS E7: the van screen opened |
| 00:27.0 | 00:54.2 | N14 While the phone cracks: clear all the snow around the van, bank and shop  — bank $6 pocket $96 data 0 cleared 0.4% keys 0/2 tool Dustpan carry 0 at (6.6,28.4) |
| 00:35.7 | 01:11.6 |   event Cracked a=1005 b=30 c=3 at (0,0) |
| 00:35.7 | 01:11.6 |   event FileUnlocked a=5 b=0 c=0 at (0,0) |
| 00:35.7 | 01:11.7 |   toast: "Cracked: +30 cash  +3 data" |
| 00:35.7 | 01:11.7 |   toast: "New file: group_chat.txt (read it in the van)" |
| 00:35.8 | 01:11.9 |   event LootPicked a=0 b=3 c=0 at (1.5,28.5) |
| 00:35.9 | 01:12.0 |   toast: "Coin: +$3 (in your pocket)" |
| 00:52.6 | 01:45.4 |   >> PASS N14: area (1,24)-(8,31) cleared: 0 snowy tiles left; district 2.2% cleared |
| 00:52.6 | 01:45.4 | N10 Cracking finished? status Cracked  — bank $36 pocket $99 data 3 cleared 2.2% keys 0/2 tool Dustpan carry 0 at (7.4,24.4) |
| 00:52.6 | 01:45.4 |   >> PASS N10: cracked in about 53 s (cracking time 20 s); bank $6 → $36, data 0 → 3 |
| 00:52.6 | 01:45.4 | N11 Open the van, Files tab, read the new file  — bank $36 pocket $99 data 3 cleared 2.2% keys 0/2 tool Dustpan carry 0 at (7.4,24.4) |
| 00:55.8 | 01:51.9 |   >> PASS N11: the file opened from the Files tab |
| 00:56.1 | 01:52.4 | N7 Collect valuables until the shovel ($120) is affordable  — bank $36 pocket $99 data 3 cleared 2.2% keys 0/2 tool Dustpan carry 0 at (4.6,26.3) |
| 00:56.1 | 01:52.4 | E3 Go to the SHOP and buy the shovel (pocket first, then bank)  — bank $36 pocket $99 data 3 cleared 2.2% keys 0/2 tool Dustpan carry 0 at (4.6,26.3) |
| 00:57.2 | 01:54.7 |   event Bought a=2 b=0 c=0 at (0,0) |
| 00:57.3 | 01:54.8 |   toast: "Bought: Shovel" |
| 00:57.8 | 01:55.8 |   >> PASS N7: shovel owned=True |
| 00:57.8 | 01:55.8 |   >> PASS E3: paid $99 from the pocket and $21 from the bank (pocket $99 → $0, bank $36 → $15) |
| 00:57.8 | 01:55.8 |   >> PASS E4: buying the shovel again does nothing |
| 00:58.1 | 01:56.4 | M8 After buying: which tool is in the hand?  — bank $15 pocket $0 data 3 cleared 2.2% keys 0/2 tool Dustpan carry 0 at (6.5,28.3) |
| 00:58.1 | 01:56.4 |   >> NOTE M8: after buying, the tool in hand is Dustpan (the shovel is not picked automatically) |
| 00:58.5 | 01:57.2 |   >> PASS M8: key 2 selects Dustpan, key 3 selects Shovel |
| 00:58.5 | 01:57.2 | N8 Dig out the tablet at (31,27) with the shovel  — bank $15 pocket $0 data 3 cleared 2.2% keys 0/2 tool Shovel carry 0 at (6.5,28.3) |
| 01:04.6 | 02:09.5 |   event DeviceFound a=1006 b=0 c=0 at (31.5,27.5) |
| 01:04.6 | 02:09.5 | M1 Leave the tablet on the ground (a normal player may forget it)  — bank $15 pocket $0 data 3 cleared 2.8% keys 0/2 tool Shovel carry 0 at (31.5,26.4) |
| 01:04.6 | 02:09.5 | N8 Dig on to the first key device (USB stick at (42,11))  — bank $15 pocket $0 data 3 cleared 2.8% keys 0/2 tool Shovel carry 0 at (31.5,26.4) |
| 01:04.7 | 02:09.6 |   toast: "Found: Tablet" |
| 01:08.3 | 02:16.8 |   event LootPicked a=0 b=3 c=0 at (35.5,14.5) |
| 01:08.3 | 02:16.8 |   toast: "Coin: +$3 (in your pocket)" |
| 01:10.4 | 02:21.6 |   event DeviceFound a=1001 b=0 c=0 at (42.5,11.5) |
| 01:10.4 | 02:21.6 |   event DevicePicked a=1001 b=0 c=0 at (0,0) |
| 01:10.4 | 02:21.6 |   toast: "Found: USB stick (it has a password fragment!)" |
| 01:10.6 | 02:22.0 |   >> PASS N9: key 1 carried (Carried) |
| 01:10.6 | 02:22.0 | N8 Carry it on to the second key device (phone at (45,4)) and dig it out  — bank $15 pocket $3 data 3 cleared 3.8% keys 0/2 tool Shovel carry 1 at (41.4,11.3) |
| 01:12.2 | 02:25.1 |   event LootPicked a=0 b=3 c=0 at (43.5,5.5) |
| 01:12.2 | 02:25.2 |   toast: "Coin: +$3 (in your pocket)" |
| 01:12.8 | 02:26.4 |   event DeviceFound a=1000 b=0 c=0 at (45.5,4.5) |
| 01:12.8 | 02:26.4 | E5 Press E at the second key device while carrying the first  — bank $15 pocket $6 data 3 cleared 4.3% keys 0/2 tool Shovel carry 1 at (44.4,4.4) |
| 01:12.9 | 02:26.5 |   toast: "Found: Phone (it has a password fragment!)" |
| 01:13.0 | 02:26.8 |   >> PASS E5: hands full: key 2 stays Loose, still carrying key 1 |
| 01:13.0 | 02:26.8 | N10 Take key 1 to the van, come back for key 2  — bank $15 pocket $6 data 3 cleared 4.3% keys 0/2 tool Shovel carry 1 at (44.4,4.4) |
| 01:23.6 | 02:47.9 |   event CrackStarted a=1001 b=0 c=0 at (0,0) |
| 01:23.8 | 02:48.3 |   >> PASS N10: key 1 handed in (Cracking) |
| 01:31.6 | 03:03.9 |   event Cracked a=1001 b=6 c=8 at (0,0) |
| 01:31.6 | 03:03.9 |   event FileUnlocked a=1 b=0 c=0 at (0,0) |
| 01:31.6 | 03:03.9 |   toast: "Cracked: +6 cash  +8 data  · password fragment!" |
| 01:31.6 | 03:03.9 |   toast: "New file: texts_from_dad.txt (read it in the van)" |
| 01:34.4 | 03:09.5 |   event DevicePicked a=1000 b=0 c=0 at (0,0) |
| 01:44.2 | 03:29.2 |   event CrackStarted a=1000 b=0 c=0 at (0,0) |
| 01:44.4 | 03:29.6 |   >> PASS N10: key 2 handed in (Cracking) |
| 01:44.4 | 03:29.6 | E8 Dig to the gate while the keys crack; press E there  — bank $21 pocket $6 data 11 cleared 4.3% keys 1/2 tool Shovel carry 0 at (6.6,28.4) |
| 01:48.5 | 03:37.8 |   toast: "Locked. Password fragments: 1/2" |
| 01:48.9 | 03:38.6 |   >> PASS E8: locked gate: still in the Suburb, keys 1/2 (see toast) |
| 01:54.2 | 03:49.2 |   event Cracked a=1000 b=30 c=3 at (0,0) |
| 01:54.2 | 03:49.2 |   event FileUnlocked a=0 b=0 c=0 at (0,0) |
| 01:54.2 | 03:49.2 |   event GateOpened a=0 b=0 c=0 at (0,0) |
| 01:54.3 | 03:49.3 |   toast: "Cracked: +30 cash  +3 data  · password fragment!" |
| 01:54.3 | 03:49.3 |   toast: "New file: sticky_note.txt (read it in the van)" |
| 01:54.4 | 03:49.6 |   >> PASS N12: gate open with keys 2/2 |
| 01:54.4 | 03:49.6 | M2 Dig out the USB stick at (28,18) and carry it through the gate  — bank $51 pocket $6 data 14 cleared 5.2% keys 2/2 tool Shovel carry 0 at (7.4,45.3) |
| 02:03.9 | 04:08.6 |   event DeviceFound a=1004 b=0 c=0 at (28.5,18.5) |
| 02:03.9 | 04:08.7 |   event DevicePicked a=1004 b=0 c=0 at (0,0) |
| 02:03.9 | 04:08.7 |   toast: "Found: USB stick" |
| 02:13.8 | 04:28.4 | N13 Press E at the open gate (the tablet is still Loose in the Suburb)  — bank $51 pocket $6 data 14 cleared 5.4% keys 2/2 tool Shovel carry 1 at (7.4,45.3) |
| 02:13.8 | 04:28.4 |   event DistrictChanged a=1 b=0 c=0 at (0,0) |
| 02:13.8 | 04:28.4 |   event CrackStarted a=1004 b=0 c=0 at (0,0) |
| 02:15.9 | 04:32.6 |   >> PASS N13: now in Main Street |
| 02:15.9 | 04:32.6 |   >> FAIL M1/B1: the tablet found in the Suburb (Loose) is gone after travelling: its cash and data are lost, with no warning |
| 02:15.9 | 04:32.6 |   >> PASS M2: the carried USB stick went into the van queue (Cracking) |
| 02:15.9 | 04:32.6 |   colliders: 15 tiles have a collider; 7 of them are not solid in the snow grid; 4 of those have snow: (7,46)d2 (8,46)d3 (9,46)d3 (10,46)d3 |
| 02:15.9 | 04:32.6 |   >> PASS M4/B6: Main Street: every snowy tile has a free tile next to it to dig from |
| 02:15.9 | 04:32.6 |   >> FAIL M3/B5: Main Street start tile (7,45) depth 2 |
| 02:17.9 | 04:36.6 | Run finished. |
