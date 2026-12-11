"""Draw the Willowhaven save card and its willow corners on a pixel grid."""

from pathlib import Path

from PIL import Image, ImageDraw


SIZE = (198, 126)
ART = Path(__file__).resolve().parents[2] / "Assets/_Game/Art/MainMenu"

WOOD_SHADOW = "#2b201d"
WOOD_OUTLINE = "#583a2c"
WOOD_FACE = "#a6754e"
WOOD_LIGHT = "#d6a972"

PAPER_EDGE = "#d6aa78"
PAPER_LIGHT = "#fae5bb"
PAPER = "#efd6ab"

STEM_SHADOW = "#3b3d24"
STEM_LIGHT = "#ac8d50"
LEAF_OUTLINE = "#2d3625"
MATURE_LEAF = ("#4c5a31", "#6f7e42", "#a3a460")
YOUNG_LEAF = ("#5b6537", "#86914e", "#b7b774")


def stepped_frame(draw, left, top, right, bottom, color):
    draw.polygon([
        (left+6, top), (right-6, top), (right-6, top+1),
        (right-3, top+1), (right-3, top+3), (right-1, top+3),
        (right-1, top+6), (right, top+6), (right, bottom-6),
        (right-1, bottom-6), (right-1, bottom-3), (right-3, bottom-3),
        (right-3, bottom-1), (right-6, bottom-1), (right-6, bottom),
        (left+6, bottom), (left+6, bottom-1), (left+3, bottom-1),
        (left+3, bottom-3), (left+1, bottom-3), (left+1, bottom-6),
        (left, bottom-6), (left, top+6), (left+1, top+6),
        (left+1, top+3), (left+3, top+3), (left+3, top+1),
        (left+6, top+1),
    ], fill=color)


def branch(draw, points):
    draw.line(points, fill=STEM_SHADOW, width=3)
    draw.line(points, fill=STEM_LIGHT)


def leaf(draw, silhouette, highlight, vein, palette=MATURE_LEAF):
    dark, mid, light = palette
    draw.polygon(silhouette, fill=dark, outline=LEAF_OUTLINE)
    draw.polygon(highlight, fill=mid)
    draw.line(vein, fill=light)


def willow_corners(draw):
    branch(draw, [(5,49),(6,39),(8,30),(12,23),(18,16),(26,10),(33,8)])
    branch(draw, [(9,30),(18,31),(25,39)])
    leaf(draw, [(13,25),(8,23),(5,17),(4,10),(2,7),(8,10),(12,14),(14,19)],
         [(5,11),(10,15),(12,20),(11,22),(7,18)], [(5,11),(9,16),(11,21)], YOUNG_LEAF)
    leaf(draw, [(18,17),(18,11),(21,6),(28,3),(34,2),(30,5),(28,10),(23,15)],
         [(20,13),(24,6),(30,4),(27,8),(23,12)], [(29,5),(24,9),(21,13)], YOUNG_LEAF)
    leaf(draw, [(17,20),(23,16),(29,16),(35,19),(40,20),(34,22),(29,25),(23,24)],
         [(20,20),(25,17),(30,18),(35,20),(29,21),(24,21)], [(22,20),(29,19),(35,20)])
    leaf(draw, [(11,26),(9,32),(5,34),(2,39),(1,34),(3,29),(6,25)],
         [(9,27),(6,29),(4,34),(2,37),(4,31),(6,28)], [(4,34),(7,29)])
    leaf(draw, [(17,31),(22,31),(27,33),(31,38),(35,44),(29,42),(23,40),(19,36)],
         [(20,32),(25,33),(29,37),(30,40),(26,37),(22,36)], [(21,34),(25,36),(29,39)], YOUNG_LEAF)
    leaf(draw, [(7,36),(11,39),(13,43),(12,50),(13,54),(9,51),(7,47),(6,42)],
         [(8,38),(10,41),(11,46),(11,50),(9,47),(8,43)], [(8,40),(10,45),(11,49)])

    branch(draw, [(192,43),(191,35),(187,27),(181,21),(176,14),(169,9),(164,8)])
    branch(draw, [(189,31),(182,33),(176,42)])
    leaf(draw, [(186,26),(188,20),(190,16),(195,12),(196,9),(196,15),(194,21),(191,24)],
         [(189,23),(191,18),(195,14),(193,19),(191,22)], [(195,14),(192,19),(189,23)], YOUNG_LEAF)
    leaf(draw, [(177,16),(172,15),(167,12),(163,8),(158,3),(164,4),(172,7),(176,11)],
         [(173,13),(168,10),(161,5),(167,7),(171,9)], [(163,6),(168,9),(173,13)])
    leaf(draw, [(181,21),(180,16),(181,12),(185,6),(184,2),(189,6),(190,11),(187,16)],
         [(182,16),(183,12),(187,7),(188,9),(186,13)], [(187,8),(184,12),(183,16)], YOUNG_LEAF)
    leaf(draw, [(180,21),(175,24),(168,25),(162,24),(157,25),(162,21),(167,19),(174,18)],
         [(177,20),(171,20),(164,22),(161,24),(167,23),(173,23)], [(165,22),(172,21),(176,21)])
    leaf(draw, [(181,34),(177,33),(171,34),(167,38),(162,41),(169,42),(175,41),(179,38)],
         [(179,35),(174,35),(171,37),(166,40),(173,39),(177,37)], [(169,39),(174,37),(177,36)], YOUNG_LEAF)
    leaf(draw, [(192,35),(195,38),(196,44),(195,48),(196,52),(192,48),(190,44),(190,39)],
         [(192,38),(194,42),(194,48),(192,45),(191,41)], [(192,40),(194,45)])


def pressed_leaves(image):
    ink = Image.new("RGBA", image.size)
    draw = ImageDraw.Draw(ink)
    stem = (143,104,66,122)
    leaf_ink = (146,122,75,90)
    vein = (157,122,71,135)

    draw.line([(151,115),(159,113),(168,112),(177,109),(185,106),(189,102)], fill=stem)
    draw.polygon([(163,113),(159,110),(153,109),(149,110),(154,113),(159,114)], fill=leaf_ink)
    draw.polygon([(169,111),(167,107),(161,104),(157,104),(161,107),(164,110)], fill=leaf_ink)
    draw.polygon([(171,111),(175,113),(181,113),(187,110),(181,110),(176,110)], fill=leaf_ink)
    draw.polygon([(179,108),(178,104),(174,101),(170,100),(173,104),(176,107)], fill=leaf_ink)
    draw.polygon([(187,105),(189,101),(193,99),(193,102),(190,105)], fill=leaf_ink)
    draw.line([(158,105),(164,109),(169,111)], fill=vein)
    draw.line([(174,112),(180,112),(185,110)], fill=vein)

    draw.line([(10,106),(13,110),(19,113),(26,114)], fill=stem)
    draw.polygon([(12,109),(9,106),(7,103),(8,100),(11,102),(13,105)], fill=leaf_ink)
    draw.polygon([(17,112),(16,107),(18,104),(21,103),(20,107),(19,110)], fill=leaf_ink)
    draw.polygon([(21,113),(25,111),(29,112),(31,114),(26,115)], fill=leaf_ink)
    draw.line([(18,106),(17,111),(22,114),(27,114)], fill=vein)
    image.alpha_composite(ink)


def parchment():
    image = Image.new("RGBA", SIZE)
    draw = ImageDraw.Draw(image)
    width, height = SIZE
    stepped_frame(draw, 2, 4, width-3, height-2, WOOD_SHADOW)
    stepped_frame(draw, 1, 2, width-2, height-5, WOOD_OUTLINE)
    stepped_frame(draw, 3, 3, width-4, height-7, WOOD_FACE)
    stepped_frame(draw, 4, 4, width-5, height-8, WOOD_LIGHT)
    stepped_frame(draw, 6, 6, width-7, height-9, PAPER_EDGE)
    stepped_frame(draw, 8, 7, width-9, height-11, PAPER)
    draw.line((16,8,width-17,8), fill=PAPER_LIGHT)
    draw.line((9,15,9,height-19), fill=PAPER_LIGHT)
    draw.line((13,height-10,width-14,height-10), fill="#e4bd8d")
    draw.line((width-8,14,width-8,height-19), fill="#deb483")

    pressed_leaves(image)
    willow_corners(draw)
    return image


def draw_latest_save_parchment(art=ART):
    destination = art / "UI" / "Parchment.png"
    destination.parent.mkdir(parents=True, exist_ok=True)
    parchment().save(destination, optimize=True)


if __name__ == "__main__":
    draw_latest_save_parchment()
