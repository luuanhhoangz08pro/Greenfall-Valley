"""Draw the Greenfall Valley sign with the same lettering family as the menu."""

from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

from build_parchment import MATURE_LEAF, YOUNG_LEAF, branch, leaf


ART = Path(__file__).resolve().parents[2] / "Assets/_Game/Art/MainMenu"
SIZE = (436, 135)
SIGN = [
    (33, 41), (145, 41), (153, 37), (181, 37), (193, 31), (204, 25),
    (232, 25), (243, 31), (255, 37), (283, 37), (291, 41), (403, 41),
    (411, 44), (420, 51), (422, 60), (422, 99), (415, 106), (404, 112),
    (266, 112), (260, 115), (237, 115), (218, 123), (199, 115), (176, 115),
    (170, 112), (32, 112), (21, 106), (14, 99), (14, 60), (16, 51), (25, 44),
]


def draw_sign(draw):
    draw.polygon([(x, y + 4) for x, y in SIGN], fill="#1e171b")
    draw.polygon(SIGN, fill="#59382b", outline="#2b1e20", width=2)
    draw.line(SIGN + [SIGN[0]], fill="#2b1e20", width=3)
    rim = [(218 + round((x - 218) * .982), 75 + round((y - 75) * .90)) for x, y in SIGN]
    draw.polygon(rim, fill="#825133", outline="#c89358", width=2)
    panel = [(218 + round((x - 218) * .968), 75 + round((y - 75) * .79)) for x, y in SIGN]
    draw.polygon(panel, fill="#50352c", outline="#382721", width=2)
    draw.line([(35, 51), (125, 51), (138, 49), (170, 49)], fill="#8f5c3b", width=2)
    draw.line([(276, 49), (304, 49), (313, 51), (401, 51)], fill="#8f5c3b", width=2)
    draw.line([(33, 101), (115, 101), (125, 103), (177, 103)], fill="#684432")
    draw.line([(258, 103), (315, 103), (326, 101), (402, 101)], fill="#684432")
    draw.line([(36, 107), (166, 107), (175, 109), (198, 109)], fill="#a36b44")
    draw.line([(239, 109), (261, 109), (270, 107), (401, 107)], fill="#a36b44")


def draw_lantern(draw):
    draw.line([(210, 20), (210, 14), (214, 9), (222, 9), (226, 14), (226, 20)],
              fill="#291d20", width=5)
    draw.line([(211, 17), (211, 14), (215, 10), (221, 10), (225, 14), (225, 17)],
              fill="#b7864f", width=2)
    draw.polygon([(214, 16), (222, 16), (225, 21), (231, 24), (231, 29), (228, 30),
                  (227, 44), (230, 45), (230, 49), (225, 52), (211, 52), (206, 49),
                  (206, 45), (209, 44), (208, 30), (205, 29), (205, 24), (211, 21)],
                 fill="#583628", outline="#271b1c", width=2)
    draw.line([(209, 24), (215, 20), (221, 20), (228, 24)], fill="#e4b46b", width=2)
    draw.polygon([(211, 28), (225, 28), (223, 43), (213, 43)], fill="#dc8d41")
    draw.polygon([(215, 29), (223, 29), (221, 42), (215, 42)], fill="#ffe4a4")
    draw.line([(212, 28), (223, 43)], fill="#9b522b")
    draw.line([(225, 28), (213, 43)], fill="#9b522b")
    draw.line([(209, 46), (227, 46)], fill="#d3a15e", width=2)


def draw_willow(draw):
    branch(draw, [(8, 91), (10, 74), (14, 58), (21, 48), (35, 45), (49, 39)])
    leaf(draw, [(18, 54), (11, 51), (7, 44), (4, 39), (11, 41), (17, 45), (20, 50)],
         [(8, 43), (14, 46), (17, 51), (13, 49)], [(10, 44), (16, 50)])
    leaf(draw, [(25, 49), (28, 42), (34, 37), (45, 33), (49, 33), (43, 38), (35, 45)],
         [(31, 43), (35, 39), (44, 35), (41, 39), (35, 43)], [(43, 36), (35, 41)], YOUNG_LEAF)
    leaf(draw, [(15, 60), (19, 62), (22, 70), (21, 78), (20, 83), (16, 76), (14, 68)],
         [(17, 64), (20, 69), (19, 76), (17, 71)], [(17, 65), (19, 74)])
    leaf(draw, [(11, 73), (11, 80), (8, 86), (5, 93), (3, 85), (4, 79), (7, 75)],
         [(8, 77), (9, 79), (6, 87), (5, 84)], [(8, 78), (5, 86)], YOUNG_LEAF)

    branch(draw, [(429, 79), (426, 68), (421, 57), (414, 50), (405, 43), (396, 40)])
    leaf(draw, [(418, 53), (421, 45), (426, 41), (433, 38), (431, 44), (427, 49)],
         [(422, 48), (427, 43), (430, 41), (427, 46)], [(428, 43), (423, 48)], YOUNG_LEAF)
    leaf(draw, [(409, 46), (401, 44), (397, 40), (391, 37), (399, 36), (405, 39)],
         [(395, 38), (401, 38), (405, 41), (402, 42)], [(397, 38), (405, 42)], MATURE_LEAF)
    leaf(draw, [(423, 62), (420, 67), (417, 75), (418, 82), (413, 78), (413, 71), (417, 66)],
         [(418, 67), (417, 72), (416, 77), (415, 74)], [(418, 68), (416, 76)])
    leaf(draw, [(426, 68), (431, 71), (434, 77), (433, 86), (429, 82), (426, 76)],
         [(429, 72), (432, 77), (432, 82), (429, 78)], [(430, 75), (432, 81)], YOUNG_LEAF)


def draw_lettering(image):
    font = ImageFont.truetype(ART / "Fonts" / "Alegreya.ttf", 42)
    font.set_variation_by_axes([800])
    word = "GREENFALL VALLEY"
    text = Image.new("L", SIZE)
    left, top, right, bottom = font.getbbox(word)
    x = (image.width - (right - left)) // 2 - left
    y = 77 - (top + bottom) // 2
    ImageDraw.Draw(text).text((x, y), word, font=font, fill=255)
    text = text.point(lambda a: 255 if a >= 128 else 0)
    for shift, color in ((3, "#261b1c"), (2, "#4a2a22"), (1, "#ba7945"), (0, "#ffe4b1")):
        mask = Image.new("L", SIZE)
        mask.paste(text, (0, shift))
        image.paste(color, (0, 0, *SIZE), mask)


def draw_title(art=ART):
    image = Image.new("RGBA", SIZE)
    draw = ImageDraw.Draw(image)
    draw_sign(draw)
    draw_willow(draw)
    draw_lantern(draw)
    draw_lettering(image)
    folder = art / "UI"
    folder.mkdir(parents=True, exist_ok=True)
    image.save(folder / "Logo.png", optimize=True)


if __name__ == "__main__":
    draw_title()
