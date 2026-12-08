"""Turns a playtest bot run (Recordings/<run>/frames + log.txt) into a video, subtitles and a timeline.

usage: python make_video.py <run dir> [fps]
Writes <run>/playtest.mp4 (with the step captions burned in), <run>/playtest_clean.mp4, <run>/playtest.srt and
<run>/timeline.md.
"""
import os
import re
import subprocess
import sys

run = sys.argv[1]
fps = int(sys.argv[2]) if len(sys.argv) > 2 else 20
log = open(os.path.join(run, "log.txt"), encoding="utf-8-sig").read().splitlines()

line_re = re.compile(r"^\[video (\d+):(\d+\.\d) \| real (\d+):(\d+\.\d)\] (.*)$")
steps = []      # (video seconds, real seconds, id, text)
timeline = []   # every line for the markdown
for raw in log:
    m = line_re.match(raw)
    if not m:
        continue
    v = int(m.group(1)) * 60 + float(m.group(2))
    r = int(m.group(3)) * 60 + float(m.group(4))
    text = m.group(5)
    timeline.append((v, r, text))
    t = text.strip()
    if t.startswith(">>") or t.startswith("toast") or t.startswith("event") or t.startswith("colliders"):
        continue
    idm = re.match(r"^([A-Z]\d+[/A-Z0-9]*) (.*?)(  — .*)?$", t)
    if idm:
        steps.append((v, r, idm.group(1), idm.group(2)))
    elif t.startswith("STUCK") or t.startswith("no path") or t.startswith("could not"):
        steps.append((v, r, "!", t))


def ts(sec):
    h = int(sec // 3600); m = int(sec % 3600 // 60); s = sec % 60
    return f"{h:02}:{m:02}:{int(s):02},{int(round((s - int(s)) * 1000)):03}"


frames = len([f for f in os.listdir(os.path.join(run, "frames")) if f.endswith(".jpg")])
end = frames / fps
with open(os.path.join(run, "playtest.srt"), "w", encoding="utf-8") as f:
    for i, (v, r, sid, text) in enumerate(steps):
        nxt = steps[i + 1][0] if i + 1 < len(steps) else end
        nxt = max(nxt, v + 1.0)
        f.write(f"{i + 1}\n{ts(v)} --> {ts(min(nxt, v + 8))}\n{sid}  {text}\n\n")

with open(os.path.join(run, "timeline.md"), "w", encoding="utf-8") as f:
    f.write(f"# Playtest timeline: {os.path.basename(run)}\n\n")
    f.write(f"Video: `playtest.mp4` ({fps} fps from frames taken every 0.1 s, so 2x speed; {frames} frames, "
            f"{int(end // 60)}:{end % 60:04.1f} long). `video` is the time in the video, `real` the time in the game.\n\n")
    f.write("| video | real | what |\n|---|---|---|\n")
    for v, r, text in timeline:
        t = text.replace("|", "\\|")
        f.write(f"| {int(v // 60):02}:{v % 60:04.1f} | {int(r // 60):02}:{r % 60:04.1f} | {t} |\n")

pattern = os.path.join(run, "frames", "f_%06d.jpg")
base = ["ffmpeg", "-y", "-loglevel", "error", "-framerate", str(fps), "-i", pattern]
enc = ["-c:v", "libx264", "-preset", "medium", "-crf", "24", "-pix_fmt", "yuv420p"]
scale = "scale=1280:-2:flags=lanczos"
subprocess.run(base + ["-vf", scale] + enc + [os.path.join(run, "playtest_clean.mp4")], check=True)
# Burn the captions in (the subtitles filter wants a path with escaped drive colon).
srt = os.path.abspath(os.path.join(run, "playtest.srt")).replace("\\", "/").replace(":", "\\:")
style = "FontName=Consolas,FontSize=14,PrimaryColour=&H00FFFFFF,BackColour=&H99000000,BorderStyle=4,Alignment=1,MarginV=12,MarginL=12"
subprocess.run(base + ["-vf", f"{scale},subtitles='{srt}':force_style='{style}'"] + enc + [os.path.join(run, "playtest.mp4")], check=True)
print(f"{frames} frames, {len(steps)} captions, {end:.1f} s of video")
