"""Draw the opening setup's shade, moving river light, and willow-leaf cursor."""

from math import exp, pi, sin
from pathlib import Path

from PIL import Image, ImageDraw


GAME = Path(__file__).resolve().parents[2] / "Assets/_Game"
ART = GAME / "Art/MainMenu/Startup"
CURSOR = GAME / "Resources/Greenfall/WillowCursor.png"


def setup_shade():
    width, height = 384, 216
    shade = Image.new("RGBA", (width, height))
    pixels = []
    for y in range(height):
        v = y / (height - 1)
        for x in range(width):
            u = x / (width - 1)
            falloff = exp(-abs((u - .49) / .355)**4 - abs((v - .50) / .405)**4)
            alpha = round(34 + 146 * falloff)
            pixels.append((10, 22, 31, alpha))
    shade.putdata(pixels)
    shade.save(ART / "SetupShade.png", optimize=True)


def willow_cursor():
    image = Image.new("RGBA", (32, 32))
    d = ImageDraw.Draw(image)
    d.polygon([(2, 1), (5, 2), (24, 16), (24, 19), (21, 21), (16, 20), (19, 25), (19, 28),
               (15, 30), (12, 29), (8, 22), (4, 27), (1, 26), (0, 4)], "#13202a")
    d.polygon([(2, 2), (5, 3), (22, 16), (23, 18), (21, 19), (14, 17), (17, 25), (17, 27),
               (15, 28), (13, 27), (8, 19), (4, 25), (2, 24), (1, 6)], "#516a46")
    d.polygon([(2, 2), (5, 4), (20, 15), (17, 15), (12, 13), (7, 18), (4, 23), (3, 22)], "#b1b475")
    d.line([(2, 2), (4, 3), (17, 13)], "#ffedb5")
    d.line([(3, 5), (4, 19)], "#e6cc89")
    d.line([(5, 21), (8, 15), (13, 13), (20, 17)], "#e7c987", 2)
    d.line([(11, 17), (15, 26)], "#a08f56")
    d.line([(7, 14), (8, 9)], "#748e55")
    d.line([(9, 12), (14, 13)], "#708654")
    d.point((2, 2), "#fff4c6")
    image.save(CURSOR, optimize=True)


def river_light():
    width, height = 354, 84
    light = Image.new("RGBA", (width, height))
    pixels = []
    for y in range(height):
        v = y / (height - 1)
        for x in range(width):
            u = x / (width - 1)
            wave = .49 + .105*sin(9*u + 1.1) + .055*sin(16*u - .62)
            envelope = max(0, sin(u*pi))**1.55
            mist = exp(-((v-wave) / .163)**2) * envelope
            streak = exp(-((v-wave-.035) / .025)**2) * envelope
            glimmer = max(0, sin(37*u + 3.4*v)) * envelope
            warmth = min(1, .32*mist + .65*streak + .18*glimmer)
            color = (round(107+128*warmth), round(159+52*warmth), round(166-35*warmth))
            pixels.append((*color, round(min(1, .44*mist + .25*streak*glimmer)*255)))
    light.putdata(pixels)
    draw = ImageDraw.Draw(light)
    for y, left, right, alpha in [(37, 104, 135, 66), (46, 172, 208, 107), (42, 208, 244, 100),
                                  (38, 245, 261, 83), (35, 267, 287, 64), (53, 142, 159, 58)]:
        draw.line((left, y, right, y), (248, 228, 169, alpha))
    light.save(ART / "SetupCurrent.png", optimize=True)


if __name__ == "__main__":
    ART.mkdir(parents=True, exist_ok=True)
    CURSOR.parent.mkdir(parents=True, exist_ok=True)
    setup_shade()
    river_light()
    willow_cursor()

