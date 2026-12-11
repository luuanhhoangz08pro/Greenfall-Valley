"""Draw two native-pixel fish and their tail-flick frames for the menu river."""

from pathlib import Path

from PIL import Image, ImageDraw


ART = Path(__file__).resolve().parents[2] / "Assets/_Game/Art/MainMenu"
SILVER = ("#202e46", "#4c687d", "#7eaaa9", "#d9e2c1", "#496572")
GOLD = ("#3e2e3a", "#9e614a", "#dba362", "#f3d9a0", "#925344")


def fish(palette, flick):
    outline, back, side, belly, fin = palette
    image = Image.new("RGBA", (32, 16))
    draw = ImageDraw.Draw(image)
    tail = ([(9, 8), (4, 6), (2, 4), (2, 8), (5, 10), (3, 12), (8, 11)]
            if flick else [(10, 8), (5, 6), (1, 3), (2, 7), (4, 9), (2, 13), (7, 11)])
    draw.polygon(tail, fill=fin, outline=outline)
    draw.line([(3, 6), (6, 8), (9, 9)], fill=side)
    draw.polygon([(12, 6), (15, 2), (19, 1), (20, 5), (19, 7)], fill=fin, outline=outline)
    draw.polygon([(16, 11), (22, 10), (21, 13), (17, 14)], fill=fin, outline=outline)
    draw.polygon([(7, 8), (12, 5), (18, 4), (23, 4), (28, 6), (30, 8),
                  (30, 9), (26, 11), (21, 12), (16, 12), (11, 11), (7, 10)],
                 fill=back, outline=outline)
    draw.polygon([(10, 8), (16, 6), (23, 5), (26, 6), (29, 8), (25, 10),
                  (20, 11), (15, 11), (11, 10)], fill=side)
    draw.line([(13, 10), (17, 10), (20, 10), (24, 9), (27, 9)], fill=belly)
    draw.line([(14, 7), (18, 7), (21, 6)], fill=belly)
    draw.line([(21, 8), (21, 9), (20, 10)], fill=back)
    draw.point((26, 7), fill=outline)
    draw.point((27, 6), fill=belly)
    return image


def draw_river_fish(art=ART):
    folder = art / "Water"
    folder.mkdir(parents=True, exist_ok=True)
    for name, palette in (("RiverSilver", SILVER), ("RiverGold", GOLD)):
        fish(palette, False).save(folder / f"{name}.png", optimize=True)
        fish(palette, True).save(folder / f"{name}Flick.png", optimize=True)


if __name__ == "__main__":
    draw_river_fish()
