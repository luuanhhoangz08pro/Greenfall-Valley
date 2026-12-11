using System;

using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Willowhaven.MainMenu.Editor.MenuAssetsAuthoring;
using static Willowhaven.MainMenu.MenuWidgets;

namespace Willowhaven.MainMenu.Editor
{
    internal static class MenuStartupAuthoring
    {
        internal const string PrefabPath = Root + "/Prefabs/MainMenu/MorningOpening.prefab";

        internal static MenuStartup Instantiate(Transform stage, MenuTheme theme)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (!prefab)
                prefab = CreatePrefab(theme);
            return ((GameObject)PrefabUtility.InstantiatePrefab(prefab, stage)).GetComponent<MenuStartup>();
        }

        internal static GameObject CreatePrefab(MenuTheme theme)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = Rect("MorningOpening", null, 0, 0, StageWidth, StageHeight);
                SceneManager.MoveGameObjectToScene(root.gameObject, scene);
                Build(root, theme);
                root.gameObject.SetActive(false);
                var prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, PrefabPath);
                if (!prefab)
                    throw new InvalidOperationException("Could not save the Greenfall Valley river opening.");
                return prefab;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        static void Build(RectTransform root, MenuTheme theme)
        {
            var opening = root.gameObject.AddComponent<MenuStartup>();
            opening.daylight = Group("River sequence", root, 0, 0, StageWidth, StageHeight);
            var film = opening.daylight.transform;
            opening.landing = BuildShot(film, "The landing", "RiverLanding", true);
            var halo = Cel("Lantern light", opening.landing.plate, Sprite("VFX/Glow"), 588, 472, 213, 209);
            halo.color = new Color(1, .68f, .33f, .54f);
            opening.lanternBloom = halo;

            opening.bend = BuildShot(film, "Beyond the bend", "WillowBend", false);
            opening.bend.layer.alpha = 0;
            opening.birds = new Image[3];
            opening.wingHigh = Startup("SwallowUp");
            opening.wingLow = Startup("SwallowDown");
            for (int i = 0; i < opening.birds.Length; i++)
                opening.birds[i] = Cel("Swallow " + (i+1), opening.bend.plate, opening.wingHigh, 1040+i*59,
                    310+i*13, 26+3*i, 15+i);

            opening.captions = Group("Story subtitle", film, 340, 897, 1240, 105);
            var captionGroup = opening.captions.transform;
            var shade = Image("Subtitle shade", captionGroup, Sprite("Prologue/StoryShade"), 125, -5, 990, 117);
            shade.color = new Color(.93f, .94f, 1, .57f);
            opening.caption = Copy("Subtitle", captionGroup, theme, "", 30, 10, 1180, 72, 34,
                new Color32(245, 229, 196, 255), TextAlignmentOptions.Center);
            opening.exposure = ColorBlock("Opening exposure", film, new Color32(12, 24, 34, 255), 0, 0, StageWidth, StageHeight);

            opening.setupShade = Image("Soft setup shade", root, Startup("SetupShade"), 0, 0, StageWidth, StageHeight);
            opening.configuration = StartupSetupAuthoring.Build(root, theme);
            BuildSkip(root, theme, opening);

            opening.fog = Image("River fog front", root, Startup("RiverFogField"), 0, 0, StageWidth, StageHeight);
            opening.fog.material = Material("Willowhaven/Menu/River Opening Fog",
                Root + "/Materials/MainMenu/RiverOpeningFog.mat");
            opening.fog.enabled = false;
            opening.wake = Cel("Trailing mist", root, Startup("RiverMist"), 1030, 995, 1220, 136);
            opening.wake.color = new Color(.97f, .93f, .84f, 0);

            opening.morning = root.gameObject.AddComponent<AudioSource>();
            opening.morning.clip = OpeningClip("RiversideMorning");
            opening.morning.loop = true;
            opening.morning.playOnAwake = false;
            opening.rustle = OpeningClip("RiverVeil");
            opening.choiceBell = OpeningClip("LanternChoice");
        }

        static MenuStartup.Shot BuildShot(Transform film, string name, string sprite, bool close)
        {
            var layer = Group(name, film, 0, 0, StageWidth, StageHeight);
            var plate = Rect("Camera framing", layer.transform, 0, 0, StageWidth, StageHeight);
            plate.anchorMin = plate.anchorMax = plate.pivot = new Vector2(.5f, .5f);
            Image("River landscape", plate, Startup(sprite), 0, 0, StageWidth, StageHeight);

            var mistSprite = Startup("RiverMist");
            var mist = close
                ? new[]
                {
                    Drift("Mist at the opposite shore", plate, mistSprite, 1270, 584, 1030, 97, 59, .34f, .4f),
                    Drift("Low drift over water", plate, mistSprite, 1580, 642, 815, 54, 48, .24f, 1.9f)
                }
                : new[]
                {
                    Drift("Mist in the bend", plate, mistSprite, 1480, 627, 1120, 96, 52, .40f, 1.1f),
                    Drift("Mist below the bridge", plate, mistSprite, 790, 652, 703, 52, 28, .24f, 2.1f)
                };

            var glintSprite = Startup("RiverGlint");
            var glints = new MenuStartup.MovingCel[13];
            for (int i = 0; i < glints.Length; i++)
            {
                float y = close ? 768 + i*22 : 663 + i*15;
                float x = (close ? 587 : 508) + 8*(i%4-1) + Mathf.Sin(i*2.01f)*(close ? 16 : 40);
                float width = (close ? 19 : 25) + i%5*9 + i*1.3f;
                glints[i] = Drift("Light on the current " + (i+1), plate, glintSprite, x, y,
                    width, 5+i%4, 9+i%4*4, close ? .58f : .47f, i*1.9f);
                var glint = glints[i].image;
                glint.color = close ? new Color(1,.69f,.40f,1) : new Color(1,.84f,.59f,1);
            }
            return new MenuStartup.Shot { layer = layer, plate = plate, mist = mist, glints = glints };
        }

        static void BuildSkip(RectTransform root, MenuTheme theme, MenuStartup opening)
        {
            var group = Group("Opening controls", root, 1519, 963, 277, 64);
            var hit = ColorBlock("Skip hit area", group.transform, Color.clear, 0, 0, 277, 64, true);
            opening.skipArea = group;
            opening.skipLabel = Copy("Skip label", hit.transform, theme, "", 8, 0, 226, 63, 25,
                new Color32(229, 218, 192, 255), TextAlignmentOptions.Right);
            var arrow = Cel("Skip arrow", hit.transform, Startup("NextGlyph"), 259, 31, 17, 19);
            arrow.color = new Color(1, 1, 1, .76f);
            opening.skipButton = hit.gameObject.AddComponent<Button>();
            opening.skipButton.targetGraphic = opening.skipLabel;
            opening.skipButton.navigation = new Navigation { mode = Navigation.Mode.None };

        }

        static TMP_Text Copy(string name, Transform parent, MenuTheme theme, string text, float x, float y,
            float width, float height, float size, Color color, TextAlignmentOptions align)
        {
            var label = Text(name, parent, theme, text, x, y, width, height, size, color, align, heading: true);
            Outline(label, new Color32(19, 31, 43, 255), .20f);
            return label;
        }

        static AudioClip OpeningClip(string name)
        {
            string path = AudioRoot + "/Startup/" + name + ".wav";
            if (AssetImporter.GetAtPath(path) is AudioImporter importer && !importer.loadInBackground)
            {
                importer.loadInBackground = true;
                importer.SaveAndReimport();
            }
            return Asset<AudioClip>(path);
        }

        static CanvasGroup Group(string name, Transform parent, float x, float y, float width, float height)
            => Rect(name, parent, x, y, width, height).gameObject.AddComponent<CanvasGroup>();

        static Sprite Startup(string key) => Sprite("Startup/" + key);

        static Image Cel(string name, Transform parent, Sprite sprite, float x, float y, float width, float height)
        {
            var image = Image(name, parent, sprite, x, y, width, height);
            image.rectTransform.pivot = new Vector2(.5f, .5f);
            image.rectTransform.anchoredPosition = new Vector2(x, -y);
            return image;
        }

        static MenuStartup.MovingCel Drift(string name, Transform parent, Sprite sprite, float x, float y,
            float width, float height, float size, float opacity, float phase) => new()
        {
            image = Cel(name, parent, sprite, x, y, width, height), point = new Vector2(x, y),
            size = size, opacity = opacity, phase = phase
        };
    }
}

