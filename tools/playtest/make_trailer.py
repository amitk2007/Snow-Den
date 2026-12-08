"""Cuts the trailer from a recorded trailer run (Bot.RunTrailer).

    python tools/playtest/make_trailer.py Recordings/<run>

Reads <run>/shots.txt (shot name, first and last frame; frames are 0.05 s of real time) and <run>/frames, and writes
<run>/trailer.mp4: title card, one shot per tool with a big label, the district music and each tool's sound, end card.
Needs ffmpeg on PATH (or the WinGet install below).
"""
import os, shutil, subprocess, sys, glob

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FFMPEG_DIR = os.path.expandvars(r"%LOCALAPPDATA%\Microsoft\WinGet\Packages\Gyan.FFmpeg_Microsoft.Winget.Source_8wekyb3d8bbwe\ffmpeg-9.1-full_build\bin")
if shutil.which("ffmpeg") is None and os.path.isdir(FFMPEG_DIR):
    os.environ["PATH"] += os.pathsep + FFMPEG_DIR

CAPTURE_FPS = 20
OUT_FPS = 30
W, H = 1920, 1080
OUTLINE = "0x3f2631"
MUSIC = os.path.join(ROOT, "Assets", "Audio", "Made", "Music")
SFX = os.path.join(ROOT, "Assets", "Audio", "Made", "Sfx")
FONTS = os.path.join(ROOT, "Assets", "ThirdParty", "Kenney", "Fonts")

# (shot, occurrence, skip seconds, length seconds, speed, big label, small line, label colour, sounds [(at, file, vol)])
CUTS = [
    ("dustpan", 0, 0.4, 3.0, 1.3, "THE TOWN IS BURIED", "...and you start with a dustpan", "white",
        [(0.3, "Crunch1.wav", 0.8), (1.1, "Crunch2.wav", 0.8), (1.9, "Crunch3.wav", 0.8)]),
    ("shop", 0, 1.0, 3.6, 1.6, "DIG UP CASH. BUY BIGGER TOOLS.", "", "0xffd35c",
        [(0.6, "Buy.wav", 0.9), (1.5, "Buy.wav", 0.9), (2.4, "Buy.wav", 0.9)]),
    ("shovel", 0, 0.3, 3.0, 1.3, "SHOVEL", "two layers a hit", "white",
        [(0.2, "Crunch2.wav", 0.8), (0.9, "Crunch4.wav", 0.8), (1.6, "Crunch1.wav", 0.8), (2.3, "Crunch3.wav", 0.8)]),
    ("blower", 0, 0.2, 3.8, 1.2, "SNOWBLOWER", "throw it anywhere. anywhere.", "0x9fd8ff",
        [(0.0, "BlowerLoop.wav", 0.7), (2.0, "BlowerLoop.wav", 0.7)]),
    ("salt", 0, 0.2, 3.2, 1.4, "SALT SPREADER", "lay it down, watch it melt", "0xe9eef5",
        [(0.2, "Slide.wav", 0.5), (1.4, "MeltHiss.wav", 0.4)]),
    ("flame", 0, 0.2, 4.0, 1.2, "FLAMETHROWER", "snow? ice? not anymore", "0xff8a3a",
        [(0.0, "FlameLoop.wav", 0.8), (2.0, "FlameLoop.wav", 0.8), (0.6, "IceBreak.wav", 0.9)]),
    ("plow", 0, 0.2, 3.8, 1.2, "PLOW TRUCK", "a friend can ride along", "0xffd35c",
        [(0.0, "BlowerLoop.wav", 0.6), (2.0, "BlowerLoop.wav", 0.6)]),
    ("heaters", 0, 0.5, 3.2, 1.6, "HACK THE STREET HEATERS", "", "0xff9a4a",
        [(0.2, "MeltHiss.wav", 0.8), (1.6, "MeltHiss.wav", 0.6)]),
    ("bots", 0, 0.5, 3.0, 1.5, "PLOW BOTS", "they dig while you don't", "0x9fd8ff",
        [(0.3, "Crunch1.wav", 0.6), (1.2, "Crunch3.wav", 0.6), (2.1, "Crunch2.wav", 0.6)]),
    ("sprinkler", 0, 0.0, 2.0, 1.0, "SPRINKLERS", "turn the yard into an ice rink", "0x5aa7e6",
        [(0.2, "MeltHiss.wav", 0.6), (0.8, "Slide.wav", 0.6)]),
    ("drone", 0, 0.0, 2.0, 1.0, "DRONE SCAN", "", "0x7ee07a",
        [(0.1, "DetectorBeep.wav", 0.9), (0.6, "DetectorBeep.wav", 0.7), (1.1, "DetectorBeep.wav", 0.5)]),
    ("booster", 0, 0.0, 2.0, 1.0, "SIGNAL BOOSTER", "faster cracking nearby", "0x5fd3e8",
        [(0.1, "Click.wav", 0.9), (0.4, "DetectorBeep.wav", 0.6)]),
    ("prank", 0, 0.0, 5.0, 1.15, "BURY YOUR FRIENDS", "1-4 player co-op. mostly co-op.", "0xff6b8a",
        [(0.2, "SnowballThrow.wav", 0.9), (0.6, "SnowballHit.wav", 0.9), (1.0, "SnowballThrow.wav", 0.9),
         (1.4, "SnowballHit.wav", 0.9), (1.9, "BlowerLoop.wav", 0.7), (2.2, "BuryThump.wav", 1.0)]),
    ("dig-device", 0, 0.0, 2.2, 1.2, "FIND HIDDEN DEVICES", "phones, laptops, a snowman with a webcam", "0x7ee07a",
        [(0.2, "FlameLoop.wav", 0.4), (1.0, "DigUp.wav", 0.9), (1.7, "Pickup.wav", 0.9)]),
    ("cracking", 0, 0.0, 3.6, 1.6, "CRACK THEM IN THE VAN", "cash, data and the town's secrets", "0x7ee07a",
        [(0.3, "CrackLoop.wav", 0.6), (1.6, "Payout.wav", 0.8), (2.4, "FileUnlocked.wav", 0.7)]),
    ("gate", 0, 0.0, 3.4, 1.0, "6 DISTRICTS", "one weather machine at the end of it", "white",
        [(0.2, "GateOpen.wav", 1.0)]),
]
TITLE_SECONDS = 3.4
END_SECONDS = 4.5


def run(cmd, cwd):
    r = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True)
    if r.returncode != 0:
        print(" ".join(cmd))
        print(r.stderr[-3000:])
        sys.exit(1)


def esc(text):
    return text.replace("\\", "\\\\").replace(":", "\\:").replace("'", "’").replace("%", "\\%")


def label_filters(big, small, colour):
    """A big label that rises in over the lower third (clear of the HUD panel and minimap), a small line under it."""
    slide = "y='h-370+60*max(0\\,1-t/0.18)'"
    f = [f"drawtext=fontfile=future.ttf:text='{esc(big)}':fontsize=92:fontcolor={colour}:borderw=7:bordercolor={OUTLINE}:"
         f"x=(w-text_w)/2:{slide}:alpha='min(1\\,t/0.12)'"]
    if small:
        f.append(f"drawtext=fontfile=mini.ttf:text='{esc(small)}':fontsize=46:fontcolor=white:borderw=5:bordercolor={OUTLINE}:"
                 f"x=(w-text_w)/2:y=h-260:alpha='min(1\\,max(0\\,(t-0.25)/0.2))'")
    return f


def shot_ranges(run_dir):
    starts, out = {}, {}
    for line in open(os.path.join(run_dir, "shots.txt"), encoding="utf-8-sig"):
        parts = line.split()
        if len(parts) != 3:
            continue
        kind, name, frame = parts[0], parts[1], int(parts[2])
        if kind == "START":
            starts[name] = frame
        elif name in starts:
            out.setdefault(name, []).append((starts.pop(name), frame))
    return out


def main(run_dir):
    run_dir = os.path.abspath(run_dir)
    work = os.path.join(run_dir, "trailer_work")
    os.makedirs(work, exist_ok=True)
    shutil.copy(os.path.join(FONTS, "Kenney Future.ttf"), os.path.join(work, "future.ttf"))
    shutil.copy(os.path.join(FONTS, "Kenney Blocks.ttf"), os.path.join(work, "blocks.ttf"))
    shutil.copy(os.path.join(FONTS, "Kenney Mini.ttf"), os.path.join(work, "mini.ttf"))
    frames = os.path.join(run_dir, "frames", "f_%06d.jpg").replace("\\", "/")
    ranges = shot_ranges(run_dir)
    segs, sounds, t = [], [], 0.0

    def seg(name, vf, inputs, seconds):
        path = os.path.join(work, f"{len(segs):02d}_{name}.mp4")
        run(["ffmpeg", "-y", *inputs, "-vf", ",".join(vf), "-t", f"{seconds:.3f}", "-r", str(OUT_FPS),
             "-pix_fmt", "yuv420p", "-c:v", "libx264", "-preset", "medium", "-crf", "18", "-an", path], work)
        segs.append(path)

    # Title over the menu footage.
    m0, m1 = ranges["menu"][0]
    vf = [f"scale={W}:{H}", "eq=brightness=-0.18:saturation=0.8", "gblur=sigma=6",
          f"drawtext=fontfile=blocks.ttf:text='SNOW-DEN':fontsize=210:fontcolor=white:borderw=10:bordercolor={OUTLINE}:"
          f"x=(w-text_w)/2:y='(h/2-210)-80*max(0\\,1-t/0.35)':alpha='min(1\\,t/0.3)'",
          f"drawtext=fontfile=future.ttf:text='SHOVEL CREW':fontsize=96:fontcolor=0xffd35c:borderw=7:bordercolor={OUTLINE}:"
          f"x=(w-text_w)/2:y=h/2+30:alpha='min(1\\,max(0\\,(t-0.6)/0.3))'",
          f"drawtext=fontfile=mini.ttf:text='a co-op snow clearing game':fontsize=50:fontcolor=white:borderw=5:bordercolor={OUTLINE}:"
          f"x=(w-text_w)/2:y=h/2+170:alpha='min(1\\,max(0\\,(t-1.3)/0.3))'",
          "fade=in:0:8", f"fade=out:st={TITLE_SECONDS - 0.25}:d=0.25:color=white"]
    seg("title", vf, ["-framerate", str(CAPTURE_FPS * 0.6), "-start_number", str(m0), "-i", frames, "-loop", "0"] if False else
        ["-framerate", str(CAPTURE_FPS * 0.6), "-start_number", str(m0), "-i", frames], TITLE_SECONDS)
    sounds.append((0.0, "Buy.wav", 0.0))
    t += TITLE_SECONDS

    for name, occ, skip, length, speed, big, small, colour, sfx in CUTS:
        if name not in ranges or len(ranges[name]) <= occ:
            print("missing shot", name)
            continue
        a, b = ranges[name][occ]
        first = a + int(skip * CAPTURE_FPS)
        if name == "cracking":  # the end of the wait: the last key cracks and the password completes
            first = max(a, b - int(length * CAPTURE_FPS * speed))
        avail = (b - first) / (CAPTURE_FPS * speed)
        seconds = min(length, avail)
        vf = [f"scale={W}:{H}:flags=neighbor"] + label_filters(big, small, colour) + [
            "fade=in:0:2:color=white", f"fade=out:st={seconds - 0.12:.3f}:d=0.12"]
        seg(name, vf, ["-framerate", f"{CAPTURE_FPS * speed:.3f}", "-start_number", str(first), "-i", frames], seconds)
        for at, f, vol in sfx:
            if at < seconds:
                sounds.append((t + at, f, vol))
        sounds.append((t, "Click.wav", 0.5))
        t += seconds

    # End card on a dark snowy blue.
    vf = [f"drawtext=fontfile=blocks.ttf:text='SNOW-DEN':fontsize=190:fontcolor=white:borderw=10:bordercolor={OUTLINE}:"
          f"x=(w-text_w)/2:y=h/2-230:alpha='min(1\\,t/0.3)'",
          f"drawtext=fontfile=future.ttf:text='SHOVEL CREW':fontsize=90:fontcolor=0xffd35c:borderw=7:bordercolor={OUTLINE}:"
          f"x=(w-text_w)/2:y=h/2-10:alpha='min(1\\,max(0\\,(t-0.3)/0.3))'",
          f"drawtext=fontfile=mini.ttf:text='dig. find. crack. bury your friends.':fontsize=52:fontcolor=white:borderw=5:bordercolor={OUTLINE}:"
          f"x=(w-text_w)/2:y=h/2+130:alpha='min(1\\,max(0\\,(t-0.8)/0.3))'",
          f"drawtext=fontfile=future.ttf:text='1-4 PLAYERS  ·  COMING SOON':fontsize=58:fontcolor=0x9fd8ff:borderw=6:bordercolor={OUTLINE}:"
          f"x=(w-text_w)/2:y=h/2+240:alpha='min(1\\,max(0\\,(t-1.3)/0.3))'",
          f"fade=out:st={END_SECONDS - 0.8}:d=0.8"]
    seg("end", vf, ["-f", "lavfi", "-i", f"color=c=0x2b3a55:s={W}x{H}:r={OUT_FPS}"], END_SECONDS)
    sounds.append((t + 0.2, "GateOpen.wav", 0.7))
    total = t + END_SECONDS

    # Join the pictures.
    lst = os.path.join(work, "list.txt")
    with open(lst, "w") as f:
        for p in segs:
            f.write(f"file '{os.path.basename(p)}'\n")
    video = os.path.join(work, "video.mp4")
    run(["ffmpeg", "-y", "-f", "concat", "-safe", "0", "-i", "list.txt", "-c", "copy", video], work)

    # Music: the menu theme under the title, into Main Street, into Industrial; then the sounds on top.
    inputs = ["-i", os.path.join(MUSIC, "MenuTheme.wav"), "-i", os.path.join(MUSIC, "MainStreetTheme.wav"),
              "-i", os.path.join(MUSIC, "IndustrialTheme.wav")]
    fc = ["[0:a]atrim=0:5,volume=0.9[m0]",
          "[1:a]volume=0.9[m1]",
          "[2:a]volume=0.9[m2]",
          "[m0][m1]acrossfade=d=1.2[m01]",
          "[m01][m2]acrossfade=d=1.5[mus]",
          f"[mus]atrim=0:{total:.3f},afade=t=out:st={total - 2.0:.3f}:d=2.0,volume=0.75[music]"]
    mix = ["[music]"]
    for i, (at, f, vol) in enumerate(s for s in sounds if s[2] > 0):
        inputs += ["-i", os.path.join(SFX, f)]
        k = i + 3
        ms = int(at * 1000)
        fc.append(f"[{k}:a]atrim=0:2.2,volume={vol},adelay={ms}|{ms}[s{i}]")
        mix.append(f"[s{i}]")
    fc.append("".join(mix) + f"amix=inputs={len(mix)}:normalize=0:duration=first,alimiter=limit=0.95[aout]")
    audio = os.path.join(work, "audio.wav")
    run(["ffmpeg", "-y", *inputs, "-filter_complex", ";".join(fc), "-map", "[aout]", "-ac", "2", "-ar", "44100", audio], work)

    out = os.path.join(run_dir, "trailer.mp4")
    run(["ffmpeg", "-y", "-i", video, "-i", audio, "-c:v", "copy", "-c:a", "aac", "-b:a", "192k", "-shortest", out], work)
    print(f"{out}  ({total:.1f} s)")


if __name__ == "__main__":
    main(sys.argv[1])
