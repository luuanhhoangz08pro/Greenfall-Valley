"""Draw the journal, travel stationery, settings board and photo mounts."""

from math import hypot
from pathlib import Path

from PIL import Image, ImageDraw

from build_journal import draw_journal_assets
from build_parchment import MATURE_LEAF, YOUNG_LEAF, branch, leaf


ART = Path(__file__).resolve().parents[2] / "Assets/_Game/Art/MainMenu"


def offset(points, x, y):
    return [(px + x, py + y) for px, py in points]


def paper_field():
    image = Image.new("RGBA", (106, 34))
    draw = ImageDraw.Draw(image)
    draw.polygon([(3, 0), (102, 0), (105, 3), (105, 30), (102, 33), (3, 33), (0, 30), (0, 3)],
                 fill="#bb9365")
    draw.rectangle((2, 2, 103, 30), fill="#e0bd88")
    draw.rectangle((3, 3, 102, 29), fill="#f2d8a5")
    draw.line((5, 29, 101, 29), fill="#fff0c2")
    return image


def photo_mount():
    image = Image.new("RGBA", (76, 54))
    draw = ImageDraw.Draw(image)
    draw.rectangle((0, 0, 75, 53), outline="#79563c", width=2)
    draw.rectangle((2, 2, 73, 51), outline="#d3ad77", width=2)
    for x, y, sx, sy in ((1, 1, 1, 1), (74, 1, -1, 1), (1, 52, 1, -1), (74, 52, -1, -1)):
        draw.polygon([(x, y), (x + 12 * sx, y), (x, y + 12 * sy)], fill="#694b35")
        draw.line([(x + 2 * sx, y + 9 * sy), (x + 9 * sx, y + 2 * sy)], fill="#be9464")
    return image


def travel_letter():
    image = Image.new("RGBA", (652, 404))
    draw = ImageDraw.Draw(image)
    sheet = [(23, 20), (570, 13), (630, 51), (634, 375), (616, 386), (23, 391), (16, 379), (14, 33)]
    draw.polygon(offset(sheet, 0, 7), fill="#362624")
    draw.polygon(offset(sheet, 2, 3), fill="#ad774f", outline="#664733", width=2)
    draw.polygon(sheet, fill="#f3e0b9", outline="#b8885b", width=2)
    draw.polygon([(570, 14), (630, 51), (577, 55), (563, 41)], fill="#d7ae7a", outline="#bd8a5a")
    draw.line([(571, 16), (578, 40), (628, 51)], fill="#fff0cc", width=2)
    draw.line([(22, 35), (24, 367), (28, 379), (170, 381), (285, 379), (553, 378)], fill="#d6b085")
    draw.line([(25, 28), (155, 26), (314, 23), (554, 23)], fill="#fff1ca")
    draw.line([(179, 31), (370, 29), (530, 30)], fill="#ead2a8")
    for x, y in ((30, 60), (37, 177), (44, 351), (76, 368), (603, 332), (610, 346), (546, 366)):
        draw.line((x, y, x + 3, y + 1), fill="#c6a37a")
    return image


def vine_leaf(draw, base, tip, width, palette):
    dx, dy = tip[0] - base[0], tip[1] - base[1]
    length = hypot(dx, dy)

    def point(along, across):
        return (round(base[0] + along * dx - across * dy * width / length),
                round(base[1] + along * dy + across * dx * width / length))

    leaf(draw,
         [base, point(.24, -.65), point(.53, -1), point(.79, -.72), tip,
          point(.73, .36), point(.48, .61), point(.23, .42)],
         [point(.19, -.09), point(.43, -.67), point(.69, -.69), point(.86, -.28),
          point(.54, -.15), point(.34, .02)],
         [point(.21, -.03), point(.48, -.18), point(.76, -.19)], palette)


def draw_board_vines(draw):
    stems = (
        [(13, 165), (16, 148), (21, 126), (20, 105), (15, 83), (16, 63),
         (22, 47), (31, 34), (47, 27), (69, 23), (94, 25), (116, 28),
         (138, 25), (164, 20), (187, 21), (205, 25), (221, 22), (235, 23),
         (239, 27), (237, 31), (232, 31), (229, 28)],
        [(20, 104), (27, 92), (32, 76), (31, 65)],
        [(52, 26), (62, 18), (77, 13), (93, 14), (104, 17)],
        [(128, 26), (140, 31), (154, 32), (167, 29), (175, 25)],
        [(475, 391), (500, 391), (528, 396), (554, 395), (577, 389),
         (601, 387), (625, 390), (646, 389), (663, 380), (672, 365),
         (674, 345), (668, 322), (668, 304), (672, 284), (675, 265),
         (673, 247), (667, 229), (670, 214), (677, 207)],
        [(548, 396), (560, 403), (580, 407), (596, 404)],
        [(620, 390), (632, 398), (650, 401), (664, 397), (671, 388)],
        [(673, 350), (664, 340), (658, 328), (659, 317)],
        [(674, 276), (681, 264), (684, 250), (680, 239)],
    )
    for points in stems:
        draw.line(offset(points, 1, 2), fill="#382f25", width=4)
        branch(draw, points)

    leaves = (
        ((15, 148), (4, 131), 3, MATURE_LEAF),
        ((20, 133), (38, 114), -6, YOUNG_LEAF),
        ((21, 119), (5, 97), 6, MATURE_LEAF),
        ((27, 92), (46, 74), 6, MATURE_LEAF),
        ((16, 84), (7, 65), 4, YOUNG_LEAF),
        ((31, 73), (39, 53), -5, YOUNG_LEAF),
        ((19, 57), (8, 39), 5, MATURE_LEAF),
        ((25, 43), (24, 18), 7, YOUNG_LEAF),
        ((34, 32), (49, 43), 6, MATURE_LEAF),
        ((43, 28), (47, 7), -7, YOUNG_LEAF),
        ((61, 19), (67, 4), 5, MATURE_LEAF),
        ((77, 24), (101, 31), -5, MATURE_LEAF),
        ((96, 15), (114, 9), 4, YOUNG_LEAF),
        ((118, 27), (137, 12), -6, MATURE_LEAF),
        ((145, 31), (164, 35), 3, YOUNG_LEAF),
        ((170, 20), (190, 7), 5, MATURE_LEAF),
        ((194, 22), (213, 31), -5, YOUNG_LEAF),
        ((213, 24), (232, 17), 3, MATURE_LEAF),
        ((494, 391), (477, 382), 4, MATURE_LEAF),
        ((523, 395), (498, 406), -5, YOUNG_LEAF),
        ((537, 396), (513, 381), 6, MATURE_LEAF),
        ((561, 403), (547, 411), 3, MATURE_LEAF),
        ((572, 390), (547, 377), -6, YOUNG_LEAF),
        ((584, 407), (602, 410), 3, MATURE_LEAF),
        ((605, 388), (582, 375), 6, MATURE_LEAF),
        ((635, 399), (614, 410), -6, YOUNG_LEAF),
        ((643, 390), (618, 375), 8, YOUNG_LEAF),
        ((662, 398), (678, 402), 4, MATURE_LEAF),
        ((667, 374), (686, 383), 6, YOUNG_LEAF),
        ((673, 358), (688, 342), -6, MATURE_LEAF),
        ((665, 343), (644, 331), 7, YOUNG_LEAF),
        ((658, 328), (651, 306), -5, MATURE_LEAF),
        ((668, 316), (685, 296), 6, YOUNG_LEAF),
        ((670, 292), (651, 273), 6, MATURE_LEAF),
        ((681, 262), (687, 245), 3, MATURE_LEAF),
        ((673, 250), (652, 233), -6, YOUNG_LEAF),
        ((668, 224), (658, 206), 5, MATURE_LEAF),
        ((674, 211), (686, 205), 3, YOUNG_LEAF),
    )
    for base, tip, width, palette in leaves:
        vine_leaf(draw, base, tip, width, palette)


def settings_board():
    image = Image.new("RGBA", (690, 415))
    draw = ImageDraw.Draw(image)
    border = [(25, 14), (665, 14), (683, 30), (683, 382), (672, 401),
              (653, 406), (37, 406), (16, 399), (7, 381), (7, 34)]
    draw.polygon(offset(border, 0, 5), fill="#22181c")
    draw.polygon(border, fill="#463226", outline="#281d1b", width=3)
    draw.polygon([(28, 22), (661, 22), (675, 34), (675, 381), (665, 394),
                  (649, 398), (40, 398), (23, 391), (15, 379), (15, 35)], fill="#765239")
    draw.line([(28, 25), (658, 25), (673, 35)], fill="#c49562", width=2)
    face = [(33, 37), (656, 37), (666, 46), (666, 372), (656, 384),
            (33, 384), (24, 373), (24, 46)]
    draw.polygon(face, fill="#354638", outline="#2a3027", width=3)
    draw.line(face[2:7], fill="#4d6049", width=2)
    draw.line([(34, 46), (175, 46), (186, 45), (252, 45)], fill="#435444")
    draw.line([(442, 375), (539, 375), (547, 374), (651, 374)], fill="#465946")
    draw.line([(346, 98), (346, 331)], fill="#29362c", width=2)
    draw.line([(347, 102), (347, 327)], fill="#51634a")
    for x, y in ((29, 32), (661, 32), (29, 389), (661, 389)):
        draw.ellipse((x - 4, y - 4, x + 4, y + 4), fill="#33271f")
        draw.ellipse((x - 3, y - 4, x + 3, y + 2), fill="#b28a54")
        draw.line((x - 1, y - 1, x + 2, y - 1), fill="#735537")
    draw_board_vines(draw)
    return image


def paper_notice():
    image = Image.new("RGBA", (368, 205))
    draw = ImageDraw.Draw(image)
    outline = [(10, 14), (345, 9), (359, 19), (361, 176), (343, 192),
               (14, 197), (7, 186), (6, 25)]
    draw.polygon(offset(outline, 0, 5), fill="#302021")
    draw.polygon(outline, fill="#e4c08a", outline="#936745", width=2)
    draw.polygon([(13, 17), (345, 13), (354, 22), (357, 177), (341, 187),
                  (15, 193), (11, 184), (10, 27)], fill="#f4e0b8", outline="#e3be8a")
    draw.line([(15, 22), (132, 20), (338, 17)], fill="#fff2cd")
    draw.polygon([(341, 188), (344, 177), (356, 176)], fill="#c99866")
    draw.line([(15, 182), (149, 181), (297, 178)], fill="#ddba8e")
    return image


def loading_board():
    image = Image.new("RGBA", (460, 138))
    draw = ImageDraw.Draw(image)
    rim = [(13, 5), (443, 5), (456, 15), (456, 120), (445, 130),
           (16, 130), (5, 120), (5, 16)]
    draw.polygon(offset(rim, 0, 5), fill="#1c1517")
    draw.polygon(rim, fill="#473027", outline="#291d1d", width=2)
    draw.line([(15, 9), (441, 9), (452, 17)], fill="#bd925f", width=2)
    draw.polygon([(17, 14), (440, 14), (447, 20), (447, 114), (440, 121),
                  (19, 121), (13, 114), (13, 21)], fill="#3a3329", outline="#29251f", width=2)
    draw.line([(19, 119), (437, 119), (444, 114)], fill="#78583f")
    draw.line([(108, 25), (108, 108)], fill="#29241f", width=2)
    draw.line([(109, 29), (109, 104)], fill="#62513b")
    for x, y in ((13, 18), (446, 18), (13, 115), (446, 115)):
        draw.rectangle((x - 2, y - 2, x + 2, y + 2), fill="#291e1b")
        draw.line((x - 1, y - 1, x + 1, y - 1), fill="#ac8556")
        draw.point((x, y), fill="#775539")
    draw.line([(123, 21), (208, 21), (216, 22), (270, 22)], fill="#514331")
    draw.line([(321, 114), (392, 114), (398, 113), (429, 113)], fill="#554631")

    # The lantern silhouette and glass are on the same pixel grid as the wood.
    draw.ellipse((33, 36, 95, 100), fill="#493b2a")
    draw.ellipse((42, 43, 86, 92), fill="#5b482e")
    draw.line([(55, 39), (55, 31), (59, 27), (68, 27), (73, 32), (73, 39)], fill="#221b19", width=4)
    draw.line([(56, 33), (60, 28), (67, 28), (71, 32)], fill="#bc8c53", width=2)
    draw.polygon([(45, 46), (51, 39), (76, 39), (83, 46), (79, 52), (49, 52)],
                 fill="#a67443", outline="#2a211d", width=2)
    draw.line([(49, 46), (59, 41), (74, 41), (79, 45)], fill="#e8b77a", width=2)
    draw.polygon([(49, 51), (79, 51), (76, 84), (52, 84)], fill="#d38942", outline="#30231c", width=3)
    draw.polygon([(55, 54), (72, 54), (73, 79), (54, 79)], fill="#efad55")
    draw.polygon([(62, 74), (59, 70), (60, 66), (65, 58), (66, 64), (70, 69), (68, 74)], fill="#ffe6a6")
    draw.line([(52, 54), (55, 82)], fill="#543721", width=3)
    draw.line([(75, 54), (72, 82)], fill="#543721", width=3)
    draw.polygon([(49, 81), (77, 81), (82, 88), (77, 93), (50, 93), (46, 88)],
                 fill="#815636", outline="#2a211d", width=2)
    draw.line([(51, 85), (76, 85)], fill="#d5a36a", width=2)

    draw.polygon([(132, 93), (433, 93), (436, 96), (436, 105), (433, 108),
                  (132, 108), (130, 105), (130, 96)], fill="#241d1a", outline="#805c40", width=2)
    draw.line((135, 106, 431, 106), fill="#523b2b")
    return image


def loading_fill():
    image = Image.new("RGBA", (297, 9), "#b8844e")
    draw = ImageDraw.Draw(image)
    draw.line((0, 0, 296, 0), fill="#ebc383")
    draw.line((0, 1, 296, 1), fill="#d6a969")
    draw.line((0, 8, 296, 8), fill="#8d5f38")
    return image


def draw_journey_loading_shade(art=ART):
    shade = Image.new("RGBA", (8, 128))
    draw = ImageDraw.Draw(shade)
    for y in range(shade.height):
        strength = (y / (shade.height - 1)) ** 1.65
        draw.line((0, y, shade.width - 1, y), fill=(7, 13, 20, round(225 * strength)))
    destination = art / "VFX" / "JourneyLoadingShade.png"
    destination.parent.mkdir(parents=True, exist_ok=True)
    shade.save(destination, optimize=True)


def latest_save_paper():
    image = Image.new("RGBA", (258, 131))
    draw = ImageDraw.Draw(image)
    cover = [(9, 2), (246, 2), (255, 10), (255, 120), (246, 127),
             (12, 127), (4, 121), (2, 12)]
    draw.polygon(offset(cover, 0, 3), fill="#30201e")
    draw.polygon(cover, fill="#80543a", outline="#523528", width=2)
    draw.line([(13, 5), (242, 5), (251, 12)], fill="#c39261", width=2)
    draw.polygon([(11, 7), (245, 6), (252, 12), (252, 116), (243, 124),
                  (15, 123), (7, 117), (7, 15)], fill="#d1a374")
    draw.polygon([(13, 8), (244, 8), (250, 13), (250, 114), (241, 121),
                  (16, 121), (9, 115), (9, 15)], fill="#f5e2bc", outline="#ead0a0")
    draw.line([(15, 10), (119, 10), (212, 11), (240, 10)], fill="#fff1ce")
    draw.line([(12, 21), (12, 64), (13, 108)], fill="#faebc7")
    draw.line([(18, 118), (87, 118), (110, 117), (172, 118), (232, 117)], fill="#e2be92")
    draw.polygon([(241, 121), (242, 114), (250, 114)], fill="#c59768")
    for x, y, length in ((18, 14, 5), (20, 113, 6), (72, 114, 10), (192, 114, 8), (229, 15, 8), (241, 94, 4)):
        draw.line((x, y, x + length, y + 1), fill="#dfc194")
    return image


def empty_save_stamp(image):
    draw = ImageDraw.Draw(image)
    draw.ellipse((22, 49, 62, 89), fill="#e7cda3", outline="#bd986d")
    draw.ellipse((24, 51, 60, 87), outline="#f6e5c0")
    draw.line([(42, 81), (42, 71), (45, 64), (49, 60)], fill="#827d50", width=2)
    draw.polygon([(43, 72), (37, 70), (32, 63), (37, 63), (42, 66)], fill="#817c4e", outline="#716b47")
    draw.polygon([(43, 68), (46, 62), (53, 59), (51, 64), (47, 68)], fill="#8b8753", outline="#716b47")
    draw.line((37, 66, 41, 69), fill="#aca477")
    draw.line((46, 66, 50, 62), fill="#aca477")
    draw.line((35, 81, 49, 81), fill="#ad9470")


def draw_book_assets(art=ART):
    ui = art / "UI"
    ui.mkdir(parents=True, exist_ok=True)
    draw_journey_loading_shade(art)
    draw_journal_assets(art)
    save_paper = latest_save_paper()
    empty_paper = save_paper.copy()
    empty_save_stamp(empty_paper)
    for name, image in (
        ("BookField", paper_field()),
        ("BookPhotoMount", photo_mount()),
        ("JourneyLetter", travel_letter()),
        ("SettingsBoard", settings_board()),
        ("PaperNotice", paper_notice()),
        ("LoadingBoard", loading_board()),
        ("LoadingFill", loading_fill()),
        ("LatestSaveCard", save_paper),
        ("LatestSaveEmpty", empty_paper),
    ):
        image.save(ui / f"{name}.png", optimize=True)


if __name__ == "__main__":
    draw_book_assets()
