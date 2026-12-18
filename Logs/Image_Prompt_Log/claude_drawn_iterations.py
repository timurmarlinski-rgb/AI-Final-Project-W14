# Iteration 2 of the tileset (A2) and the strike hand (A3), drawn by Claude Code with Pillow
# from the same prompts as the ChatGPT sheets. Kept only as rejected comparisons.
# Run: python claude_drawn_iterations.py <out_dir>   (needs Pillow)
import sys
from pathlib import Path
from PIL import Image, ImageDraw

OUT = Path(sys.argv[1])
INK = (40, 26, 22)
WOOD, WOOD_D, WOOD_L = (150, 96, 56), (110, 68, 40), (186, 128, 78)
CREAM, GREEN, TERRA = (236, 222, 190), (120, 150, 100), (190, 100, 70)
SKIN, SKIN_D, BEIGE, BEIGE_D = (238, 190, 150), (205, 150, 115), (214, 190, 150), (170, 145, 110)
KEY = (255, 0, 255)


def box(d, x0, y0, x1, y1, fill):
    d.rectangle([x0, y0, x1, y1], fill=fill, outline=INK)


def tile(draw_fn):
    im = Image.new("RGB", (32, 32), KEY)
    draw_fn(ImageDraw.Draw(im))
    return im


def floor(edge):
    def f(d):
        box(d, 0, 20, 31, 31, WOOD)
        d.line([0, 22, 31, 22], fill=WOOD_L)
        for x in (10, 21):
            d.line([x, 21, x, 30], fill=WOOD_D)
        if edge == "l": d.line([0, 20, 0, 31], fill=INK, width=2)
        if edge == "r": d.line([31, 20, 31, 31], fill=INK, width=2)
    return f


TILES = [
    floor("l"), floor("m"), floor("r"),
    lambda d: (box(d, 0, 0, 31, 31, CREAM), [d.point((x, y), fill=TERRA) for x in range(4, 32, 8) for y in range(4, 32, 8)],
               [d.point((x + 4, y + 4), fill=GREEN) for x in range(0, 28, 8) for y in range(0, 28, 8)]),  # wallpaper
    lambda d: (box(d, 0, 0, 31, 12, WOOD_D), d.line([1, 2, 30, 2], fill=WOOD)),  # ceiling beam
    lambda d: (d.line([16, 0, 16, 12], fill=INK), box(d, 8, 12, 24, 20, GREEN), box(d, 13, 20, 19, 24, (250, 230, 140))),  # lamp
    lambda d: (box(d, 4, 24, 28, 27, WOOD), box(d, 11, 10, 21, 23, (90, 130, 190)), box(d, 13, 6, 19, 10, (90, 130, 190))),  # vase on shelf
    lambda d: (box(d, 0, 16, 31, 31, (20, 14, 14)), box(d, 0, 12, 31, 16, WOOD)),  # open cellar hatch
    lambda d: (box(d, 0, 16, 31, 31, WOOD), box(d, 16, 0, 31, 15, WOOD), d.line([3, 18, 12, 24], fill=INK)),  # broken stair step
    lambda d: (box(d, 2, 0, 7, 31, WOOD_L), box(d, 24, 0, 29, 31, WOOD_L), box(d, 2, 0, 29, 5, WOOD_L)),  # door frame
    lambda d: (box(d, 0, 18, 31, 27, WOOD), box(d, 2, 12, 29, 18, GREEN), [d.line([x, 13, x, 17], fill=CREAM) for x in range(4, 29, 5)]),  # bed
    lambda d: (box(d, 1, 2, 30, 31, WOOD), [box(d, 4, y, 27, y + 7, WOOD_D) for y in (5, 18)],
               [box(d, x, 6, x + 2, 11, c) for x, c in ((6, TERRA), (10, GREEN), (14, (90, 130, 190)))]),  # bookshelf
]


def tileset():
    sheet = Image.new("RGB", (4 * 32, 3 * 32), KEY)
    for i, fn in enumerate(TILES):
        sheet.paste(tile(fn), ((i % 4) * 32, (i // 4) * 32))
    return sheet


def hand(fingers, angry):
    im = Image.new("RGBA", (48, 48), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    box(d, 14, 38, 33, 47, BEIGE)  # sleeve
    d.line([15, 41, 32, 41], fill=BEIGE_D)
    box(d, 13, 22, 34, 38, SKIN)  # palm / fist
    box(d, 7, 25, 13, 32, SKIN)  # thumb
    for i in range(4):  # finger knuckles or raised fingers
        x = 14 + i * 5
        if i < fingers: box(d, x, 6 + (i % 2) * 2, x + 4, 22, SKIN)
        else: d.line([x, 25, x + 4, 25], fill=SKIN_D)
    if angry:
        box(d, 36, 6, 40, 30, WOOD)  # tiny bat behind the hand
        for x, y in ((4, 6), (40, 36)):
            d.line([x, y, x + 5, y], fill=(220, 40, 40), width=2)
            d.line([x + 2, y - 2, x + 2, y + 3], fill=(220, 40, 40), width=2)
        d.line([2, 20, 5, 18], fill=INK); d.line([42, 18, 45, 20], fill=INK)  # shake lines
    return im


def hands():
    sheet = Image.new("RGBA", (4 * 48, 48), (0, 0, 0, 0))
    for n in range(4):
        sheet.paste(hand(n, n == 3), (n * 48, 0))
    return sheet


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    t, h = tileset(), hands()
    assert t.size == (128, 96) and h.size == (192, 48)
    t.resize((t.width * 6, t.height * 6), Image.NEAREST).save(OUT / "furniture_sheet_v2_claude.png")
    h.resize((h.width * 6, h.height * 6), Image.NEAREST).save(OUT / "fingers_sheet_v2_claude.png")
    print("ok", OUT)
