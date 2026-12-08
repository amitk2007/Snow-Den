# Playtest timeline: run5-edges

Video: `playtest.mp4` (20 fps from frames taken every 0.1 s, so 2x speed; 711 frames, 0:35.5 long). `video` is the time in the video, `real` the time in the game.

| video | real | what |
|---|---|---|
| 00:00.0 | 00:00.0 | Playtest bot: edge cases and likely mistakes, solo, real input. Test money is added where a case needs a tool. |
| 00:01.4 | 00:03.0 | SETUP Main menu: New game (solo)  —  |
| 00:01.4 | 00:03.1 |   event DistrictChanged a=0 b=0 c=0 at (0,0) |
| 00:03.0 | 00:06.5 |   colliders: 15 tiles have a collider; 7 of them are not solid in the snow grid; 4 of those have snow: (7,46)d2 (8,46)d3 (9,46)d3 (10,46)d2 |
| 00:03.0 | 00:06.5 |   >> PASS M4/B6: The Suburb: every snowy tile has a free tile next to it to dig from |
| 00:03.0 | 00:06.5 | B7 Dig a one-tile corridor east of the start pad (row 27, x 7-10), deep snow above and below  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (3.6,29.1) |
| 00:04.9 | 00:10.4 |   corridor: row 28 depths 2332, row 26 depths 2332 |
| 00:05.8 | 00:12.1 | B7 Stand at y = 27.54 (tile 27 + 0.54) and hold D for 2.5 s  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.6,27.5) |
| 00:07.2 | 00:14.9 |   >> FAIL B7: from y 27.54: stopped at x 6.83 after starting at 6.59, on clear ground, in a one-tile corridor under deep snow |
| 00:07.2 | 00:15.0 | B7 Stand at y = 27.54 (tile 27 + 0.54) and hold D for 2.5 s  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.6,27.5) |
| 00:08.6 | 00:17.8 |   >> FAIL B7: from y 27.54: stopped at x 6.84 after starting at 6.59, on clear ground, in a one-tile corridor under deep snow |
| 00:08.6 | 00:17.8 | B7 Stand at y = 27.38 (tile 27 + 0.38) and hold D for 2.5 s  — bank $0 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.6,27.4) |
| 00:10.0 | 00:20.6 |   >> PASS B7: from y 27.38: walked the whole corridor |
| 00:10.7 | 00:21.9 | SETUP Test money: +$6000 in the bank (only for these cases)  — bank $6000 pocket $0 data 0 cleared 0.0% keys 0/2 tool Dustpan carry 0 at (6.6,27.4) |
| 00:11.3 | 00:23.3 |   event Bought a=2 b=0 c=0 at (0,0) |
| 00:11.4 | 00:23.3 |   toast: "Bought: Shovel" |
| 00:11.6 | 00:23.7 |   Shovel: owned True |
| 00:11.6 | 00:23.8 |   event Bought a=4 b=0 c=0 at (0,0) |
| 00:11.6 | 00:23.8 |   toast: "Bought: Snowblower" |
| 00:11.8 | 00:24.2 |   Snowblower: owned True |
| 00:11.9 | 00:24.3 |   event Bought a=7 b=0 c=0 at (0,0) |
| 00:11.9 | 00:24.3 |   toast: "Bought: Flamethrower" |
| 00:12.1 | 00:24.7 |   Flamethrower: owned True |
| 00:12.1 | 00:24.7 |   >> PASS SETUP: shovel True, snowblower True, flamethrower True bought in the shop |
| 00:12.3 | 00:25.2 |   >> NOTE M8: after buying, the tool in hand is still Dustpan |
| 00:12.5 | 00:25.6 | E11 Dig out the phone at (16,26) with the shovel and pick it up  — bank $1080 pocket $0 data 0 cleared 0.0% keys 0/2 tool Shovel carry 0 at (6.6,28.2) |
| 00:14.6 | 00:29.8 |   event DeviceFound a=1005 b=0 c=0 at (16.5,26.5) |
| 00:14.6 | 00:29.8 |   event DevicePicked a=1005 b=0 c=0 at (0,0) |
| 00:14.6 | 00:29.8 |   toast: "Found: Phone" |
| 00:14.7 | 00:30.1 | E11 Switch to the snowblower (two-handed) and hold the mouse button on snow  — bank $1080 pocket $0 data 0 cleared 0.4% keys 0/2 tool Shovel carry 1 at (15.4,26.4) |
| 00:15.8 | 00:32.2 |   >> PASS E11: the snowblower does not dig while carrying (snow changed: False) |
| 00:15.8 | 00:32.2 |   >> FAIL B3: nothing tells the player why the snowblower does nothing (no toast, no sound) |
| 00:15.8 | 00:32.2 | E12 Drop the phone on cleared ground, then blow snow onto it from 5 tiles away  — bank $1080 pocket $0 data 0 cleared 0.4% keys 0/2 tool Snowblower carry 1 at (15.4,26.4) |
| 00:16.0 | 00:32.5 |   event DeviceDropped a=1005 b=0 c=0 at (0,0) |
| 00:16.1 | 00:32.8 |   phone at (15,26) Loose; blow from (20,26) at snow (19,26) depth 3 |
| 00:18.0 | 00:36.5 |   >> PASS E12: blown snow landed on the phone's tile (depth 0 → 2); the phone is Buried |
| 00:19.0 | 00:38.5 |   event DeviceFound a=1005 b=0 c=0 at (15,26.1) |
| 00:19.0 | 00:38.6 |   toast: "Found: Phone" |
| 00:19.1 | 00:38.8 |   >> PASS E12: after digging it out again the phone is Loose |
| 00:19.1 | 00:38.8 | E13 A second (still) player stands where the blower's snow lands  — bank $1080 pocket $0 data 0 cleared 0.6% keys 0/2 tool Shovel carry 0 at (16.6,26.4) |
| 00:19.5 | 00:39.7 |   (put 2 snow on the hit tile so there is snow to throw) |
| 00:19.6 | 00:39.7 |   event Buried a=1 b=0 c=0 at (0,0) |
| 00:19.8 | 00:40.2 |   >> PASS E13: friend buried: stuck 1.5 s, landing tile depth 4 |
| 00:21.0 | 00:42.7 |   >> FAIL E13: after 2 s the friend is free and can walk out of the snow that landed on them |
| 00:21.0 | 00:42.7 | E14 Ice blocks: count shovel hits to break one, then the flamethrower and the snowblower  — bank $1080 pocket $0 data 0 cleared 0.7% keys 0/2 tool Snowblower carry 0 at (16.6,26.4) |
| 00:21.0 | 00:42.7 |   9 ice blocks in The Suburb |
| 00:24.2 | 00:49.0 |   >> FAIL E14: block at (20,20) with 6 hit points broke after 5 shovel hits |
| 00:24.8 | 00:50.2 |   >> PASS E14: snowblower on the block at (21,20): 6 → 6 hit points (should not change) |
| 00:25.3 | 00:51.1 |   >> PASS E14: flamethrower on the block at (21,20): 6 → 0 hit points (should melt at once) |
| 00:25.3 | 00:51.1 | M11 Buy the sled; how many devices can be carried?  — bank $1080 pocket $0 data 0 cleared 1.5% keys 0/2 tool Flamethrower carry 0 at (20.4,20.4) |
| 00:29.7 | 00:59.9 |   event Bought a=3 b=0 c=0 at (0,0) |
| 00:29.7 | 01:00.0 |   toast: "Bought: Sled" |
| 00:29.9 | 01:00.4 |   Sled: owned True |
| 00:30.1 | 01:00.8 |   >> FAIL M11/B2: sled owned True: carry capacity 5 (hands 1 + sled 4); the plan and the shop say the sled carries 4 |
| 00:30.1 | 01:00.8 | M7 Carry the phone to the van while another found device lies next to the van, press E  — bank $840 pocket $0 data 0 cleared 1.5% keys 0/2 tool Flamethrower carry 0 at (6.6,28.3) |
| 00:31.8 | 01:04.2 |   event DevicePicked a=1005 b=0 c=0 at (0,0) |
| 00:33.6 | 01:07.7 |   event CrackStarted a=1005 b=0 c=0 at (0,0) |
| 00:33.8 | 01:08.2 |   >> PASS M7: E at the van with a device in hand hands it in (Cracking) rather than opening the van screen |
| 00:34.8 | 01:10.2 | Run finished. |
