using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using static Willowhaven.MainMenu.MenuWidgets;
using static Willowhaven.MainMenu.Editor.MenuAssetsAuthoring;

namespace Willowhaven.MainMenu.Editor
{
    internal static class MenuAmbienceAuthoring
    {
        [Serializable]
        sealed class ArtLayout
        {
            public Piece[] layers;
        }

        [Serializable]
        sealed class Piece
        {
            public string group, name, category;
            public float x, y, w, h;
        }

        internal static void Populate(Transform root, GameObject scenery, Camera camera, MenuAmbience env)
        {
            var plate = MainMenuAuthoring.Canvas("Landscape", scenery.transform, 0, camera);
            var plateFrame = MainMenuAuthoring.Stage(plate);
            var names = new[] { "Sky","FarBackground","Midground","Farm","River","Cave","Characters","Foreground" };
            var groups = new Dictionary<string, RectTransform>();
            foreach (string name in names)
                groups.Add(name, Group(name, plateFrame));

            var layoutFile = Asset<TextAsset>(Art + "/LandscapeLayout.json");
            foreach (var layer in JsonUtility.FromJson<ArtLayout>(layoutFile.text).layers)
                Image(layer.name, groups[layer.group], Sprite(layer.category+"/"+layer.name), layer.x, layer.y, layer.w, layer.h);

            var stage = MainMenuAuthoring.Stage(MainMenuAuthoring.Canvas("Moving Layers", scenery.transform, 2));
            var sky = Group("Sky", stage);
            var river = Group("River", stage);
            var farm = Group("Farm", stage);
            var cave = Group("Cave", stage);
            var actors = Group("Characters", stage);
            var foreground = Group("Foreground", stage);
            var weather = Group("AmbientEffects", stage);
            var lighting = new GameObject("Lighting").transform;
            lighting.SetParent(root, false);

            env.stageCamera = camera;
            BuildSky(sky, env);
            BuildRiver(river, env);
            BuildFarm(farm, foreground, lighting, env);
            BuildActors(actors, env);
            BuildWeather(weather, cave, env);
        }

        static void BuildSky(Transform sky, MenuAmbience env)
        {
            env.skyTint = Image("Dusk Overlay", sky, Sprite("VFX/Twilight"), 0, 0, 1920, 271);
            env.skyTint.color = new Color(1,1,1,.23f);
            var cloudLayer = Group("Clouds", sky);
            env.clouds = new[]
            {
                ArtAt("Cloud A", cloudLayer, "VFX/CloudWisp", 991, 76, 227, 23, new Color(.74f,.53f,.73f,.23f)),
                ArtAt("Cloud B", cloudLayer, "VFX/CloudWisp", 1671, 111, 273, 31, new Color(1,.64f,.64f,.20f)),
                ArtAt("Cloud C", cloudLayer, "VFX/CloudWisp", 1475, 166, 204, 15, new Color(1,.63f,.62f,.20f))
            };
            var starLayer = Group("Stars", sky);
            int[,] stars = { {423,56},{569,26},{717,61},{854,33},{1177,49},{1301,19},{1407,52},{1510,24},{1635,43},
                {1724,17},{1835,44},{1593,114},{1736,79},{1788,60},{1863,69},{1443,88},{1336,101},{795,88},{632,95},{420,97} };
            env.stars = new Image[stars.GetLength(0)];
            for (int i = 0; i < env.stars.Length; i++)
                env.stars[i] = ArtAt("Twinkle", starLayer, "VFX/Star", stars[i,0], stars[i,1], i%3==0 ? 8 : 5,
                    i%3==0 ? 8 : 5, new Color(.98f,.86f,.90f,.4f));
            env.meteor = Center(ColorBlock("Shooting Star", sky, new Color(1,.88f,.72f,0), 0, 0, 42, 2));
            env.meteor.localRotation = Quaternion.Euler(0,0,30);
        }

        static void BuildRiver(Transform river, MenuAmbience env)
        {
            var flow = Material("Willowhaven/Menu/Pixel Current", Root+"/Materials/MainMenu/PixelCurrent.mat");
            env.water = Image("WaterSurface", river, Sprite("Water/WaterSurface"), 0, 846, 1920, 234);
            env.water.material = flow;
            env.waterfall = Image("Waterfall", river, Sprite("Water/Waterfall"), 1348, 616, 182, 262);
            env.waterfall.material = flow;
            env.reflections = Pool(Group("WaterReflection", river), "Reflection", "VFX/Pixel", 18, 17, 3,
                new Color(1,.61f,.30f,0));
            env.ripples = Pool(Group("WaterRipples", river), "Ripple", "Water/WaterRipple", 3, 84, 27, new Color(.82f,.94f,1,0));
            env.foam = Pool(Group("WaterFoam", river), "Foam", "VFX/Spray", 10, 28, 8, new Color(.74f,.90f,1,0));
            env.drops = Pool(Group("WaterSplash", river), "Drop", "VFX/Glint", 16, 4, 6, new Color(.78f,.94f,1,0));
        }

        static void BuildFarm(Transform farm, Transform foreground, Transform lighting, MenuAmbience env)
        {
            var smoke = Group("ChimneySmoke", farm);
            env.smoke = Pool(smoke, "Puff", "VFX/Smoke", 7, 21, 15, new Color(.91f,.76f,.70f,0));
            var glow = Group("Lanterns", farm);
            var emberMaterial = Material("Universal Render Pipeline/2D/Sprite-Lit-Default",
                Root+"/Materials/MainMenu/LanternLit.mat");
            Vector2[] centers = { new(759,526),new(1113,540),new(771,643),new(656,730),new(1808,758) };
            env.lanterns = new Lantern[centers.Length];
            for (int i = 0; i < centers.Length; i++)
            {
                var xy = centers[i];
                var halo = ArtAt("Amber Halo", glow, "VFX/Glow", xy.x, xy.y, 105, 105, new Color(1,.56f,.20f,.81f));
                var lamp = new GameObject("Lantern Light " + (i+1));
                lamp.transform.SetParent(lighting,false);
                var sprite = lamp.AddComponent<SpriteRenderer>();
                sprite.sprite = Sprite("VFX/LanternFlame");
                sprite.sharedMaterial = emberMaterial;
                sprite.color = new Color(1,.87f,.60f,.76f);
                var light = lamp.AddComponent<Light2D>();
                light.lightType = Light2D.LightType.Point;
                light.color = new Color(1,.74f,.38f);
                light.intensity = .81f;
                light.pointLightInnerRadius = .08f;
                light.pointLightOuterRadius = .36f;
                env.lanterns[i] = new Lantern { center = xy, light = light, halo = halo };
            }
            var willow = Group("Willow Leaves", foreground);
            var sway = new List<Image>();
            int[,] boughs = { {79,0,48,107},{219,21,44,120},{353,33,67,156},{410,95,43,145},
                {503,27,47,98},{587,9,43,111},{681,2,58,112} };
            for (int i = 0; i < boughs.GetLength(0); i++)
            {
                var bough = Image("Bough", willow, Sprite("Environment/WillowLeaves"), boughs[i,0],boughs[i,1],
                    boughs[i,2],boughs[i,3]);
                bough.rectTransform.pivot = new Vector2(.5f, 1);
                bough.color = new Color(.98f,.91f,.76f,i%2==0?.83f:.68f);
                sway.Add(bough);
            }
            var grass = Group("Wind in Grass", foreground);
            int[,] tufts = { {550,825},{589,842},{1007,848},{1241,845},{1301,827},{1708,848},{1729,846},{328,834} };
            for (int i = 0; i < tufts.GetLength(0); i++)
            {
                var tuft = Image("Grass tuft", grass, Sprite("Environment/GrassTuft"), tufts[i,0],tufts[i,1], 27+i%3*4, 19);
                tuft.rectTransform.pivot = new Vector2(.5f, 0);
                tuft.color = new Color(.80f,.80f,.66f,.88f);
                sway.Add(tuft);
            }
            env.leaves = sway.ToArray();
            env.butterflies = new[]
            {
                ArtAt("Butterfly", farm, "Characters/Butterfly", 1012, 713, 13, 9, new Color(1,.75f,.64f,.87f)),
                ArtAt("Butterfly", farm, "Characters/Butterfly", 1142, 798, 15, 11, new Color(.82f,.66f,1,.88f)),
                ArtAt("Butterfly", farm, "Characters/Butterfly", 498, 812, 12, 9, new Color(1,.84f,.68f,.86f))
            };
            env.chicken = new[]
            {
                ArtAt("Chicken", farm, "Characters/Chicken", 1275, 606, 17, 14, new Color(1,.93f,.87f,.94f))
            };
        }

        static void BuildActors(Transform actors, MenuAmbience env)
        {
            var f = Image("FishingCharacter", actors, Sprite("Characters/FishingCharacter"), 763, 769, 118, 148);
            f.rectTransform.pivot = new Vector2(.5f, 0);
            f.rectTransform.anchoredPosition += new Vector2(59, -148);
            var petRig = Rect("Pet", actors, 927, 914, 84, 81);
            petRig.pivot = new Vector2(.5f, 0);
            var rump = Image("Tail", petRig, Sprite("Characters/PetTail"), 0, 0, 84, 81);
            rump.rectTransform.pivot = new Vector2(.39f,.21f);
            rump.rectTransform.anchoredPosition += new Vector2(84*.39f,-81*.79f);
            Image("Pet coat", petRig, Sprite("Characters/Pet"), 0, 0, 84, 81);
            var wink = ColorBlock("Blink", petRig, new Color(.31f,.17f,.14f,.79f), 75, 29, 4, 2);
            wink.gameObject.SetActive(false);
            env.fisher = f.rectTransform;
            env.pet = petRig;
            env.tail = rump.rectTransform;
            env.blink = wink.rectTransform;
            env.rod = Center(ColorBlock("FishingRod", actors, new Color(.72f,.46f,.25f), 970,815,240,3));
            env.rod.localRotation = Quaternion.Euler(0,0,9);
            env.line = Center(ColorBlock("FishingLine", actors, new Color(.94f,.89f,.63f,.7f), 1102,871,152,1.4f));
            env.line.localRotation = Quaternion.Euler(0,0,-81);
            env.bobber = ArtAt("FishingBobber", actors, "Characters/FishingBobber", 1119, 943, 12, 20, Color.white).rectTransform;
        }

        static void BuildWeather(Transform weather, Transform cave, MenuAmbience env)
        {
            env.crystalGlow = ArtAt("CrystalGlow", cave, "VFX/Glow", 1656, 801, 150, 142, new Color(.21f,.84f,1,.62f));
            env.fireflies = Pool(Group("Fireflies", weather), "Firefly", "VFX/Firefly", 17, 7, 7, new Color(1,.83f,.37f,0));
            env.fallingLeaves = Pool(Group("FallingLeaves", weather), "Leaf", "Characters/Leaf", 8, 16, 13,
                new Color(.60f,.74f,.35f,0));
            env.dust = Pool(Group("FloatingDust", weather), "Crystal motes", "VFX/Glint", 10, 6, 6,
                new Color(.44f,.89f,1,0));
        }

        static RectTransform Group(string name, Transform parent) => Rect(name,parent,0,0,1920,1080);

        static Image[] Pool(Transform parent, string name, string key, int count, float w, float h, Color tint)
        {
            var group = new Image[count];
            for (int i = 0; i < group.Length; i++)
                group[i] = ArtAt(name + " " + (i+1), parent, key, 0, 0, w, h, tint);
            return group;
        }

        static Image ArtAt(string name, Transform parent, string key, float x, float y, float width, float height, Color tint)
        {
            var art = Image(name, parent, Sprite(key), x, y, width, height);
            art.color = tint;
            Center(art);
            return art;
        }

        static RectTransform Center(Image image)
        {
            var result = image.rectTransform;
            result.pivot = new Vector2(.5f, .5f);
            return result;
        }
    }
}
