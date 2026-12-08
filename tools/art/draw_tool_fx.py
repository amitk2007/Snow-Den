"""Draws the tool effect strips in Assets/Art/Made/FX (16 px frames, 32 px for the radar).
Run: python tools/art/draw_tool_fx.py   (needs Pillow). Palette: Kenney Tiny Town, outline #3f2631."""
import math, os, random
from PIL import Image, ImageDraw

OUT = os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "Art", "Made", "FX")
OL = (63, 38, 49, 255)

def strip(n, size=16):
    return Image.new("RGBA", (n * size, size), (0, 0, 0, 0))

def px(img, x, y, c):
    if 0 <= x < img.width and 0 <= y < img.height:
        img.putpixel((int(x), int(y)), c)

def disc(img, ox, cx, cy, r, c, size=16):
    for y in range(size):
        for x in range(size):
            if (x + 0.5 - cx) ** 2 + (y + 0.5 - cy) ** 2 <= r * r:
                px(img, ox + x, y, c)

def outline(img, ox, size=16):
    """Dark outline round every opaque pixel of one frame."""
    src = img.copy()
    for y in range(size):
        for x in range(size):
            if src.getpixel((ox + x, y))[3] > 0:
                continue
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nx, ny = x + dx, y + dy
                if 0 <= nx < size and 0 <= ny < size and src.getpixel((ox + nx, ny))[3] > 200:
                    px(img, ox + x, y, OL)
                    break

def fade(img, ox, alpha, size=16):
    for y in range(size):
        for x in range(size):
            r, g, b, a = img.getpixel((ox + x, y))
            if a:
                img.putpixel((ox + x, y), (r, g, b, int(a * alpha)))

def flame(img, ox, h, w, cx=8, base=14, seed=0):
    rnd = random.Random(seed)
    red, orange, yellow, white = (217, 71, 60, 255), (240, 138, 58, 255), (255, 211, 92, 255), (255, 243, 176, 255)
    for layer, col, k in ((0, red, 1.0), (1, orange, 0.72), (2, yellow, 0.45), (3, white, 0.22)):
        lh, lw = h * k, w * k
        for y in range(16):
            t = (base - y) / max(1, lh)  # 0 at base, 1 at tip
            if t < 0 or t > 1:
                continue
            half = lw * math.sin(math.pi / 2 * min(1, t * 3 + 0.35)) * (1 - t) ** 0.8
            wob = math.sin(t * 6 + seed) * 0.8 * t
            for x in range(16):
                if abs(x + 0.5 - (cx + wob)) <= half:
                    px(img, ox + x, y, col)
    outline(img, ox)
    for _ in range(2):  # embers
        px(img, ox + cx + rnd.randint(-4, 4), base - h - rnd.randint(1, 3), yellow)

def fire():
    sizes = [(6, 2.5), (10, 3.5), (13, 4.2), (12, 4), (9, 3.2), (5, 2.2)]
    img = strip(len(sizes))
    for i, (h, w) in enumerate(sizes):
        flame(img, i * 16, h, w, seed=i * 1.7)
    img.save(os.path.join(OUT, "Fire.png"))

def smoke():
    img = strip(5)
    greys = [(107, 102, 112, 255), (141, 135, 145, 255), (181, 176, 184, 255)]
    for i in range(5):
        ox = i * 16
        r = 2.5 + i * 1.1
        cy = 11 - i * 1.3
        disc(img, ox, 8, cy, r, greys[0])
        disc(img, ox, 7.2, cy - 0.6, r * 0.75, greys[1])
        disc(img, ox, 6.6, cy - 1.2, r * 0.4, greys[2])
        if i >= 2:
            disc(img, ox, 11, cy + 1.5, r * 0.45, greys[0])
        outline(img, ox)
        fade(img, ox, 1.0 - i * 0.17)
    img.save(os.path.join(OUT, "Smoke.png"))

SNOW, SHADE, DEEP = (244, 247, 251, 255), (197, 211, 230, 255), (150, 170, 200, 255)

def snow_chunk():
    img = strip(4)
    # Frame 0: the flying clump.
    disc(img, 0, 8, 8.5, 3.2, SHADE)
    disc(img, 0, 7.6, 8, 2.6, SNOW)
    px(img, 9, 10, DEEP)
    outline(img, 0)
    # Frames 1-3: it lands and splats into bits.
    for i, spread in ((1, 2.5), (2, 4.5), (3, 6)):
        ox = i * 16
        disc(img, ox, 8, 11, 3.5 - i * 0.6, SHADE)
        disc(img, ox, 8, 10.6, 2.8 - i * 0.6, SNOW)
        for a in range(6):
            ang = a * math.pi / 3 + 0.3
            x = 8 + math.cos(ang) * spread
            y = 10 - abs(math.sin(ang)) * spread * 0.7
            px(img, ox + x, y, SNOW)
            px(img, ox + x + 1, y, SHADE)
        outline(img, ox)
        fade(img, ox, 1.0 - (i - 1) * 0.25)
    img.save(os.path.join(OUT, "SnowChunk.png"))

def salt():
    img = strip(5)
    rnd = random.Random(4)
    grains = [(rnd.uniform(3, 13), rnd.uniform(0, 5), rnd.uniform(-0.6, 0.6)) for _ in range(9)]
    white, blue, grey = (255, 255, 255, 255), (178, 214, 240, 255), (120, 118, 130, 255)
    for i in range(5):
        ox = i * 16
        for k, (x, y, vx) in enumerate(grains):
            gy = y + i * 2.6
            gx = x + vx * i
            if gy > 14:
                gy = 14
            c = white if k % 3 else blue
            px(img, ox + gx, gy, c)
            px(img, ox + gx, gy + 1, grey)
        if i >= 3:  # glints where it lands
            for x in (4, 8, 12):
                px(img, ox + x, 14, blue)
                px(img, ox + x, 13, white)
        fade(img, ox, 1.0 - max(0, i - 2) * 0.2)
    img.save(os.path.join(OUT, "Salt.png"))

def radar():
    n, size = 6, 32
    img = strip(n, size)
    green, dark = (126, 224, 122, 255), (63, 154, 82, 255)
    for i in range(n):
        ox = i * size
        r = 3 + i * 2.5
        for y in range(size):
            for x in range(size):
                d = math.hypot(x + 0.5 - 16, y + 0.5 - 16)
                if abs(d - r) < 0.75:
                    px(img, ox + x, y, green)
                elif abs(d - (r - 1.3)) < 0.5:
                    px(img, ox + x, y, dark)
        # sweep line
        ang = i * 1.1
        for t in range(int(r)):
            px(img, ox + 16 + math.cos(ang) * t, 16 + math.sin(ang) * t, dark)
        px(img, ox + 16, 16, green)
        fade(img, ox, 1.0 - i * 0.13, size)
    img.save(os.path.join(OUT, "Radar.png"))

def signal():
    img = strip(5)
    cyan, deep = (95, 211, 232, 255), (52, 140, 190, 255)
    for i in range(5):
        ox = i * 16
        # mast dot
        disc(img, ox, 8, 12, 1.2, deep)
        for k in range(3):
            r = 2 + k * 2.6 + i * 0.9
            if r > 8:
                continue
            for y in range(16):
                for x in range(16):
                    d = math.hypot(x + 0.5 - 8, y + 0.5 - 12)
                    ang = math.atan2(12 - (y + 0.5), x + 0.5 - 8)
                    if abs(d - r) < 0.6 and math.radians(30) < ang < math.radians(150):
                        px(img, ox + x, y, cyan if k % 2 == 0 else deep)
        fade(img, ox, 1.0 - max(0, i - 2) * 0.25)
    img.save(os.path.join(OUT, "Signal.png"))

def water():
    img = strip(5)
    blue, light, white = (90, 167, 230, 255), (169, 220, 245, 255), (240, 250, 255, 255)
    drops = [(-1.2, 3.4), (-0.6, 4.2), (0, 4.6), (0.6, 4.2), (1.2, 3.4), (-0.9, 2.6), (0.9, 2.6)]
    for i in range(5):
        ox = i * 16
        t = i * 0.55
        for k, (vx, vy) in enumerate(drops):
            x = 8 + vx * t * 2.2
            y = 14 - (vy * t - 2.2 * t * t) * 1.6
            c = (blue, light, white)[k % 3]
            px(img, ox + x, y, c)
            px(img, ox + x, y + 1, blue)
        if i >= 3:
            for x in (5, 8, 11):
                px(img, ox + x, 14, light)
        fade(img, ox, 1.0 - max(0, i - 2) * 0.22)
    img.save(os.path.join(OUT, "Water.png"))

def heat():
    img = strip(5)
    hot, warm = (255, 154, 74, 170), (255, 210, 122, 140)
    for i in range(5):
        ox = i * 16
        for line, x0 in enumerate((3, 8, 13)):
            for y in range(16):
                rise = (y + i * 3) % 16
                if rise < 4 or rise > 13:
                    continue
                x = x0 + math.sin((y + i * 2) * 0.8) * 1.0
                px(img, ox + x, y, hot if line % 2 == 0 else warm)
        for x in range(2, 14):  # glow on the ground
            px(img, ox + x, 15, (255, 120, 60, 110 - i * 15))
        fade(img, ox, 1.0 - max(0, i - 2) * 0.2)
    img.save(os.path.join(OUT, "HeatShimmer.png"))

def ice_shards():
    img = strip(5)
    ice, pale, white = (124, 196, 232, 255), (191, 233, 255, 255), (255, 255, 255, 255)
    dirs = [(-1, -1), (1, -1.2), (-1.3, 0.2), (1.2, 0.3), (0, -1.4), (0.5, 0.9), (-0.6, 0.9)]
    for i in range(5):
        ox = i * 16
        t = 1.5 + i * 1.4
        for k, (dx, dy) in enumerate(dirs):
            x, y = 8 + dx * t, 8 + dy * t + i * 0.4
            px(img, ox + x, y, pale)
            px(img, ox + x + (1 if dx >= 0 else -1), y, ice)
            if k % 2 == 0:
                px(img, ox + x, y - 1, white)
        if i == 0:
            disc(img, ox, 8, 8, 2.2, white)
        outline(img, ox)
        fade(img, ox, 1.0 - max(0, i - 2) * 0.25)
    img.save(os.path.join(OUT, "IceShards.png"))

if __name__ == "__main__":
    fire(); smoke(); snow_chunk(); salt(); radar(); signal(); water(); heat(); ice_shards()
    print("done")
