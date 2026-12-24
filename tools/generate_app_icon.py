#!/usr/bin/env python3
"""Generate the SCHOOL_TOOLS application icon.

Design: blue-stroked rounded rectangle with centered blue "ST" letters.
Run from the repository root: python tools/generate_app_icon.py
Requires Pillow (PIL) and DejaVu Sans Bold (or pass --font).
"""
from __future__ import annotations

import argparse
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

BLUE = (37, 99, 235, 255)       # #2563EB
WHITE = (255, 255, 255, 255)
TRANSPARENT = (0, 0, 0, 0)
SIZES = [16, 24, 32, 48, 64, 128, 256]


def render_master(font_path: str) -> Image.Image:
    size = 1024
    img = Image.new("RGBA", (size, size), TRANSPARENT)
    draw = ImageDraw.Draw(img)
    margin = 112
    stroke = 76
    radius = 218
    box = (margin, margin, size - margin, size - margin)
    draw.rounded_rectangle(box, radius=radius, fill=WHITE, outline=BLUE, width=stroke)

    inner_left = margin + stroke
    inner_right = size - margin - stroke
    inner_w = inner_right - inner_left
    inner_h = inner_w

    # Pick font size so "ST" comfortably fits inside the rounded frame.
    target_w = int(inner_w * 0.74)
    target_h = int(inner_h * 0.50)
    font_size = 120
    font = ImageFont.truetype(font_path, font_size)
    while font_size < 700:
        f = ImageFont.truetype(font_path, font_size + 4)
        l, t, r, b = f.getbbox("ST")
        w, h = r - l, b - t
        if w > target_w or h > target_h:
            break
        font_size += 4
        font = f

    l, t, r, b = font.getbbox("ST")
    text_w, text_h = r - l, b - t
    x = (size - text_w) / 2 - l
    y = (size - text_h) / 2 - t - 4  # optical centering
    draw.text((x, y), "ST", font=font, fill=BLUE)
    return img


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default="SCHOOL_PDF/Resources/app.ico")
    parser.add_argument("--preview", default="")
    parser.add_argument("--font", default="/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf")
    args = parser.parse_args()

    master = render_master(args.font)
    frames = [master.resize((s, s), Image.Resampling.LANCZOS) for s in SIZES]
    out = Path(args.out)
    out.parent.mkdir(parents=True, exist_ok=True)
    frames[-1].save(out, format="ICO", sizes=[(s, s) for s in SIZES], append_images=frames[:-1])
    if args.preview:
        master.resize((512, 512), Image.Resampling.LANCZOS).save(args.preview)


if __name__ == "__main__":
    main()
