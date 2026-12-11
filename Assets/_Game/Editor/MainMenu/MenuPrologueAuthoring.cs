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
    internal static class MenuPrologueAuthoring
    {
        internal const string PrefabPath = Root + "/Prefabs/MainMenu/MenuPrologue.prefab";

        internal static MenuPrologue Instantiate(Transform stage, MenuTheme theme)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (!prefab)
                prefab = CreatePrefab(theme);
            return ((GameObject)PrefabUtility.InstantiatePrefab(prefab, stage)).GetComponent<MenuPrologue>();
        }

        internal static GameObject CreatePrefab(MenuTheme theme)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = Rect("Valley Opening", null, 0, 0, StageWidth, StageHeight);
                SceneManager.MoveGameObjectToScene(root.gameObject, scene);
                Build(root, theme);
                root.gameObject.SetActive(false);
                var prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, PrefabPath);
                if (!prefab)
                    throw new InvalidOperationException("Could not save the Greenfall Valley opening prefab.");
                return prefab;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        static void Build(RectTransform root, MenuTheme theme)
        {
            const float pixel = 2.75f;
            var opening = root.gameObject.AddComponent<MenuPrologue>();
            opening.duskVeil = ColorBlock("Dusk curtain", root, new Color32(20, 22, 39, 243),
                0, 0, StageWidth, StageHeight);
            opening.vignette = Image("Twilight corners", root, ArtSprite("DuskShade"), 0, 0, StageWidth, StageHeight);
            opening.highCloud = Cel("Cloud over the willow", root, "CloudBank", 305, 216, 842, 176);
            opening.lowCloud = Cel("Cloud over the ridge", root, "CloudBank", 1450, 310, 654, 110);
            opening.lowCloud.color = new Color(1, .91f, .86f, 1);
            opening.riverMist = Cel("River mist", root, "MistRibbon", 727, 906, 795, 95);
            opening.riverMist.color = new Color(.87f, .91f, 1, 1);

            var story = Rect("Greeting over the hillside", root, 1128, 388, 756, 234);
            opening.storyShade = Image("Hillside shadow", story, ArtSprite("StoryShade"), 0, 0, 756, 234);
            opening.storyLine = StoryText("Trail", story, theme, MenuText.ProloguePath, 93, 51, 660, 51,
                30, new Color32(255, 235, 205, 255));
            opening.storyLine.fontStyle = FontStyles.Italic;
            opening.welcomeLine = StoryText("Home", story, theme, MenuText.PrologueHome, 91, 100, 605, 67,
                53, new Color32(255, 220, 160, 255));
            opening.welcomeLine.fontStyle = FontStyles.Bold;
            opening.willowMark = Image("Willow sprig engraving", story, ArtSprite("WillowMark"), 95, 171, 192, 39);

            opening.groundShadow = Cel("Contact shadow", root, "FootShadow", 550, 818, 117, 35);
            opening.wing = Cel("Willow leaf glider", root, "LeafWing", 551, 660, 96*pixel, 52*pixel,
                new Vector2(.5f, 0));
            opening.rope = Rect("Hemp rope", root, 0, 0, StageWidth, StageHeight).gameObject
                .AddComponent<MenuPrologueRope>();
            opening.rope.raycastTarget = false;
            opening.rope.color = new Color(1, .93f, .86f, 0);
            opening.rope.weave = Asset<Texture2D>(Art + "/Prologue/HempRope.png");
            opening.ropeEye = Cel("Brass rope eye", root, "BrassEye", 542, 162, 20, 25);
            opening.courier = Cel("Courier", root, "Reach", 561, 817, 64*pixel, 64*pixel,
                new Vector2(.5f, 1 - 57/64f));
            opening.dust = new[]
            {
                Cel("Landing dust by rear boot", root, "FootDust", 531, 811, 94, 46),
                Cel("Landing dust by front boot", root, "FootDust", 591, 811, 94, 46)
            };
            opening.leaves = new Image[5];
            for (int i = 0; i < opening.leaves.Length; i++)
                opening.leaves[i] = Cel($"Loose willow leaf {i+1}", root, "LooseLeaf", 508+12*i, 705-12*i, 30, 18);

            opening.glide = ArtSprite("Glide");
            opening.land = ArtSprite("Land");
            opening.reach = ArtSprite("Reach");
            opening.brace = ArtSprite("Brace");
            opening.tug = ArtSprite("Tug");
            opening.wave = ArtSprite("Wave");
            opening.walkA = ArtSprite("WalkA");
            opening.walkB = ArtSprite("WalkB");
            opening.leafBrush = Asset<AudioClip>(AudioRoot + "/Prologue/LeafBrush.wav");
            opening.bootstep = Asset<AudioClip>(AudioRoot + "/Prologue/Bootstep.wav");
            opening.bannerKnock = Asset<AudioClip>(AudioRoot + "/Prologue/BannerKnock.wav");
            BuildSkip(root, theme, opening);
        }

        static void BuildSkip(RectTransform root, MenuTheme theme, MenuPrologue opening)
        {
            var skip = Rect("Skip opening", root, 1639, 982, 176, 62);
            opening.skipGroup = skip.gameObject.AddComponent<CanvasGroup>();
            ColorBlock("Touch area", skip, Color.clear, 0, 0, 176, 62, true);
            Image("Grounding shade", skip, ArtSprite("StoryShade"), -21, -9, 216, 80);
            var label = Text("Skip label", skip, theme, MenuLanguage.Get(MenuText.PrologueSkip, false),
                0, 0, 176, 60, 26, new Color32(249, 230, 198, 255), TextAlignmentOptions.Center);
            Outline(label, new Color32(29, 24, 35, 255), .17f);
            opening.skipLabel = label;
            var control = skip.gameObject.AddComponent<Button>();
            control.targetGraphic = label;
            control.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = control.colors;
            colors.highlightedColor = new Color(1, 1, .86f);
            colors.selectedColor = new Color(1, .97f, .84f);
            colors.pressedColor = new Color(.85f, .74f, .64f);
            control.colors = colors;
            opening.skipButton = control;
        }

        static TMP_Text StoryText(string name, Transform parent, MenuTheme theme, MenuText key, float x, float y,
            float width, float height, float size, Color color)
        {
            var text = Text(name, parent, theme, MenuLanguage.Get(key, false), x, y, width, height, size, color,
                TextAlignmentOptions.Left, true);
            Outline(text, new Color32(27, 21, 34, 255), .17f);
            return text;
        }

        static Sprite ArtSprite(string name) => Sprite("Prologue/" + name);

        static Image Cel(string name, Transform parent, string art, float x, float y, float w, float h,
            Vector2? pivot = null)
        {
            var image = Image(name, parent, ArtSprite(art), x, y, w, h);
            image.rectTransform.pivot = pivot ?? new Vector2(.5f, .5f);
            image.rectTransform.anchoredPosition = new Vector2(x, -y);
            return image;
        }
    }
}
