"""Slice original ImageGen plates and draw pixel UI/FX textures for Willowhaven."""
import argparse
import json
import math
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageOps
from build_book import draw_book_assets
from build_buttons import draw_button_assets
from build_parchment import draw_latest_save_parchment
from build_river_fish import draw_river_fish
from build_title import draw_title


ROOT = Path(__file__).resolve().parents[2] / "Assets/_Game/Art/MainMenu"
SIZE = (960, 540)
POINT = Image.Resampling.NEAREST


def save(image, category, name):
    folder = ROOT / category
    folder.mkdir(parents=True, exist_ok=True)
    image.save(folder / f"{name}.png", optimize=True)


def blank(width, height):
    return Image.new("RGBA", (width, height))


def environment(path):
    plate = ImageOps.fit(Image.open(path).convert("RGBA"), SIZE, method=POINT)
    # Coordinates are in the art's 960 x 540 pixel space. Each cut uses only unclaimed pixels.
    occupancy = Image.new("L", SIZE, 255)
    layout = []

    def region(group, name, vertices, category="Environment"):
        mask = Image.new("L", SIZE)
        ImageDraw.Draw(mask).polygon(vertices, 255)
        chosen = Image.fromarray(np.minimum(np.asarray(mask), np.asarray(occupancy)))
        occupancy.paste(0, mask=chosen)
        box = chosen.getbbox()
        if box is None:
            return
        part = plate.copy()
        part.putalpha(chosen)
        left, top, right, bottom = box
        save(part.crop(box), category, name)
        layout.append(dict(group=group, name=name, category=category,
                           x=left * 2, y=top * 2, w=(right-left) * 2, h=(bottom-top) * 2))

    region("River", "LilyPads", [(87,462),(175,463),(210,483),(197,514),(104,534),(86,505),(69,481)])
    region("Cave", "Crystals", [(805,404),(828,375),(840,377),(851,405),(846,421),(805,421)])
    region("Cave", "CaveEntrance", [(813,377),(842,346),(883,336),(936,331),(957,364),(959,431),
                                    (869,445),(815,421)])
    region("River", "WoodenDock", [(374,417),(468,414),(485,425),(490,464),(475,477),(369,464)])
    region("Farm", "ChickenCoop", [(590,270),(604,248),(618,241),(662,247),(681,266),
                                   (683,303),(607,310)])
    region("Farm", "Cottage", [(272,249),(304,179),(358,184),(364,155),(362,142),(383,140),
                               (401,150),(398,177),(476,155),(533,225),(557,249),(563,302),
                               (485,313),(343,312),(273,299)])
    region("Farm", "CropField", [(415,352),(448,331),(535,306),(682,301),(708,313),(693,352),
                                (610,376),(509,388),(422,373)])
    region("Farm", "Fence", [(198,296),(240,279),(287,284),(360,307),(353,330),(201,323)])
    region("Farm", "Lanterns", [(305,353),(329,347),(338,360),(338,385),(312,398)])
    region("Cave", "Rocks", [(761,391),(802,376),(817,405),(834,425),(796,441),(753,437)])
    region("Foreground", "WillowTree", [(0,0),(378,0),(376,54),(354,70),(316,134),(284,141),(243,189),
                                       (205,192),(192,223),(163,226),(152,194),(83,157),(50,186),
                                       (49,322),(85,385),(46,410),(0,396)])
    region("Foreground", "ForegroundVegetation", [(0,359),(47,370),(68,406),(97,439),(88,498),
                                                   (142,539),(0,539)])
    region("Foreground", "Flowers", [(182,402),(219,391),(259,400),(276,426),(223,444),(171,430)])
    region("Foreground", "Grass", [(644,392),(699,403),(714,428),(683,440),(632,439)])
    region("River", "WaterBase", [(0,459),(95,454),(355,445),(500,440),(640,432),(769,430),
                                 (839,434),(959,457),(959,539),(0,539)], "Water")
    region("Sky", "Sun", [(731,88),(739,82),(753,81),(766,96),(767,107),(754,114),(738,112),(728,105)],
           "Backgrounds")
    for group, name, y0, y1 in [
        ("Sky", "SkyBackground", 0, 111),
        ("Midground", "DistantMountains", 112, 155),
        ("FarBackground", "DistantForest", 156, 205),
        ("Midground", "Valley", 206, 277),
        ("Farm", "FarmGround", 278, 456),
        ("River", "Shore", 457, 539),
    ]:
        region(group, name, [(0,y0),(959,y0),(959,y1),(0,y1)], "Backgrounds")
    if occupancy.getbbox():
        raise RuntimeError("Environment slices leave uncovered pixels")
    save(plate.crop((255,128,584,357)).resize((300,209), POINT), "Backgrounds", "CottageVignette")
    (ROOT / "LandscapeLayout.json").write_text(json.dumps({"layers": layout}, indent=2), encoding="utf-8")

    y0 = 423
    water = plate.crop((0, y0, 960, 540))
    pixels = np.asarray(water).copy()
    yy, xx = np.mgrid[y0:540, :960]
    # Shore, pier, plants and rocks stay static when the water samples drift.
    shore = np.interp(xx, [0,100,360,500,640,775,845,960], [497,459,452,444,438,436,444,494])
    deep = (yy > shore) & (xx > 91) & (xx < 919)
    dock = (xx >= 369) & (xx <= 492) & (yy <= 468)
    lilies = ((xx < 210) & (yy > 466)) | ((xx > 791) & (yy > 482))
    rgb = pixels[..., :3].astype(int)
    is_water = (rgb[..., 2] + 18 > rgb[..., 1]) & ((rgb[..., 2] > rgb[..., 0] + 7) |
                                                  (rgb[..., 0] > rgb[..., 1] + 6))
    pixels[..., 3] = np.where(deep & ~dock & ~lilies & is_water, 255, 0)
    save(Image.fromarray(pixels), "Water", "WaterSurface")
    cut = (674, 308, 765, 439)
    waterfall = plate.crop(cut)
    data = np.asarray(waterfall).copy()
    rr, gg, bb = (data[..., i].astype(int) for i in range(3))
    data[..., 3] = np.where((bb > rr + 30) & (gg > rr + 16) & (bb > 122), 255, 0)
    save(Image.fromarray(data), "Water", "Waterfall")


def portraits(sheet):
    sprites = Image.open(sheet).convert("RGBA")
    split = sprites.width // 2
    for part, name, width in (
        (sprites.crop((0, 0, split, sprites.height)), "FishingCharacter", 79),
        (sprites.crop((split, 0, sprites.width, sprites.height)), "Pet", 49),
    ):
        part = part.crop(part.getchannel("A").getbbox())
        part = part.resize((width, round(part.height * width / part.width)), POINT)
        if name == "Pet":
            original = np.asarray(part).copy()
            yy, xx = np.mgrid[:part.height, :part.width]
            tail_mask = (xx < 20) & (yy >= 22) & (xx + yy > 30)
            tail_pixels = original.copy()
            tail_pixels[...,3] = np.where(tail_mask, original[...,3], 0)
            save(Image.fromarray(tail_pixels), "Characters", "PetTail")
            original[...,3] = np.where(tail_mask & (xx < 18), 0, original[...,3])
            part = Image.fromarray(original)
        save(part, "Characters", name)


def frame(name, width, height, top, bottom, edge, fine, paper=False):
    image = blank(width, height)
    draw = ImageDraw.Draw(image)
    shape = [(7,0),(width-8,0),(width-8,2),(width-4,2),(width-4,5),(width-1,5),
             (width-1,height-6),(width-4,height-6),(width-4,height-3),(width-8,height-3),
             (width-8,height-1),(7,height-1),(7,height-3),(3,height-3),(3,height-6),
             (0,height-6),(0,5),(3,5),(3,2),(7,2)]
    draw.polygon(shape, fill="#2b1816")
    draw.line([(8,2),(width-9,2),(width-5,6),(width-3,6),(width-3,height-7),
               (width-8,height-3),(8,height-3),(2,height-7),(2,6),(8,2)], fill=edge, width=2)
    for y in range(6, height-6):
        amount = (y-6)/max(1,height-13)
        grain = (1.8 if paper else 4) * math.sin(y*1.8) + 2*math.cos(y*.61)
        col = tuple(max(0,min(255, round(a*(1-amount)+b*amount+grain))) for a,b in zip(top,bottom))
        inset = 8 if y < 8 or y > height-9 else 6
        draw.line((inset,y,width-1-inset,y), fill=col)
    draw.line((11,5,width-12,5), fill=fine)
    draw.line((9,height-6,width-10,height-6), fill=fine)
    for x in (8,width-9):
        for y in (8,height-9):
            draw.point((x,y), fill="#fff0bf" if paper else "#eac07a")
            draw.point((x,y+1), fill=edge)
    save(image, "UI", name)


ICONS = {
    "Calendar": ["  #    #  "," ######## "," ##    ## "," ######## "," ## ## ## "," ##    ## "," ######## "],
    "Location": ["  ####  "," ##  ## "," ##  ## "," ###### ","  ####  ","   ##   "],
    "Clock": ["  ####  "," ##  ## "," ## # ##"," ## ## #"," ##    #","  ####  "],
    "Check": ["       ##","      ## "," #   ##  "," ## ##   ","  ###    ","   #     "],
    "Star": ["   #   ","   #   ","  ###  ","#######","  ###  ","   #   ","   #   "],
    "Leaf": ["    ####","   #####","  ##### "," ####   "," ##     ","##      "],
    "Butterfly": ["##   ##","### ###"," ##### ","  ###  "," ## ## "],
    "Chicken": ["    ##  ","   #### ","   ### #"," ###### ","######  "," ####   ","  ##    "],
}


def draw_icons():
    for name, bitmap in ICONS.items():
        width, height = max(map(len, bitmap)), len(bitmap)
        image = blank(width+4, height+4)
        draw = ImageDraw.Draw(image)
        for y,row in enumerate(bitmap, 1):
            for x,pixel in enumerate(row, 1):
                if pixel != " ":
                    draw.point((x+1,y+1), "#33201b")
                    draw.point((x-1 if x > 1 else 0,y), "#5e3829")
                    draw.point((x,y+1), "#38251a")
        for y,row in enumerate(bitmap, 1):
            for x,pixel in enumerate(row,1):
                if pixel == "#":
                    draw.point((x,y), "#fff0c0" if y < height*.55 else "#e7b870")
                if pixel == ".":
                    draw.point((x,y), "#80a354")
        save(image, "Icons" if name not in ("Butterfly","Leaf","Chicken") else "Characters", name)


def drawing():
    treatments = {
        "Banner": ((249,217,150),(219,165,99),"#a36a3e","#ffecbb"),
        "SaveSlotFrame": ((101,61,43),(59,36,31),"#a27050","#d2a16c"),
        "ModalFrame": ((73,44,37),(46,27,28),"#b68553","#e0a968"),
        "Field": ((45,31,30),(32,24,27),"#926747","#c09a63"),
        "Track": ((70,50,45),(52,33,35),"#957455","#ad8762"),
        "Knob": ((241,186,106),(191,111,58),"#e4a76b","#fff0b8"),
    }
    for name,(top,bottom,edge,fine) in treatments.items():
        height = 70 if name in ("ModalFrame","SaveSlotFrame") else 42
        frame(name, 162, height, top, bottom, edge, fine, name == "Banner")
    draw_icons()
    draw_button_assets(ROOT)
    draw_latest_save_parchment(ROOT)
    draw_book_assets(ROOT)
    draw_river_fish(ROOT)
    draw_title(ROOT)

    shade = blank(*SIZE)
    shade_data = np.asarray(shade).copy()
    y,x = np.mgrid[:540,:960]
    mask = np.maximum(0,1-np.abs((x-135)/182))*np.maximum(0,1-np.abs((y-324)/237))
    shade_data[...,0:3] = (14,12,23)
    shade_data[...,3] = np.uint8(mask*148 + np.maximum(0,(y-470)/70)*25)
    save(Image.fromarray(shade_data), "UI", "NavigationShade")

    for name, shape in {
        "Pixel": ["#"], "Star": ["  #  ","  #  ","#####","  #  ","  #  "],
        "Smoke": ["   ####  ","  ###### "," ########","#########"," ######  ","  ###    "],
        "Firefly": ["  #  "," ### ","#####"," ### ","  #  "],
        "Glint": ["  #  ","#####","  #  "],
        "Spray": ["   #    "," # ##  #","## #### "," ###### ","########"],
        "CloudWisp": ["     ####    ####    ","   #######  #####    ","  ###############   ##","######################",
                      "   ################   ","      ##  ###         "],
    }.items():
        sprite=blank(max(map(len,shape)), len(shape))
        pen=ImageDraw.Draw(sprite)
        for y,row in enumerate(shape):
            for x,pixel in enumerate(row):
                if pixel != " ":
                    pen.point((x,y), "#ffffff")
        save(sprite, "VFX", name)
    size = 96
    oy, ox = np.mgrid[:size,:size]
    radius = np.sqrt(((ox-47.5)/47.5)**2+((oy-47.5)/47.5)**2)
    art = np.full((size,size,4), 255, np.uint8)
    art[...,3] = np.uint8(np.maximum(0,1-radius)**2.1*240)
    save(Image.fromarray(art), "VFX", "Glow")

    branch = blank(31, 109)
    pen = ImageDraw.Draw(branch)
    pen.line([(13,0),(14,22),(13,40),(17,62),(16,90),(17,101)], "#554a25", 2)
    for i in range(13):
        y = i*7+5
        x = 13 + (i//4)
        side = 1 if i%2 else -1
        pen.polygon([(x,y),(x+side*6,y+1),(x+side*9,y+6),(x+side*9,y+13),
                     (x+side*5,y+11),(x+side*2,y+6)], ["#8c9a45","#698045","#bdac58"][i%3])
    save(branch, "Environment", "WillowLeaves")

    grass = blank(22, 16)
    pen = ImageDraw.Draw(grass)
    pen.polygon([(3,15),(4,7),(7,11),(9,0),(11,10),(15,4),(15,10),(21,7),(17,15)], "#667540")
    pen.line([(6,14),(9,4),(10,14),(15,6),(14,14)], "#a1a04f", 1)
    save(grass, "Environment", "GrassTuft")

    tint = np.full((136,1,4), (70,52,111,0), np.uint8)
    tint[:,0,3] = np.uint8((1-np.arange(136)/135)**1.8*145)
    save(Image.fromarray(np.repeat(tint, 8, axis=1)), "VFX", "Twilight")

    flame = blank(7, 11)
    pen = ImageDraw.Draw(flame)
    pen.polygon([(3,0),(4,4),(6,6),(6,8),(4,10),(1,9),(0,7),(2,4)], "#f9a44b")
    pen.polygon([(3,4),(5,6),(5,8),(3,9),(2,7)], "#ffedb8")
    save(flame, "VFX", "LanternFlame")

    ripple = blank(36,14)
    pen = ImageDraw.Draw(ripple)
    pen.arc((1,1,34,12), 20, 160, "#bce7f9")
    pen.arc((1,1,34,12), 208, 330, "#7fb2d1")
    save(ripple, "Water", "WaterRipple")
    bobber = blank(7,12)
    pen = ImageDraw.Draw(bobber)
    pen.rectangle((2,1,4,5), "#fff3dc")
    pen.ellipse((0,5,6,11), "#c75b4c")
    pen.line((1,6,5,6), "#f3a197")
    save(bobber, "Characters", "FishingBobber")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("landscape")
    parser.add_argument("logo", nargs="?", help="Legacy source argument. The title is now drawn by build_title.py.")
    parser.add_argument("characters")
    args = parser.parse_args()
    environment(args.landscape)
    portraits(args.characters)
    drawing()
