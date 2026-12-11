"""Draw Greenfall Valley's button faces and symbols on a fixed pixel grid."""

from dataclasses import dataclass
from pathlib import Path

from PIL import Image, ImageDraw


ART = Path(__file__).resolve().parents[2] / "Assets/_Game/Art/MainMenu"
WIDTH, HEIGHT = 164, 38
EDGE_SLICE = 13


@dataclass(frozen=True)
class Wood:
    face: str
    top: str
    bottom: str
    edge: str
    shadow: str
    grain: str
    pin: str
    light: str


# Main colors are carried by broad, untextured surfaces. Grain and joinery stay at the ends.
FACES = {
    "ButtonNormal": Wood("#51392e", "#78553f", "#38261f", "#2c1e1a", "#1e1716", "#604335", "#9b774f", "#bf9562"),
    "ButtonHover": Wood("#614231", "#b78a55", "#462b22", "#38231b", "#211716", "#71503a", "#c79d63", "#efd09a"),
    "ButtonPressed": Wood("#422d25", "#2e201c", "#785336", "#2d1e19", "#1b1414", "#4f362b", "#896443", "#b48757"),
    "ButtonSelected": Wood("#594032", "#e4bb76", "#563c29", "#3a281e", "#241b17", "#674835", "#d2a76d", "#ffe2ac"),
    "ButtonDisabled": Wood("#36322e", "#51423a", "#282420", "#29221e", "#1b1817", "#403933", "#665648", "#8b755d"),
    "ButtonGold": Wood("#644528", "#edbe76", "#422b1e", "#3d291e", "#201917", "#775434", "#c99856", "#ffe0a0"),
    "ButtonGoldHover": Wood("#7a5531", "#ffda90", "#52351f", "#49301e", "#241b18", "#885f39", "#ecb56b", "#fff0bd"),
    "ButtonGoldDown": Wood("#523822", "#51341f", "#b07945", "#39271d", "#1e1715", "#674326", "#a97a45", "#e3b473"),
    "ButtonGoldSelected": Wood("#6b4a28", "#ffda87", "#764b29", "#482f1f", "#221917", "#805834", "#eeb565", "#fff0bb"),
    "ButtonDanger": Wood("#64392f", "#946052", "#472821", "#30201b", "#1d1514", "#71463a", "#af8060", "#d1a183"),
    "ButtonDangerHover": Wood("#754235", "#c58a6b", "#582d25", "#41281f", "#231817", "#815041", "#ce9873", "#f1bea0"),
    "ButtonDangerDown": Wood("#502e28", "#35211e", "#95614e", "#351f1a", "#1d1514", "#5f3b32", "#8b6250", "#b48267"),
    "ButtonDangerFocus": Wood("#6c3e34", "#e0aa85", "#623d30", "#462b21", "#231816", "#77483c", "#cb9474", "#ffdbc0"),
}

@dataclass(frozen=True)
class Plank:
    surface: str
    light: str
    end: str
    groove: str
    grain: str


NAVIGATION_FACES = {
    "MenuPlank": Plank("#39302b", "#6d5342", "#241d1c", "#302624", "#483b33"),
    "MenuPlankHover": Plank("#534035", "#b98a5d", "#342622", "#48342d", "#664b3a"),
    "MenuPlankPressed": Plank("#352821", "#785538", "#241b19", "#2e211e", "#473428"),
    "MenuPlankSelected": Plank("#47362d", "#d4a56d", "#2d2220", "#392d27", "#554135"),
    "MenuPlankDisabled": Plank("#302c2a", "#504440", "#241f1e", "#2a2524", "#393330"),
    "MenuPlay": Plank("#dcb67d", "#f1d49a", "#9b714c", "#ba905e", "#d0a76e"),
    "MenuPlayHover": Plank("#ecc690", "#ffe2a9", "#ab7a50", "#c79d67", "#deba80"),
    "MenuPlayPressed": Plank("#cda16b", "#dcba84", "#8f6446", "#a67e52", "#c29460"),
    "MenuPlaySelected": Plank("#e7c28a", "#ffe5b5", "#aa7b54", "#bc8b5b", "#dab278"),
}

MARKS = {
    "Continue": [
        "....H........",
        "....HH.......",
        "....HCH......",
        "....HCCCH....",
        "....HCCCCCH..",
        "....HCCCCCCS.",
        "....HCCCCCS..",
        "....HCCCS....",
        "....HCS......",
        "....HS.......",
        "....S........",
    ],
    "Load": [
        "..HHHHHHHHHH...",
        ".HCCCCCCCCCCS..",
        ".HC.....HCCCS..",
        ".HC.....HCCCS..",
        ".HCHHHH.HCCCS..",
        ".HCCCCCCCCCCS..",
        ".HCHHHHHHHHCS..",
        ".HC.......HCS..",
        ".HC.HHHHH.HCS..",
        ".HC.......HCS..",
        ".HCCCCCCCCCCS..",
        "..SSSSSSSSSS...",
    ],
    "Settings": [
        "......HHH......",
        "......HCCH.....",
        "..HHHHCCCCHHH..",
        "..HCCCCCCCCCS..",
        "..HCCCCCCCCCS..",
        "HHCCCCC.HCCCCSS",
        "HCCCC...HHCCCCS",
        "HCCCC...HHCCCCS",
        "SSCCCHHHCCCCCSS",
        "..SCCCCCCCCCS..",
        "..SCCCCCCCCCS..",
        "..SSSSCCCCSSS..",
        "......SCSS.....",
        "......SSS......",
    ],
    "Exit": [
        ".......HCC.......",
        ".......HCC.......",
        "....HH.HCC.CC....",
        "...HH..HCC..CC...",
        "..HH...HCC...CS..",
        "..HC...HCC...CS..",
        "..HC.........CS..",
        "..HC.........CS..",
        "...CC.......CS...",
        "....CC.....CS....",
        ".....CCCCCCS.....",
        "......SSSSS......",
    ],
    "Delete": [
        "......HHH......",
        ".....HCCCS.....",
        "..HHHHHHHHHHH..",
        "..HCCCCCCCCCS..",
        "....H.C.C.S....",
        "....H.C.C.S....",
        "....H.C.C.S....",
        "....H.C.C.S....",
        "....H.C.C.S....",
        "....HCCCCCS....",
        ".....SSSSS.....",
    ],
    "Arrow": [
        "....H......",
        ".....HC....",
        "......HC...",
        ".......HC..",
        "........HC.",
        ".......CS..",
        "......CS...",
        ".....CS....",
        "....S......",
    ],
    "Traveler": [
        "......HHH......",
        ".....HCCCS.....",
        "....HCCCCCS....",
        "...HHHHHHHHS...",
        ".....HCCH......",
        ".....HCCS......",
        "......SS.......",
        "....HHHHHHS....",
        "...HCCCCCCCS...",
        "..HCCCCCCCCCS..",
        "..SSSSSSSSSSS..",
    ],
}

NAVIGATION_MARKS = {
    "Sprout": [
        "..........gggg..",
        "..ggg....gmmmg..",
        ".gmmmg..gmmgmg..",
        ".gmgmmggmmgmg...",
        "..gmmggmmggg....",
        "...ggggggg......",
        "......gg........",
        "......gm........",
        "......gm........",
        "......gm........",
        ".....ggg........",
    ],
    "MenuJournal": [
        "...HHHHHHHHHH..",
        "..SCCCCCCCCCHS.",
        "..SCHHHHHHHCHS.",
        "..SCHCCLLLHCHS.",
        "..SCHCCLGLHCHS.",
        "..SCHCCLGLHCHS.",
        "..SCHCCL.LHCHS.",
        "..SCHCCCCCHCHS.",
        "..SCHHHHHHHCHS.",
        "..SCCCCCCCCCHS.",
        "..SHHHHHHHHHHS.",
        "...SSSSSSSSSS..",
    ],
    "MenuDoor": [
        "..HHHHHHHH.....",
        "..HCCCCCCH.....",
        "..HCSCCCCH.....",
        "..HCSCCCCH.H...",
        "..HCSCSCCH..H..",
        "..HCSCHHCH...H.",
        "..HCSCCSCHHHHHH",
        "..HCSCSCSH...S.",
        "..HCSCCCSH..S..",
        "..HCSCCCSH.S...",
        "..HCCCCCSH.....",
        "..SSSSSSSS.....",
    ],
}

INKS = {
    "H": "#fff0ca",
    "C": "#dfbd8c",
    "S": "#aa7b58",
    "L": "#cbd48e",
    "G": "#9cb06e",
    "g": "#354632",
    "m": "#64734a",
}


def chamfer(left, top, right, bottom):
    return [
        (left + 4, top), (right - 4, top), (right - 4, top + 1),
        (right - 2, top + 1), (right - 2, top + 3), (right, top + 3),
        (right, bottom - 3), (right - 2, bottom - 3), (right - 2, bottom - 1),
        (right - 4, bottom - 1), (right - 4, bottom), (left + 4, bottom),
        (left + 4, bottom - 1), (left + 2, bottom - 1), (left + 2, bottom - 3),
        (left, bottom - 3), (left, top + 3), (left + 2, top + 3),
        (left + 2, top + 1), (left + 4, top + 1),
    ]


def end_grain(draw, first, direction, wood):
    def stroke(y, coordinates, color):
        draw.line([(first + direction * x, y + dy) for x, dy in coordinates], color)

    stroke(9, [(0, 1), (2, 1), (4, 0), (7, 0)], wood.grain)
    stroke(13, [(0, 0), (1, 0), (4, 1), (6, 1)], wood.grain)
    stroke(23, [(0, 0), (3, 0), (5, -1)], wood.grain)
    stroke(27, [(0, 0), (1, 1), (3, 1), (6, 0), (7, 0)], wood.grain)

    nail = first + direction
    for y in (8, 27):
        draw.point((nail, y), wood.light)
        draw.point((nail, y + 1), wood.pin)
        draw.point((nail + direction, y + 1), wood.pin)
        draw.point((nail + direction, y + 2), wood.bottom)


def finish_plate(wood):
    image = Image.new("RGBA", (WIDTH, HEIGHT))
    draw = ImageDraw.Draw(image)
    draw.polygon(chamfer(0, 2, WIDTH - 1, HEIGHT - 1), fill=wood.shadow)
    draw.polygon(chamfer(0, 0, WIDTH - 1, HEIGHT - 4), fill=wood.edge)
    draw.polygon(chamfer(2, 1, WIDTH - 3, HEIGHT - 6), fill=wood.bottom)
    draw.polygon(chamfer(2, 1, WIDTH - 3, HEIGHT - 9), fill=wood.top)
    draw.polygon(chamfer(4, 4, WIDTH - 5, HEIGHT - 10), fill=wood.face)
    draw.line((EDGE_SLICE - 2, 6, WIDTH - EDGE_SLICE + 1, 6), fill=wood.grain)
    draw.line((EDGE_SLICE - 2, HEIGHT - 12, WIDTH - EDGE_SLICE + 1, HEIGHT - 12), fill=wood.bottom)
    draw.line([(17, 9), (38, 9), (45, 10), (53, 10)], fill=wood.grain)
    draw.line([(101, 11), (117, 11), (124, 9), (143, 9)], fill=wood.grain)
    draw.line([(21, 22), (38, 22), (44, 21), (58, 21)], fill=wood.grain)
    draw.line([(88, 22), (111, 22), (122, 24), (146, 24)], fill=wood.grain)
    end_grain(draw, 5, 1, wood)
    end_grain(draw, WIDTH - 6, -1, wood)
    return image


def navigation_plank(wood, primary, pressed=False, selected=False):
    width, height = (270, 48) if primary else (270, 42)
    image = Image.new("RGBA", (width, height))
    draw = ImageDraw.Draw(image)
    left, right = (2, width - 3) if primary else (8, width - 9)
    top = (3 if primary else 5) + int(pressed)
    bottom = height - (6 if primary else 7) + int(pressed)

    # The cuts at each end follow the grain, with a shallow bevel across the upper edge.
    edge = [(left + 9, top), (right - 14, top), (right - 14, top + 1),
            (right - 6, top + 1), (right - 6, top + 3), (right - 2, top + 3),
            (right - 2, top + 7), (right, top + 7), (right, bottom - 6),
            (right - 3, bottom - 6), (right - 3, bottom - 2), (right - 10, bottom - 2),
            (right - 10, bottom), (left + 13, bottom), (left + 13, bottom - 1),
            (left + 5, bottom - 1), (left + 5, bottom - 3), (left + 2, bottom - 3),
            (left + 2, bottom - 8), (left, bottom - 8), (left, top + 7),
            (left + 3, top + 7), (left + 3, top + 3), (left + 9, top + 3)]
    draw.polygon([(x, y + 4) for x, y in edge], fill="#181716")
    draw.polygon([(x, y + 2) for x, y in edge], fill=wood.end)
    draw.polygon(edge, fill=wood.surface)
    draw.line(edge[:8], fill=wood.light)
    draw.line(edge[8:20], fill=wood.groove)

    draw.line([(left + 3, top + 11), (left + 10, top + 11),
               (left + 15, top + 8), (left + 39, top + 8)], fill=wood.grain)
    draw.line([(left + 4, bottom - 5), (left + 14, bottom - 5),
               (left + 21, bottom - 8), (left + 42, bottom - 8)], fill=wood.grain)
    draw.line([(right - 41, top + 9), (right - 20, top + 9),
               (right - 12, top + 12), (right - 4, top + 12)], fill=wood.grain)
    draw.line([(right - 26, bottom - 8), (right - 17, bottom - 10),
               (right - 9, bottom - 9), (right - 6, bottom - 7)], fill=wood.grain)
    draw.line([(right - 21, bottom - 7), (right - 16, bottom - 8),
               (right - 12, bottom - 7)], fill=wood.groove)
    if selected:
        draw.line(edge[7:13], fill=wood.light)
        draw.line(edge[18:] + edge[:2], fill=wood.light)
    return image


def draw_symbol(rows):
    # Give every icon the same nominal dimensions so equal UI rects have equal optical scale.
    image = Image.new("RGBA", (20, 18))
    draw = ImageDraw.Draw(image)
    left = (image.width - max(map(len, rows))) // 2
    top = (image.height - len(rows) - 1) // 2
    for y, row in enumerate(rows, top):
        for x, swatch in enumerate(row, left):
            if swatch != ".":
                draw.point((x, y + 1), "#281c1a")
    for y, row in enumerate(rows, top):
        for x, swatch in enumerate(row, left):
            if swatch != ".":
                draw.point((x, y), INKS[swatch])
    return image


def draw_audio_symbol(muted):
    image = Image.new("RGBA", (20, 18))
    draw = ImageDraw.Draw(image)
    speaker = [(1, 6), (4, 6), (8, 2), (10, 2), (10, 14), (8, 14), (4, 10), (1, 10)]
    draw.polygon(speaker, fill="#dfbd8c", outline="#ac7d54")
    draw.line([(1, 6), (4, 6), (8, 2), (9, 2)], fill="#fff0ca")
    draw.line((2, 7, 4, 7), fill="#fce7b4")
    draw.line((9, 3, 9, 12), fill="#eace9c")
    if muted:
        draw.line((12, 5, 18, 11), fill="#f4a388", width=2)
        draw.line((18, 5, 12, 11), fill="#f4a388", width=2)
        draw.line((12, 5, 14, 7), fill="#ffcfab")
        draw.line((16, 7, 18, 5), fill="#ffcfab")
    else:
        draw.line([(12, 5), (14, 7), (14, 9), (12, 11)], fill="#dfbd8c", width=2)
        draw.line([(15, 2), (17, 4), (18, 6), (18, 10), (17, 12), (15, 14)], fill="#eace9c", width=2)
        draw.point((15, 2), fill="#fff0ca")
        draw.point((12, 5), fill="#fff0ca")

    result = Image.new("RGBA", image.size)
    shadow = Image.new("RGBA", image.size, "#281c1a")
    shadow.putalpha(image.getchannel("A"))
    result.alpha_composite(shadow, (0, 1))
    result.alpha_composite(image)
    return result


def draw_navigation_assets(art=ART):
    for name, wood in NAVIGATION_FACES.items():
        navigation_plank(wood, name.startswith("MenuPlay"), name.endswith("Pressed"),
                         name.endswith("Selected")).save(art / "UI" / f"{name}.png", optimize=True)
    for name, rows in NAVIGATION_MARKS.items():
        draw_symbol(rows).save(art / "Icons" / f"{name}.png", optimize=True)


def draw_navigation_glows(art=ART):
    width, height = 128, 32
    states = {
        "MenuTextHover": ((222, 244, 225), 45),
        "MenuTextPressed": ((247, 212, 156), 23),
        "MenuTextSelected": ((255, 224, 174), 50),
    }
    for name, (color, opacity) in states.items():
        image = Image.new("RGBA", (width, height), (*color, 0))
        pixels = image.load()
        for y in range(height):
            vertical = (y + .5) / height * 2 - 1
            for x in range(width):
                horizontal = (x + .5) / width * 2 - 1
                falloff = max(0, 1 - horizontal**2 - vertical**2)
                pixels[x, y] = (*color, round(opacity * falloff**3))
        image.save(art / "UI" / f"{name}.png", optimize=True)


def draw_button_assets(art=ART):
    for folder in ("UI", "Icons"):
        (art / folder).mkdir(parents=True, exist_ok=True)
    for name, wood in FACES.items():
        finish_plate(wood).save(art / "UI" / f"{name}.png", optimize=True)
    for name, rows in MARKS.items():
        draw_symbol(rows).save(art / "Icons" / f"{name}.png", optimize=True)
    for name, muted in (("Sound", False), ("Mute", True)):
        draw_audio_symbol(muted).save(art / "Icons" / f"{name}.png", optimize=True)
    draw_navigation_assets(art)
    draw_navigation_glows(art)


if __name__ == "__main__":
    draw_button_assets()
