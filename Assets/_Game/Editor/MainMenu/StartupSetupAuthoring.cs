using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static Willowhaven.MainMenu.Editor.MenuAssetsAuthoring;
using static Willowhaven.MainMenu.MenuWidgets;

namespace Willowhaven.MainMenu.Editor
{
    internal static class StartupSetupAuthoring
    {
        const string AnimationFolder = Root + "/Animations/OpeningSetup";
        const string Language = "Language page";
        const string Settings = "Settings page";
        const string Current = "River light";
        static readonly Color32 Ivory = new(247, 230, 196, 255);
        static readonly Color32 Amber = new(231, 193, 129, 255);
        static readonly Color32 Value = new(218, 231, 220, 255);

        internal static StartupSetupPanel Build(Transform parent, MenuTheme theme)
        {
            var body = Centered("Startup setup", parent, StageWidth, StageHeight);
            var panel = body.gameObject.AddComponent<StartupSetupPanel>();
            panel.group = body.gameObject.AddComponent<CanvasGroup>();
            var labels = new List<MenuLabel>();

            var river = Centered(Current, body, 1550, 278);
            panel.current = river.gameObject.AddComponent<CanvasGroup>();
            panel.current.alpha = 0;
            Image("Drifting light and spray", river, ArtSprite("SetupCurrent"), 0, 0, 1550, 278);
            Image("Warm water reflection", river, ArtSprite("RiverGlint"), 937, 143, 211, 27).color = new Color(1, .81f, .48f, .44f);

            panel.languagePage = Page(Language, body);
            BuildLanguage(panel, panel.languagePage.transform, theme, labels);
            panel.settingsPage = Page(Settings, body);
            BuildSettings(panel, panel.settingsPage.transform, theme, labels);
            panel.labels = labels.ToArray();
            WireNavigation(panel);
            AssignClips(panel);
            panel.Hide();
            return panel;
        }

        static void BuildLanguage(StartupSetupPanel panel, Transform page, MenuTheme theme, List<MenuLabel> labels)
        {
            Label(labels, page, theme, MenuText.Language, 540, 304, 840, 103, 69, TextAlignmentOptions.Center)
                .fontStyle = FontStyles.Bold;
            Rule("Language accent", page, 766, 417, 388);
            panel.vietnamese = Choice(page, theme, "Tiếng Việt", 608);
            panel.english = Choice(page, theme, "English", 976);
            panel.nextButton = Action(labels, page, theme, MenuText.StartupNext, 794, 626, 332, true);
        }

        static StartupSetupPanel.LanguageChoice Choice(Transform page, MenuTheme theme, string name, float x)
        {
            var hit = ColorBlock(name, page, Color.clear, x, 468, 336, 87, true);
            var glow = Image("Selection glow", hit.transform, ArtSprite("LanguageGlow"), 0, 0, 336, 87);
            var halo = Image("Lantern halo", hit.transform, Sprite("VFX/Glow"), 8, -4, 87, 89);
            halo.color = new Color(1, .70f, .31f, 0);
            var lantern = Image("Lantern", hit.transform, ArtSprite("LanternGlyph"), 34, 19, 36, 47);
            var caption = Write("Language name", hit.transform, theme, name, 80, 1, 222, 85, 39, Ivory, TextAlignmentOptions.Center);
            return new StartupSetupPanel.LanguageChoice
                { button = Interactive(hit, caption), face = glow, halo = halo, lantern = lantern, label = caption };
        }

        static void BuildSettings(StartupSetupPanel panel, Transform page, MenuTheme theme, List<MenuLabel> labels)
        {
            Label(labels, page, theme, MenuText.StartupSetup, 470, 215, 980, 93, 61, TextAlignmentOptions.Center)
                .fontStyle = FontStyles.Bold;
            Rule("Settings accent", page, 766, 312, 388);

            Heading(labels, page, theme, MenuText.StartupVisual, 471);
            Heading(labels, page, theme, MenuText.StartupExperience, 1009);
            panel.quality = Option(labels, page, theme, MenuText.Graphics, 471, 426);
            panel.frameLimit = Option(labels, page, theme, MenuText.FrameLimit, 471, 510);
            panel.vsync = Option(labels, page, theme, MenuText.StartupVSync, 471, 594);
            panel.display = Option(labels, page, theme, MenuText.StartupDisplay, 1009, 426);
            panel.motion = Option(labels, page, theme, MenuText.ReducedMotion, 1009, 510);

            Label(labels, page, theme, MenuText.Master, 1009, 594, 219, 60, 31);
            panel.volume = Slider("Volume", page, theme, 1258, 606, 126);
            panel.volumeValue = Write("Volume percentage", page, theme, "", 1390, 594, 65, 60, 23, Value, TextAlignmentOptions.Right);
            panel.backButton = Action(labels, page, theme, MenuText.Back, 474, 764, 239, false);
            panel.continueButton = Action(labels, page, theme, MenuText.Continue, 794, 764, 332, true);
        }

        static void Heading(List<MenuLabel> labels, Transform page, MenuTheme theme, MenuText key, float x)
        {
            var label = Label(labels, page, theme, key, x, 355, 444, 53, 34);
            label.fontStyle = FontStyles.Bold;
            label.color = Amber;
            ColorBlock("Heading rule", page, new Color(.83f, .69f, .46f, .27f), x, 411, 444, 2);
        }

        static StartupSetupPanel.Option Option(List<MenuLabel> labels, Transform page, MenuTheme theme,
            MenuText key, float x, float y)
        {
            var hit = ColorBlock(key.ToString(), page, Color.clear, x, y, 446, 60, true);
            MenuPanelAuthoring.Fit(Label(labels, hit.transform, theme, key, 0, 0, 215, 60, 31), 23, 31);
            var viewport = Rect("Value roller", hit.transform, 223, 4, 182, 52);
            viewport.gameObject.AddComponent<RectMask2D>();
            var value = Write("Value", viewport, theme, "", 0, 0, 182, 52, 29, Value, TextAlignmentOptions.Right);
            var previous = Write("Outgoing value", viewport, theme, "", 0, 0, 182, 52, 29, Value, TextAlignmentOptions.Right);
            MenuPanelAuthoring.Fit(value, 21, 29);
            MenuPanelAuthoring.Fit(previous, 21, 29);
            var arrow = Image("Next value", hit.transform, ArtSprite("NextGlyph"), 423, 19, 17, 22);
            return new StartupSetupPanel.Option { button = Interactive(hit, arrow), value = value, previous = previous };
        }

        static Button Action(List<MenuLabel> labels, Transform page, MenuTheme theme, MenuText key, float x, float y,
            float width, bool primary)
        {
            var hit = ColorBlock(key.ToString(), page, Color.clear, x, y, width, 82, true);
            var caption = Label(labels, hit.transform, theme, key, 40, 0, width - 80, 76, primary ? 43 : 30,
                TextAlignmentOptions.Center);
            if (primary)
                caption.fontStyle = FontStyles.Bold;
            var arrow = Image("Arrow", hit.transform, ArtSprite("NextGlyph"), primary ? width-43 : 18, 28, 21, 24);
            if (!primary)
            {
                arrow.rectTransform.pivot = new Vector2(.5f, .5f);
                arrow.rectTransform.anchoredPosition += new Vector2(10.5f, -12);
                arrow.rectTransform.localRotation = Quaternion.Euler(0, 0, 180);
            }
            else
                Rule("Action accent", hit.transform, 52, 74, width - 104);
            return Interactive(hit, caption);
        }

        static Button Interactive(Image hit, Graphic target)
        {
            var button = hit.gameObject.AddComponent<OpeningLanguageButton>();
            button.targetGraphic = target;
            var tint = button.colors;
            tint.normalColor = new Color(.9f, .92f, .89f);
            tint.highlightedColor = new Color(1, .95f, .79f);
            tint.selectedColor = new Color(1, .90f, .68f);
            tint.pressedColor = new Color(.76f, .72f, .55f);
            button.colors = tint;
            return button;
        }

        static void WireNavigation(StartupSetupPanel panel)
        {
            var vi = panel.vietnamese.button;
            var en = panel.english.button;
            var next = panel.nextButton;
            var visual = panel.quality.button;
            var latency = panel.frameLimit.button;
            var sync = panel.vsync.button;
            var mode = panel.display.button;
            var motion = panel.motion.button;
            var volume = panel.volume;
            var back = panel.backButton;
            var confirm = panel.continueButton;
            panel.languageOrder = new Selectable[] { vi, en, next };
            panel.settingsOrder = new Selectable[] { visual, mode, latency, motion, sync, volume, back, confirm };
            Link(vi, next, next, null, en);
            Link(en, next, next, vi, null);
            Link(next, vi, vi, null, null);
            Link(visual, back, latency, null, mode);
            Link(latency, visual, sync, null, motion);
            Link(sync, latency, back, null, volume);
            Link(mode, confirm, motion, visual, null);
            Link(motion, mode, volume, latency, null);
            Link(volume, motion, confirm, null, null);
            Link(back, sync, visual, null, confirm);
            Link(confirm, volume, mode, back, null);
        }

        static void Link(Selectable item, Selectable up, Selectable down, Selectable left, Selectable right)
            => item.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit, selectOnUp = up, selectOnDown = down, selectOnLeft = left, selectOnRight = right
            };

        static RectTransform Centered(string name, Transform parent, float width, float height)
        {
            var rect = Rect(name, parent, 0, 0, width, height);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = Vector2.zero;
            return rect;
        }

        static CanvasGroup Page(string name, Transform parent)
        {
            var page = Centered(name, parent, StageWidth, StageHeight).gameObject.AddComponent<CanvasGroup>();
            page.alpha = 0;
            page.interactable = page.blocksRaycasts = false;
            return page;
        }

        static void Rule(string name, Transform parent, float x, float y, float width)
            => Image(name, parent, ArtSprite("RiverRule"), x, y, width, 11).color = new Color(1, 1, 1, .77f);

        static TMP_Text Label(List<MenuLabel> labels, Transform parent, MenuTheme theme, MenuText key,
            float x, float y, float width, float height, float size, TextAlignmentOptions align = TextAlignmentOptions.Left)
        {
            var label = Write(key.ToString(), parent, theme, MenuLanguage.Get(key, false), x, y, width, height, size, Ivory, align);
            labels.Add(new MenuLabel { key = key, target = label });
            return label;
        }

        static TMP_Text Write(string name, Transform parent, MenuTheme theme, string text,
            float x, float y, float width, float height, float size, Color color, TextAlignmentOptions align)
        {
            var label = Text(name, parent, theme, text, x, y, width, height, size, color, align, heading: true);
            Outline(label, new Color32(16, 27, 36, 255), .22f);
            return label;
        }

        static Sprite ArtSprite(string name) => Sprite("Startup/" + name);

        static void AssignClips(StartupSetupPanel panel)
        {
            if (!AssetDatabase.IsValidFolder(Root + "/Animations"))
                AssetDatabase.CreateFolder(Root, "Animations");
            if (!AssetDatabase.IsValidFolder(AnimationFolder))
                AssetDatabase.CreateFolder(Root + "/Animations", "OpeningSetup");

            panel.arrival = Clip("LanguageArrives");
            var arrive = panel.arrival;
            Opacity(arrive, Language, (0, 0), (.06f, 0), (.57f, 1), (.75f, 1));
            Position(arrive, Language, "x", (0, 0), (.75f, 0));
            Position(arrive, Language, "y", (0, -103), (.58f, 9), (.75f, 0));
            Scale(arrive, Language, (0, .95f), (.60f, 1.012f), (.75f, 1));
            Opacity(arrive, Settings, (0, 0), (.75f, 0));
            Opacity(arrive, Current, (0, 0), (.34f, .65f), (.74f, 0));
            Position(arrive, Current, "x", (0, -642), (.75f, 488));
            Position(arrive, Current, "y", (0, -171), (.75f, -48));

            panel.pageTurn = Clip("LanguageToSettings");
            var turn = panel.pageTurn;
            Opacity(turn, Language, (0, 1), (.09f, 1), (.51f, 0), (.85f, 0));
            Position(turn, Language, "x", (0, 0), (.55f, -486), (.85f, -486));
            Position(turn, Language, "y", (0, 0), (.55f, 34), (.85f, 34));
            Scale(turn, Language, (0, 1), (.54f, .966f), (.85f, .966f));
            Opacity(turn, Settings, (0, 0), (.17f, 0), (.69f, 1), (.85f, 1));
            Position(turn, Settings, "x", (0, 488), (.15f, 475), (.70f, -13), (.85f, 0));
            Position(turn, Settings, "y", (0, -31), (.70f, 6), (.85f, 0));
            Scale(turn, Settings, (0, .96f), (.70f, 1.014f), (.85f, 1));
            Opacity(turn, Current, (0, 0), (.30f, .88f), (.51f, .72f), (.85f, 0));
            Position(turn, Current, "x", (0, -668), (.85f, 664));
            Position(turn, Current, "y", (0, -206), (.85f, -47));

            panel.departure = Clip("SettingsDepart");
            var depart = panel.departure;
            Opacity(depart, Settings, (0, 1), (.07f, 1), (.40f, 0));
            Position(depart, Settings, "x", (0, 0), (.40f, 18));
            Position(depart, Settings, "y", (0, 0), (.40f, 89));
            Scale(depart, Settings, (0, 1), (.40f, 1.035f));
            Opacity(depart, Current, (0, 0), (.23f, .78f), (.40f, 0));
            Position(depart, Current, "x", (0, -356), (.40f, 456));
            Position(depart, Current, "y", (0, -237), (.40f, -59));
            foreach (var clip in new[] { arrive, turn, depart })
            {
                EditorUtility.SetDirty(clip);
                AssetDatabase.SaveAssetIfDirty(clip);
            }
        }

        static AnimationClip Clip(string name)
        {
            string path = AnimationFolder + "/" + name + ".anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (!clip)
            {
                clip = new AnimationClip { name = name, frameRate = 60 };
                AssetDatabase.CreateAsset(clip, path);
            }
            clip.ClearCurves();
            return clip;
        }

        static void Opacity(AnimationClip clip, string path, params (float time, float value)[] keys)
            => Bind(clip, path, typeof(CanvasGroup), "m_Alpha", keys);

        static void Position(AnimationClip clip, string path, string axis, params (float time, float value)[] keys)
            => Bind(clip, path, typeof(RectTransform), "m_AnchoredPosition." + axis, keys);

        static void Scale(AnimationClip clip, string path, params (float time, float value)[] keys)
        {
            Bind(clip, path, typeof(Transform), "m_LocalScale.x", keys);
            Bind(clip, path, typeof(Transform), "m_LocalScale.y", keys);
        }

        static void Bind(AnimationClip clip, string path, System.Type component, string property, (float time, float value)[] keys)
        {
            var frames = new Keyframe[keys.Length];
            for (int i = 0; i < keys.Length; i++)
                frames[i] = new Keyframe(keys[i].time, keys[i].value);
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, component, property), new AnimationCurve(frames));
        }
    }
}
