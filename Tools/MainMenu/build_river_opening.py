"""Draw the river opening's small sprites, fog data and original sound cues."""

from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw

from build_audio import noise, place, pluck, samples, write


ART = Path(__file__).resolve().parents[2] / "Assets/_Game/Art/MainMenu/Startup"


def cel(size):
    image = Image.new("RGBA", size)
    return image, ImageDraw.Draw(image)


def save(image, name):
    image.save(ART / f"{name}.png", optimize=True)


def interface():
    image, d = cel((36, 44))
    outline, lit, fill = "#ad8654", "#f5cc83", "#fff0b6"
    d.line([(14, 7), (14, 4), (17, 2), (20, 4), (20, 7)], lit, 2)
    d.polygon([(13, 8), (22, 8), (24, 12), (29, 16), (28, 20), (26, 21), (26, 35),
               (29, 38), (27, 40), (8, 40), (6, 38), (10, 35), (10, 21), (8, 19),
               (8, 16), (12, 12)], "#241e21", outline)
    d.line([(10, 17), (25, 17)], lit, 2)
    d.line([(11, 35), (26, 35)], lit, 2)
    d.rectangle((13, 20, 23, 33), "#805232")
    d.line([(13, 20), (13, 33)], "#d29d5f")
    d.line([(23, 20), (23, 33)], "#d29d5f")
    d.polygon([(16, 32), (15, 28), (17, 27), (18, 23), (21, 27), (22, 30), (20, 32)], lit)
    d.point((18, 29), fill)
    save(image, "LanternGlyph")

    image, d = cel((20, 22))
    d.line([(5, 5), (12, 11), (5, 17)], "#e5bf80", 2)
    d.point((12, 11), "#fff0b7")
    save(image, "NextGlyph")

    image, d = cel((184, 6))
    d.line([(0, 3), (157, 3), (174, 3)], (88, 122, 123, 173))
    d.line([(0, 3), (104, 3)], (160, 170, 142, 185))
    d.polygon([(170, 3), (173, 0), (176, 3), (173, 5)], "#c7a56e")
    d.point((181, 3), "#9b805a")
    save(image, "RiverRule")

    image, d = cel((186, 36))
    for x in range(184):
        t = x / 183
        fade = max(0, 1 - t**1.38)
        d.line([(x, 2), (x, 32)], (59, 84, 84, round(fade * 158)))
        d.point((x, 2), (159, 173, 147, round(fade * 83)))
        d.point((x, 33), (212, 176, 110, round(fade * 145)))
    d.line([(0, 3), (0, 32)], "#bc965f")
    d.line([(1, 4), (1, 31)], "#e3bb73")
    d.point((2, 3), "#f5d48f")
    d.point((2, 32), "#e7bf78")
    save(image, "LanguageGlow")

    y, x = np.mgrid[0:180, 0:350].astype(float)
    alpha = np.uint8(151 * (x / 349)**1.4 * (.79 + .18 * (y / 179)))
    shade = np.zeros((180, 350, 4), dtype=np.uint8)
    shade[:, :, :3] = (9, 21, 31)
    shade[:, :, 3] = alpha
    save(Image.fromarray(shade), "LanguageShade")


def river():
    image, d = cel((190, 37))
    d.polygon([(0, 24), (15, 22), (28, 19), (40, 19), (51, 14), (61, 13), (65, 8),
               (75, 7), (82, 9), (91, 15), (105, 16), (111, 13), (123, 15), (138, 20),
               (156, 21), (172, 25), (189, 26), (165, 28), (142, 27), (130, 31), (100, 31),
               (79, 35), (63, 31), (48, 30), (33, 27), (12, 27)], (144, 174, 183, 65))
    d.polygon([(16, 24), (38, 22), (52, 17), (63, 16), (68, 12), (78, 11), (91, 18),
               (105, 19), (115, 17), (127, 18), (139, 22), (159, 23), (171, 26), (143, 26),
               (121, 27), (107, 25), (84, 29), (68, 27), (48, 28), (37, 24)], (193, 203, 190, 105))
    d.line([(47, 21), (59, 19), (65, 17), (70, 14), (78, 14), (86, 18), (97, 20), (112, 20)],
           (218, 218, 197, 101))
    save(image, "RiverMist")

    image, d = cel((36, 6))
    d.polygon([(0, 3), (7, 3), (11, 2), (23, 2), (28, 3), (35, 3), (28, 4), (9, 4)], (177, 181, 155, 123))
    d.line([(8, 3), (15, 3), (16, 2), (24, 2), (27, 3)], (255, 240, 201, 225))
    d.line([(15, 3), (22, 3)], (223, 207, 166, 190))
    save(image, "RiverGlint")

    for name, tip in (("SwallowUp", 1), ("SwallowDown", 8)):
        image, d = cel((23, 12))
        d.line([(0, tip), (4, (tip+6)//2), (8, 6), (11, 8), (14, 6), (18, (tip+6)//2), (22, tip)],
               "#283d4c", 2)
        d.point((11, 6), "#5e7273")
        d.point((12, 9), "#283d4c")
        save(image, name)


def fog_field():
    rng = np.random.default_rng(593)

    def swell(width, height):
        grid = rng.integers(0, 256, (height, width), dtype=np.uint8)
        return np.asarray(Image.fromarray(grid).resize((480, 270), Image.Resampling.BICUBIC), dtype=float) / 255

    large, middle, fine = swell(7, 7), swell(15, 9), swell(27, 17)
    y, x = np.mgrid[0:270, 0:480].astype(float)
    band = y / 269 + .24 * x / 479
    contours = .52 + .52*(large-.5) + .20*np.sin(band*11 + (middle-.5)*2.4)
    density = .53 + .44*(middle-.5) + .18*(fine-.5)
    light = .61 + .38*(large-.5) + .11*(fine-.5) - .11*y/269
    data = np.stack((contours, density, light), axis=-1)
    save(Image.fromarray(np.uint8(255 * np.clip(data, 0, 1))), "RiverFogField")


def audio():
    t = samples(12)
    track = np.zeros((len(t), 2))
    for at, note, strength, pan in ((.32, 55, .11, -.18), (1.35, 62, .092, .13), (2.22, 69, .07, -.08),
                                    (3.38, 57, .10, -.23), (4.18, 65, .072, .14), (5.12, 72, .065, .09),
                                    (6.10, 62, .09, -.18), (7.12, 67, .06, .12), (8.32, 60, .085, -.16),
                                    (9.35, 69, .056, .16), (10.38, 62, .071, -.06)):
        place(track, pluck(note, .68, soft=True), at, pan, strength)
    current = .022*noise(t, 253, 1540) + .013*noise(t, 80, 740)
    track += np.column_stack((current, .80*current + .20*np.roll(current, 149)))
    track += np.roll(track[:, ::-1], 1032, axis=0)*.12
    envelope = np.minimum(1, np.minimum(t/.43, (12-t)/.75))
    write("Startup", "RiversideMorning", track * envelope[:, None])

    t = samples(.54)
    brass = (.53*np.sin(2*np.pi*437*t) + .15*np.sin(2*np.pi*668*t) + .09*np.sin(2*np.pi*962*t))
    brass *= np.exp(-11*t)*(1-np.exp(-197*t))
    write("Startup", "LanternChoice", .33 * brass * np.minimum(1, (.54-t)/.06))

    t = samples(1.5)
    rush = .075*noise(t, 97, 1560) + .052*noise(t, 49, 380)
    write("Startup", "RiverVeil", rush * np.sin(np.pi*t/1.5)**2)


if __name__ == "__main__":
    ART.mkdir(parents=True, exist_ok=True)
    interface()
    river()
    fog_field()
    audio()
