# Map legend

One pixel per tile; row 0 of the image is the top of the map (the importer flips it so y grows upward).

## ground.png

| Colour | Ground |
|---|---|
| `#63c74d` | grass |
| `#5a6988` | road |
| `#c0cbdc` | sidewalk |
| `#b86f50` | path |
| `#733e39` | dirt |
| `#e4a672` | plaza |
| `#3a4466` | factory |
| `#8b9bb4` | parking |

## snow.png

Grey level / 60 = starting depth (0-4).

## objects.png

| Colour | Object | Solid |
|---|---|---|
| `#e43b44` | house_red | yes |
| `#8b9bb4` | house_grey | yes |
| `#a22633` | shop_brick | yes |
| `#b86f50` | shop_brown | yes |
| `#3e8948` | tree | yes |
| `#63c74d` | bush | no |
| `#733e39` | fence | yes |
| `#0099db` | car | yes |
| `#fee761` | lamp | yes |
| `#262b44` | machine_block | yes |
| `#f77622` | crate | yes |
| `#124e89` | rack | yes |
| `#feae34` | barrier | yes |
| `#ff00ff` | device | no |
| `#ffff00` | key | no |
| `#ffffff` | van | no |
| `#00ffff` | gate | no |
| `#2ce8f5` | sprinkler | no |
| `#ff8000` | weather | no |
| `#00ff00` | start | no |
| `#9fe8ff` | ice_block | no (an ice block: blocks walking until broken) |

Ice blocks: an ice block tile holds no snow; players break it with a set number of hits (`GameConfig.iceBlockHits`). Districts imported before ice blocks existed take them with **Snow-Den > Update Ice Blocks From Maps (temporary)**, which changes only the ice block flags.

`preview.png` is a picture for reading the map only; the importer does not use it.
