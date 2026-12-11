"""Draw the Greenfall Valley opening sprites on their native pixel grid."""
import math
import random
import struct
import wave
from pathlib import Path

from PIL import Image, ImageDraw


GAME = Path(__file__).resolve().parents[2] / "Assets/_Game"
ART = GAME / "Art/MainMenu/Prologue"
AUDIO = GAME / "Audio/MainMenu/Prologue"

INK, DEEP = "#252532", "#304036"
MOSS, WILLOW, RIM = "#566546", "#7d894f", "#c4b170"
HAIR, SKIN_SHADE, SKIN, LIGHT = "#5b3a32", "#b47152", "#e2a676", "#ffd396"
LEATHER, BOOT, GOLD = "#704738", "#49343b", "#e2ac65"
RUST, AMBER = "#a54d38", "#db7e48"


def blank(size):
    image = Image.new("RGBA", size)
    return image, ImageDraw.Draw(image)


def save(image, name):
    image.save(ART / f"{name}.png", optimize=True)


# All poses share the ground origin (32, 57). The right hand is drawn at the
# rope controls in MenuPrologue so the grip stays in contact on the cut.
POSES = {
    #        head     chest    left fist  right fist  rear boot  front boot   scarf ends
    "Glide": ((31, 27), (31, 43), (18, 13), (45, 14), (22, 53), (43, 53), (7, 34), (3, 40)),
    "Land":  ((31, 36), (32, 47), (19, 45), (45, 44), (20, 56), (42, 56), (9, 40), (8, 45)),
    "Reach": ((34, 27), (32, 43), (22, 46), (50, 29), (24, 56), (42, 56), (11, 39), (9, 45)),
    "Brace": ((27, 30), (29, 44), (43, 41), (47, 35), (17, 56), (39, 56), (7, 37), (6, 43)),
    "Tug":   ((24, 34), (26, 46), (40, 47), (43, 42), (15, 56), (37, 56), (5, 38), (3, 43)),
    "Wave":  ((33, 27), (32, 43), (22, 47), (49, 23), (24, 56), (39, 56), (13, 41), (12, 47)),
    "WalkA": ((32, 28), (31, 43), (20, 43), (43, 46), (22, 54), (43, 56), (10, 38), (8, 45)),
    "WalkB": ((32, 27), (31, 42), (23, 46), (39, 42), (29, 56), (34, 53), (11, 37), (8, 42)),
}


def courier(name, pose):
    (x, y), (b, c), left, right, rear, front, scarf_top, scarf_tip = pose
    image, d = blank((64, 64))

    d.polygon([(x-7,y+7), scarf_top, (scarf_top[0]-3,scarf_top[1]+3), scarf_tip,
               (scarf_tip[0]+3,scarf_tip[1]+4), (x-6,y+15)], RUST, INK)
    d.line([scarf_top,(x-12,y+10),(x-7,y+9)], AMBER, 2)
    d.line([(scarf_tip[0]+3,scarf_tip[1]+1),(x-10,y+13)], "#c05d3e")

    for (fx, fy), ox in ((rear, -4), (front, 5)):
        ankle = (fx, fy-4)
        d.line([(b+ox,c+6), ankle], INK, 10)
        d.line([(b+ox,c+6), ankle], "#6b5044", 6)
        d.polygon([(fx-5,fy-5),(fx+1,fy-5),(fx+2,fy-3),(fx+6,fy-3),(fx+7,fy-1),
                   (fx+6,fy+1),(fx-5,fy+1),(fx-6,fy-1)], BOOT, INK)
        d.line([(fx-2,fy-4),(fx+1,fy-4),(fx+3,fy-2),(fx+5,fy-2)], "#a07350")
        d.line([(fx-4,fy),(fx+5,fy)], "#322934")

    def sleeve(start, elbow, hand, back=False):
        d.line([start, elbow, hand], INK, 9, joint="curve")
        d.line([start, elbow, hand], DEEP if back else MOSS, 6, joint="curve")
        if not back:
            d.line([(start[0],start[1]-1),(elbow[0],elbow[1]-1),(hand[0]-1,hand[1]-1)], WILLOW, 2)
        hx, hy = hand
        d.polygon([(hx-2,hy-3),(hx+1,hy-3),(hx+3,hy-1),(hx+3,hy+1),(hx+1,hy+3),
                   (hx-2,hy+2),(hx-3,hy)], SKIN_SHADE, INK)
        d.line([(hx-1,hy-2),(hx+1,hy-2),(hx+2,hy-1)], SKIN)

    sleeve((b-7,c-4),(min(b-9,left[0]),(c+left[1])//2),left,True)
    d.polygon([(b-9,c-8),(b+4,c-9),(b+10,c-5),(b+10,c+3),(b+13,c+8),(b+7,c+10),
               (b-8,c+10),(b-13,c+7),(b-10,c+1)], MOSS, INK)
    d.polygon([(b-9,c-4),(b-3,c),(b-4,c+7),(b+5,c+9),(b-8,c+9),(b-12,c+6)], DEEP)
    d.line([(b+6,c-6),(b+8,c-3),(b+8,c+3),(b+10,c+6)], WILLOW, 2)
    d.line([(b-8,c-6),(b-4,c),(b+3,c+7)], LEATHER, 3)
    d.line([(b-7,c-5),(b-3,c),(b+1,c+4)], "#ae7c51")
    d.polygon([(b-11,c),(b-5,c+1),(b-2,c+5),(b-3,c+9),(b-10,c+9),(b-13,c+7),(b-13,c+2)], LEATHER, INK)
    d.line([(b-11,c+2),(b-7,c+2),(b-5,c+4),(b-10,c+4)], "#b27c58")
    d.point((b-7,c+5), GOLD)

    # Willow hood, sun facing right. The sparse stitches are cut at pixel size.
    d.polygon([(x-17,y+1),(x-17,y-6),(x-13,y-12),(x-7,y-17),(x-2,y-17),(x+1,y-19),
               (x+7,y-16),(x+13,y-12),(x+16,y-8),(x+16,y-4),(x+13,y+1),(x+12,y+7),
               (x+7,y+12),(x-5,y+13),(x-12,y+9),(x-16,y+6)], MOSS, INK)
    d.polygon([(x-16,y-4),(x-11,y-10),(x-11,y-4),(x-13,y+1),(x-9,y+6),
               (x+3,y+10),(x-4,y+12),(x-10,y+9),(x-15,y+5)], DEEP)
    d.polygon([(x-11,y-11),(x-5,y-15),(x-1,y-15),(x+1,y-18),(x+7,y-15),(x+13,y-11),
               (x+15,y-7),(x+10,y-8),(x+4,y-12),(x-5,y-12)], WILLOW)
    d.line([(x+1,y-17),(x+7,y-14),(x+12,y-11),(x+14,y-8)], RIM)
    d.point((x-7,y-12), RIM)
    d.point((x-9,y-11), RIM)
    d.line([(x-12,y-3),(x-11,y-7),(x-7,y-9),(x-4,y-9)], "#92a06a")

    d.polygon([(x-9,y-3),(x-5,y-7),(x+5,y-8),(x+11,y-6),(x+13,y-2),(x+12,y+3),
               (x+14,y+4),(x+12,y+6),(x+11,y+9),(x+6,y+11),(x-2,y+10),(x-8,y+6)], SKIN_SHADE, INK)
    d.polygon([(x-6,y-3),(x+2,y-6),(x+10,y-5),(x+12,y-2),(x+11,y+3),(x+13,y+4),
               (x+10,y+5),(x+10,y+7),(x+6,y+9),(x,y+9),(x-4,y+7)], SKIN)
    d.polygon([(x-9,y-2),(x-5,y-7),(x+5,y-8),(x+10,y-6),(x+4,y-3),(x+4,y-1),
               (x-1,y-3),(x-3,y+1),(x-5,y),(x-5,y+4),(x-8,y+3)], HAIR)
    d.line([(x-4,y-5),(x+1,y-6),(x+5,y-6)], "#8d513b")
    d.line([(x+11,y),(x+11,y+2),(x+12,y+4)], LIGHT)
    if name == "Land":
        d.line([(x+2,y+3),(x+4,y+4),(x+5,y+3)], HAIR)
        d.point((x+10,y+3), HAIR)
    else:
        d.rectangle((x+2,y+1,x+3,y+3), INK)
        d.line([(x+9,y+1),(x+9,y+3)], INK)
        d.point((x+3,y+1), LIGHT)
    d.line([(x-1,y+5),(x+1,y+5)], "#c47d60")
    d.line([(x+7,y+7),(x+8,y+7),(x+9,y+6)], HAIR)

    d.polygon([(x-8,y+8),(x-2,y+10),(x+7,y+10),(x+11,y+8),(x+10,y+13),(x+5,y+15),
               (x-4,y+14),(x-8,y+12)], RUST, INK)
    d.line([(x-6,y+10),(x-2,y+11),(x+6,y+11),(x+10,y+9)], AMBER, 2)
    d.point((x+3,y+12), GOLD)
    sleeve((b+8,c-3),((b+9+right[0])//2+2,(c+right[1])//2+1),right)
    save(image, name)


def leaf_wing():
    image, d = blank((96, 52))
    d.line([(30,25),(34,39),(37,51)], "#413337", 3)
    d.line([(73,22),(70,36),(64,50)], "#413337", 3)
    d.line([(30,24),(34,39),(37,51)], "#b49064")
    d.line([(73,22),(70,36),(64,50)], "#bd9967")
    d.polygon([(4,29),(12,25),(18,18),(29,11),(41,6),(59,3),(72,5),(86,6),(93,4),
               (88,12),(83,14),(81,21),(75,27),(63,32),(51,35),(35,35),(20,32),(11,32)], DEEP, INK)
    d.polygon([(8,29),(20,20),(31,13),(42,8),(59,5),(73,7),(89,6),(83,13),(75,14),
               (66,18),(49,21),(41,22),(23,27)], WILLOW)
    d.polygon([(12,30),(35,26),(55,21),(78,15),(82,15),(78,23),(73,27),(61,31),
               (49,33),(35,33),(25,31)], MOSS)
    d.line([(7,29),(26,26),(41,22),(58,19),(69,16),(83,12),(92,5)], "#ded38b", 2)
    for x,y,ex,ey in [(28,25,25,20),(40,22,36,12),(55,19,52,8),(69,16,66,7),
                      (28,26,36,31),(43,23,52,31),(60,19,68,26),(71,16,76,20)]:
        d.line([(x,y),((x+ex)//2,(y+ey)//2), (ex,ey)], "#a2a25e")
    d.line([(15,23),(29,14),(43,8),(55,6)], "#bdc477")
    d.line([(19,30),(33,33),(48,34),(64,31),(75,26)], "#627245")
    for x,y in ((30,25),(73,22)):
        d.rectangle((x-2,y-1,x+2,y+2), "#664d42")
        d.line([(x-1,y),(x+1,y)], "#dbb779")
    save(image, "LeafWing")


def weather():
    image, d = blank((240, 52))
    d.polygon([(1,36),(20,35),(27,29),(39,28),(46,20),(54,20),(59,14),(73,14),(78,7),
               (93,7),(97,11),(110,13),(118,19),(125,19),(133,15),(150,15),(159,20),
               (171,21),(179,27),(195,27),(195,31),(214,33),(237,35),(207,38),(193,41),
               (182,41),(168,44),(141,45),(131,49),(84,48),(64,45),(40,44),(29,41),(6,40)], (96,76,119,96))
    d.polygon([(14,36),(25,35),(29,30),(41,28),(47,21),(56,21),(63,15),(75,15),
               (80,9),(92,9),(97,13),(110,15),(118,21),(128,21),(136,17),(150,17),(160,22),
               (172,23),(182,29),(195,30),(201,34),(222,36),(205,38),(188,38),(176,41),
               (150,41),(137,44),(119,41),(88,43),(57,41),(42,38)], (157,119,146,102))
    d.polygon([(38,30),(46,24),(56,24),(65,18),(75,18),(80,12),(91,12),(96,16),(111,18),
               (116,23),(132,23),(137,20),(150,20),(158,24),(171,25),(180,31),(157,31),(151,28),
               (128,30),(110,27),(94,27),(84,25),(72,27),(61,27),(56,30)], (218,158,163,94))
    d.line([(63,18),(76,17),(81,12),(91,12),(97,16),(106,16)], (242,186,168,101), 2)
    d.line([(144,20),(150,20),(159,24),(171,25)], (239,176,164,90), 2)
    d.line([(50,44),(80,45),(92,46),(113,46)], (136,106,145,81))
    save(image, "CloudBank")

    image, d = blank((152, 19))
    d.polygon([(0,15),(19,14),(23,11),(43,11),(52,8),(72,8),(82,5),(95,5),(101,3),
               (117,3),(128,6),(139,7),(151,9),(134,11),(128,13),(106,13),(95,16),(64,17),
               (46,16),(36,18),(11,17)], (128,110,151,107))
    d.polygon([(8,15),(29,13),(47,12),(57,9),(76,9),(85,6),(102,5),(117,4),(130,7),(141,8),
               (121,10),(108,9),(94,11),(77,11),(68,14),(49,14),(43,16),(25,16)], (208,157,165,105))
    d.line([(56,11),(77,10),(86,7),(105,6),(117,5),(129,8)], (235,191,177,115))
    d.line([(32,17),(53,16),(60,17),(82,17)], (109,102,148,91))
    save(image, "MistRibbon")

    # Ordered alpha dither keeps the local text shade and the corner shade from banding.
    bayer = ((0, 8, 2, 10), (12, 4, 14, 6), (3, 11, 1, 9), (15, 7, 13, 5))
    for name, width, height in (("DuskShade",480,270),("StoryShade",217,69)):
        image, _ = blank((width,height))
        for y in range(height):
            for x in range(width):
                u, v = 2*x/(width-1)-1, 2*y/(height-1)-1
                if name == "DuskShade":
                    fade = max(0, (math.hypot(u*.95, v*.63)-.24)/.9)**1.8*121
                    color = (25,26,46)
                else:
                    fade = max(0, 1-abs(u)**3.7-abs(v)**2.15)**1.8*163
                    color = (23,27,46)
                alpha = max(0, min(255, round(fade + (bayer[y%4][x%4]-7.5)*.38))) if fade else 0
                image.putpixel((x,y), (*color,alpha))
        save(image, name)


def small_art():
    image, d = blank((42, 15))
    d.ellipse((1,3,40,13), (28,26,37,60))
    d.ellipse((5,4,36,12), (27,26,35,106))
    d.ellipse((10,5,32,11), (25,24,33,143))
    d.ellipse((14,6,28,10), (24,22,29,179))
    save(image, "FootShadow")

    image, d = blank((34, 17))
    d.polygon([(1,14),(4,10),(8,9),(11,6),(15,6),(17,10),(21,9),(25,11),(28,11),
               (33,14),(29,16),(8,16)], (144,106,84,125))
    d.line([(4,12),(8,10),(11,8),(15,8),(18,12),(24,12),(29,14)], (202,157,115,188), 2)
    d.line([(11,8),(13,7),(15,8)], (231,188,131,180))
    d.point((8,4), (221,175,118,142))
    d.point((24,8), (221,175,118,168))
    save(image, "FootDust")

    image, d = blank((6, 16))
    for y in range(16):
        d.line([(0,y),(5,y)], "#473541")
        d.line([(1,y),(4,y)], "#9c6f50")
        d.point((4,y), "#6a4d45")
        d.point((1+y%4,y), "#dbad72")
        if y%4 == 3:
            d.point((2,y), "#bc865b")
    save(image, "HempRope")

    image, d = blank((11, 14))
    d.polygon([(2,1),(8,1),(10,4),(10,9),(8,12),(6,13),(3,12),(0,9),(0,4)], "#684836", INK)
    d.line([(2,4),(4,2),(7,2),(9,4),(9,8),(7,11),(4,11)], "#c49a62", 2)
    d.polygon([(4,5),(7,5),(7,8),(6,10),(4,9)], "#342731")
    save(image, "BrassEye")

    image, d = blank((13, 8))
    d.polygon([(0,7),(3,4),(6,1),(12,0),(11,4),(8,6),(4,6)], MOSS, DEEP)
    d.line([(1,7),(6,4),(10,2)], RIM)
    d.line([(6,1),(10,1)], WILLOW)
    save(image, "LooseLeaf")

    image, d = blank((89, 18))
    d.line([(2,11),(27,11),(36,10),(47,11),(60,10),(78,10),(86,11)], (172,133,91,150))
    d.line([(27,12),(43,13),(49,11),(54,8),(62,7)], "#bc975c")
    for shape in ([(41,12),(36,9),(31,9),(34,12)], [(49,11),(49,6),(55,3),(54,7)],
                  [(53,9),(58,4),(65,5),(62,8)], [(46,13),(53,12),(59,14),(56,15)]):
        d.polygon(shape, "#9e925a")
        d.line((shape[0],shape[1],shape[2]), "#d0ad70")
    save(image, "WillowMark")


def foley():
    rate = 24000
    rand = random.Random(49)
    for name, length in (("LeafBrush", .48), ("Bootstep", .25), ("BannerKnock", .66)):
        pcm = []
        noise = 0
        for i in range(round(length*rate)):
            t = i/rate
            random_sample = rand.uniform(-1,1)
            noise = .83*noise + .17*random_sample
            if name == "LeafBrush":
                sample = (.40*noise + .055*random_sample) * math.sin(math.pi*t/length)**2
            elif name == "Bootstep":
                sample = (.45*noise + .30*math.sin(math.tau*(121*t - 170*t*t))) * math.exp(-22*t)
            else:
                wood = .36*math.sin(math.tau*108*t) + .15*math.sin(math.tau*171*t) + .11*math.sin(math.tau*264*t)
                brass = .031*math.sin(math.tau*790*t) + .017*math.sin(math.tau*1221*t)
                sample = (wood + .46*noise)*math.exp(-25*t) + brass*math.exp(-8*t)
            envelope = min(1, t/.007, (length-t)/.030)
            pcm.append(round(sample*envelope*32767))
        with wave.open(str(AUDIO / f"{name}.wav"), "wb") as sound:
            sound.setparams((1, 2, rate, 0, "NONE", "not compressed"))
            sound.writeframes(struct.pack(f"<{len(pcm)}h", *pcm))


if __name__ == "__main__":
    ART.mkdir(parents=True, exist_ok=True)
    AUDIO.mkdir(parents=True, exist_ok=True)
    for frame, pose in POSES.items():
        courier(frame, pose)
    leaf_wing()
    weather()
    small_art()
    foley()
