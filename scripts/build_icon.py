"""Draws package/thunderstore/icon.png (256x256, the size Thunderstore asks for)."""
from pathlib import Path

from PIL import Image, ImageDraw

S, K = 256, 4  # drawn at 4x and scaled down, for smooth edges
INK = (10, 12, 16, 255)
img = Image.new("RGBA", (S * K, S * K), (38, 44, 52, 255))
d = ImageDraw.Draw(img)


def xy(pts):
    return [(x * K, y * K) for x, y in pts]


def stroke(pts, color, w, border=10):
    """Bright line over a dark border, with round ends."""
    for c, width in ((INK, w + border), (color, w)):
        d.line(xy(pts), fill=c, width=round(width * K), joint="curve")
        for x, y in (pts[0], pts[-1]):
            r = width / 2
            d.ellipse(xy([(x - r, y - r), (x + r, y + r)]), fill=c)


# map grid
for i in range(0, S, 32):
    d.line(xy([(i, 0), (i, S)]), fill=(52, 60, 70, 255), width=2 * K)
    d.line(xy([(0, i), (S, i)]), fill=(52, 60, 70, 255), width=2 * K)

GREEN = (110, 210, 90, 255)
DARK = (28, 33, 41, 255)

# level up: two chevrons
stroke([(58, 126), (128, 58), (198, 126)], GREEN, 26)
stroke([(58, 182), (128, 114), (198, 182)], GREEN, 26)

# XP bar filling up
d.rounded_rectangle(xy([(40, 204), (216, 234)]), radius=8 * K, fill=DARK, outline=INK, width=5 * K)
d.rounded_rectangle(xy([(46, 210), (168, 228)]), radius=5 * K, fill=GREEN)

out = Path(__file__).resolve().parent.parent / "package" / "thunderstore" / "icon.png"
out.parent.mkdir(parents=True, exist_ok=True)
img.resize((S, S), Image.LANCZOS).save(out)
print(out)
