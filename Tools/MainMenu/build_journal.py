"""Draw the save journal and its fittings on a fixed pixel grid."""

from pathlib import Path
from random import Random

from PIL import Image, ImageDraw

from build_parchment import branch, leaf


ART = Path(__file__).resolve().parents[2] / "Assets/_Game/Art/MainMenu"
SIZE = (680, 438)

LEFT_TOP = [(26, 62), (29, 47), (38, 37), (53, 29), (81, 25), (122, 23),
            (165, 24), (216, 24), (260, 29), (294, 35), (319, 44), (337, 56)]
LEFT_FOOT = [(337, 403), (324, 399), (303, 395), (272, 395), (232, 397),
             (190, 396), (146, 397), (104, 401), (65, 401), (45, 397), (32, 390), (25, 379)]
RIGHT_TOP = [(342, 56), (359, 46), (388, 37), (424, 32), (471, 29), (515, 25),
             (565, 24), (607, 26), (635, 32), (649, 43), (654, 57)]
RIGHT_FOOT = [(656, 374), (650, 388), (639, 397), (618, 400), (578, 398),
              (533, 396), (484, 396), (442, 398), (397, 397), (368, 398), (349, 401), (342, 403)]
LEFT = LEFT_TOP + LEFT_FOOT + [(24, 326), (23, 247), (24, 164), (23, 90)]
RIGHT = RIGHT_TOP + [(655, 113), (654, 192), (656, 264)] + RIGHT_FOOT


def offset(points, dx, dy):
    return [(x + dx, y + dy) for x, y in points]


def draw_cover(draw):
    cover = [
        (9, 48), (17, 34), (34, 24), (56, 18), (110, 14), (237, 16), (289, 23),
        (323, 33), (340, 43), (358, 34), (389, 25), (459, 19), (547, 14),
        (606, 15), (642, 21), (660, 31), (670, 48), (672, 79), (673, 370),
        (670, 396), (659, 413), (642, 423), (617, 427), (532, 424), (441, 425),
        (371, 428), (340, 434), (314, 429), (262, 425), (188, 429), (100, 432),
        (45, 428), (24, 423), (11, 412), (6, 394), (6, 71),
    ]
    draw.polygon(offset(cover, 0, 3), fill="#241c22")
    draw.polygon(cover, fill="#4f4c38", outline="#282624", width=3)
    draw.line([(14, 48), (31, 32), (55, 24), (111, 20), (238, 21), (292, 28), (325, 38)],
              fill="#827150", width=2)
    draw.line([(355, 40), (392, 30), (460, 24), (548, 20), (606, 20), (643, 27), (660, 39)],
              fill="#867753", width=2)
    draw.line([(13, 101), (13, 224), (12, 357), (15, 393), (24, 408), (42, 416), (99, 422)],
              fill="#6a5c43", width=2)
    draw.line([(658, 66), (664, 91), (664, 348), (663, 379), (658, 393), (643, 410)],
              fill="#736649", width=2)
    draw.polygon([(651, 187), (666, 187), (674, 192), (678, 198), (678, 219),
                  (672, 224), (654, 222)], fill="#674738", outline="#332724", width=2)
    draw.line([(660, 191), (670, 193), (674, 198), (674, 215)], fill="#9d7555")
    draw.line([(658, 220), (670, 221), (674, 217)], fill="#483229")
    draw.ellipse((665, 200, 673, 208), fill="#514330")
    draw.ellipse((665, 200, 671, 205), fill="#b8955c")
    draw.point((667, 201), fill="#e1c18c")

    for y in (98, 107, 119, 128, 151, 160, 188, 197, 206, 248, 257, 286, 295, 327, 336, 345):
        draw.line((17, y, 18, y + 3), fill="#998355")
    for y in (83, 94, 122, 132, 160, 170, 239, 249, 283, 294, 320, 330, 360):
        draw.line((660, y, 661, y + 3), fill="#998355")

    for x, y, dx, dy in ((13, 47, 1, 1), (666, 47, -1, 1), (14, 409, 1, -1), (659, 413, -1, -1)):
        def corner(points):
            return [(x + a * dx, y + b * dy) for a, b in points]

        draw.polygon(corner([(0, 0), (10, -7), (23, -9), (12, 1), (7, 10), (5, 24), (-2, 18), (-2, 8)]),
                     fill="#94724b", outline="#473c2f")
        draw.line(corner([(1, 7), (4, 1), (11, -4), (18, -6)]), fill="#ccac74", width=2)
        rivet_x, rivet_y = x + 4 * dx, y + 5 * dy
        draw.rectangle((rivet_x - 1, rivet_y - 1, rivet_x + 1, rivet_y + 1), fill="#5e4e3a")
        draw.point((rivet_x, rivet_y - 1), fill="#e2ba79")

    for depth, x_shift, color in ((18, 0, "#9d784f"), (15, 1, "#be936a"), (11, 0, "#d6b48b"),
                                   (7, -1, "#e9cda3"), (3, 0, "#daba91")):
        draw.polygon(offset(LEFT, x_shift, depth), fill=color)
        draw.polygon(offset(RIGHT, -x_shift, depth), fill=color)
        draw.line(offset(LEFT_FOOT[1:9], x_shift, depth), fill="#a88662")
        draw.line(offset(RIGHT_FOOT[2:11], -x_shift, depth), fill="#a88662")

    for x, y in ((51, 423), (58, 423), (65, 424), (89, 426), (97, 426), (105, 426),
                 (150, 424), (158, 424), (166, 424), (228, 422), (236, 422), (244, 421),
                 (401, 422), (410, 422), (419, 422), (508, 421), (516, 420),
                 (525, 420), (599, 422), (608, 423), (617, 422)):
        draw.line((x, y, x + 3, y - 1), fill="#a38358")


def draw_paper(draw):
    draw.polygon(LEFT, fill="#f0ddb9", outline="#b59973")
    draw.polygon(RIGHT, fill="#f6e6c7", outline="#b59973")
    draw.line(offset(LEFT_TOP[1:-1], 0, 1), fill="#fff0ce", width=2)
    draw.line(offset(RIGHT_TOP[1:-1], 0, 1), fill="#fff4d7", width=2)
    draw.line(offset(LEFT_FOOT[2:], 0, -1), fill="#dbbc91", width=2)
    draw.line(offset(RIGHT_FOOT[:-2], 0, -1), fill="#ddc097", width=2)

    draw.line([(32, 59), (34, 87), (33, 160), (34, 248), (32, 325), (34, 369), (41, 384)],
              fill="#e2cba2", width=2)
    draw.line([(644, 64), (647, 109), (647, 174), (646, 304), (647, 361), (642, 379)],
              fill="#e5cca6", width=2)
    draw.line([(42, 69), (42, 183), (43, 228), (42, 350)], fill="#dcc29a")
    draw.line([(637, 76), (636, 129), (637, 245), (637, 329)], fill="#e6cda5")
    draw.line([(57, 393), (96, 395), (138, 392), (188, 391), (222, 390)], fill="#e6cda5")
    draw.line([(385, 392), (428, 391), (465, 392), (522, 391), (572, 391), (612, 394)], fill="#e9d0aa")

    draw.polygon([(306, 39), (337, 56), (337, 403), (308, 396), (313, 321),
                  (314, 249), (314, 177), (312, 102)], fill="#ead2aa")
    draw.polygon([(321, 46), (337, 56), (337, 403), (321, 399), (324, 318),
                  (325, 226), (324, 137)], fill="#e0c095")
    draw.polygon([(331, 52), (337, 56), (337, 403), (331, 401), (333, 296), (333, 168)], fill="#c7a177")
    draw.polygon([(342, 56), (369, 43), (365, 99), (365, 190), (365, 286),
                  (368, 397), (342, 403)], fill="#efdab4")
    draw.polygon([(342, 56), (355, 49), (352, 116), (353, 298), (355, 400), (342, 403)], fill="#ddbf94")
    draw.polygon([(342, 56), (346, 54), (346, 402), (342, 403)], fill="#c7a177")
    draw.line([(340, 55), (339, 141), (340, 231), (339, 327), (340, 403)], fill="#836448", width=3)
    draw.line([(343, 63), (343, 163), (343, 260), (343, 379)], fill="#edd1a4")
    for x, y in ((339, 84), (339, 131), (339, 187), (339, 247), (339, 306), (339, 357), (340, 390)):
        draw.point((x - 4, y - 1), fill="#8c694b")
        draw.point((x + 5, y + 2), fill="#986e52")
        draw.line([(x - 3, y), (x, y + 2), (x + 4, y + 1)], fill="#bc9470")
        draw.point((x, y + 1), fill="#f2d6a7")

    draw.polygon([(351, 402), (362, 398), (369, 404), (373, 420), (375, 436),
                  (366, 430), (360, 435), (357, 420)], fill="#834b40", outline="#533732")
    draw.polygon([(354, 404), (359, 402), (364, 430), (360, 433)], fill="#a65f4e")
    draw.line([(364, 405), (368, 421), (371, 430)], fill="#cc8a64")


def draw_paper_fibers(image):
    fibers = Image.new("RGBA", image.size)
    draw = ImageDraw.Draw(fibers)
    sample = Random(73)
    bands = ((28, 48, 75, 371, 48), (623, 649, 68, 366, 53), (60, 289, 35, 46, 57),
             (398, 618, 35, 46, 68), (52, 303, 389, 394, 58), (379, 619, 388, 393, 44),
             (76, 300, 63, 375, 71), (384, 609, 61, 377, 75))
    for x0, x1, y0, y1, count in bands:
        for _ in range(count):
            x, y = sample.randrange(x0, x1), sample.randrange(y0, y1)
            alpha = sample.randrange(10, 28)
            color = (146, 106, 72, alpha) if sample.random() > .2 else (255, 247, 215, alpha + 7)
            draw.line((x, y, x + sample.randrange(1, 4), y), fill=color)
    image.alpha_composite(fibers)


def draw_pressed_leaves(draw):
    sage = ("#727748", "#92955f", "#b6a974")
    branch(draw, [(33, 109), (34, 89), (36, 76), (39, 62), (48, 51), (60, 44), (74, 41), (96, 40)])
    leaf(draw, [(35, 93), (37, 87), (42, 81), (46, 80), (43, 86), (39, 92)],
         [(38, 90), (41, 85), (44, 82)], [(39, 89), (43, 83)], sage)
    leaf(draw, [(36, 82), (31, 80), (28, 76), (27, 70), (32, 74), (35, 77)],
         [(29, 74), (33, 77), (34, 80)], [(29, 74), (33, 79)], sage)
    leaf(draw, [(42, 60), (35, 58), (31, 53), (29, 47), (34, 49), (39, 53)],
         [(33, 51), (38, 54), (39, 57)], [(32, 51), (39, 57)], sage)
    leaf(draw, [(48, 52), (43, 47), (43, 40), (40, 34), (47, 37), (51, 43), (51, 48)],
         [(44, 37), (48, 43), (49, 47), (46, 44)], [(44, 38), (48, 47)], sage)
    leaf(draw, [(58, 45), (62, 42), (68, 43), (77, 47), (68, 49), (61, 48)],
         [(60, 45), (66, 44), (73, 46), (66, 47)], [(62, 45), (72, 46)], sage)
    leaf(draw, [(74, 41), (76, 35), (82, 31), (94, 30), (88, 35), (82, 39)],
         [(78, 38), (82, 34), (90, 31), (86, 35)], [(78, 39), (88, 33)], sage)

    branch(draw, [(610, 395), (625, 392), (635, 385), (643, 375), (646, 362)])
    leaf(draw, [(643, 377), (637, 374), (633, 368), (632, 362), (638, 367), (643, 371)],
         [(635, 366), (640, 370), (641, 374)], [(636, 367), (641, 374)], sage)
    leaf(draw, [(639, 382), (646, 377), (652, 378), (649, 382), (644, 385)],
         [(643, 382), (646, 380), (650, 379)], [(642, 383), (648, 380)], sage)
    leaf(draw, [(630, 390), (626, 385), (620, 383), (619, 386), (622, 390), (627, 392)],
         [(622, 385), (627, 387), (628, 389)], [(623, 386), (628, 390)], sage)


def journal_spread():
    image = Image.new("RGBA", SIZE)
    draw = ImageDraw.Draw(image)
    draw_cover(draw)
    draw_paper(draw)
    draw_paper_fibers(image)
    draw_pressed_leaves(draw)
    return image


def index_slip():
    image = Image.new("RGBA", (106, 34))
    draw = ImageDraw.Draw(image)
    edge = [(4, 0), (102, 0), (102, 2), (105, 4), (105, 30),
            (101, 32), (3, 33), (3, 30), (0, 29), (0, 5), (3, 4)]
    draw.polygon(edge, fill="#cfac7e", outline="#b49369")
    draw.polygon([(5, 2), (100, 2), (103, 5), (103, 28), (100, 30),
                  (5, 31), (2, 28), (2, 6)], fill="#ead3a8")
    draw.line([(6, 3), (102, 3)], fill="#f7e4be")
    draw.line([(8, 28), (28, 28), (32, 29), (99, 29)], fill="#dfbf92")
    draw.point((101, 6), fill="#b0916d")
    return image


def photo_corners():
    image = Image.new("RGBA", (76, 54))
    draw = ImageDraw.Draw(image)
    draw.rectangle((1, 1, 74, 52), outline="#b49770")
    draw.line((5, 52, 70, 52), fill="#d1b28a")
    for x, y, dx, dy in ((1, 1, 1, 1), (74, 1, -1, 1), (1, 52, 1, -1), (74, 52, -1, -1)):
        def corner(points):
            return [(x + a * dx, y + b * dy) for a, b in points]

        draw.polygon(corner([(0, 1), (1, 0), (12, 0), (11, 3), (4, 11), (0, 13)]),
                     fill="#7c6951", outline="#5f513c")
        draw.line(corner([(2, 2), (10, 2), (3, 10)]), fill="#b9a27c")
        draw.point((x + 3 * dx, y + 3 * dy), fill="#cfb78d")
    return image


def bookmark():
    image = Image.new("RGBA", (15, 42))
    draw = ImageDraw.Draw(image)
    draw.polygon([(2, 0), (13, 0), (13, 40), (7, 35), (2, 40)], fill="#8b5141", outline="#644036")
    draw.line([(4, 2), (4, 34)], fill="#c18665")
    draw.line([(11, 3), (11, 35)], fill="#744437")
    for y in range(4, 31, 5):
        draw.point((5, y), fill="#d1966e")
    return image


def scroll_track():
    image = Image.new("RGBA", (11, 24))
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((1, 0, 9, 23), 3, fill="#987e5c", outline="#876b4f")
    draw.rounded_rectangle((3, 2, 7, 21), 2, fill="#c0a079")
    draw.line((4, 5, 4, 18), fill="#b0916b")
    return image


def scroll_thumb():
    image = Image.new("RGBA", (9, 20))
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((0, 0, 8, 19), 2, fill="#77733e", outline="#625b35")
    draw.rounded_rectangle((2, 2, 6, 17), 1, fill="#9c9460")
    draw.line((2, 3, 2, 16), fill="#c0b583")
    return image


def draw_journal_assets(art=ART):
    destination = art / "UI"
    destination.mkdir(parents=True, exist_ok=True)
    for name, image in (
        ("OpenBook", journal_spread()),
        ("BookBookmark", bookmark()),
        ("JournalIndexSlip", index_slip()),
        ("JournalPhotoMount", photo_corners()),
        ("JournalScrollTrack", scroll_track()),
        ("JournalScrollThumb", scroll_thumb()),
    ):
        image.save(destination / f"{name}.png", optimize=True)


if __name__ == "__main__":
    draw_journal_assets()

