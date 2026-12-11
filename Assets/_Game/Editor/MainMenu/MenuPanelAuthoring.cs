using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Willowhaven.MainMenu.Editor;
using static Willowhaven.MainMenu.MenuWidgets;

namespace Willowhaven.MainMenu
{
    public sealed class MenuPanelAuthoring
    {
        static readonly Color MarginalInk = new(.42f, .29f, .19f);
        static readonly Color PaperRule = new(.58f, .42f, .25f, .32f);
        static readonly Color BoardRule = new(.99f, .80f, .49f, .30f);
        static readonly Color Scrim = new(.06f, .048f, .073f, .55f);
        static readonly Color RedInk = new(.50f, .20f, .15f);

        readonly MenuSceneView view;
        readonly MenuTheme theme;
        readonly List<MenuLabel> labels;

        internal MenuPanelAuthoring(MenuSceneView view)
        {
            this.view = view;
            theme = view.theme;
            labels = new List<MenuLabel>(view.labels ?? System.Array.Empty<MenuLabel>());
        }

        public static void Build(MenuSceneView view, Transform stage) => new MenuPanelAuthoring(view).Build(stage);

        void Build(Transform stage)
        {
            BuildNew(stage);
            BuildSaves(stage);
            BuildSettings(stage);
            BuildDialogs(stage);
            BuildLoading(stage);
            view.labels = labels.ToArray();
        }

        void BuildNew(Transform stage)
        {
            view.newGame = Screen("NewGamePanel", stage, theme.journeyLetter, 1304, 806, out var book);
            Heading(book, "Title", MenuText.NewHeading, 104, 109, 491, 65, 51);
            InkRule(book, 105, 181, 466);
            Local(book, "Introduction", MenuText.NewHint, 105, 197, 465, 101, 27, MarginalInk,
                TextAlignmentOptions.TopLeft, wrap:true);
            var photograph = Photo(book, theme, 98, 300, 471, 287);
            photograph.transform.parent.localRotation = Quaternion.Euler(0, 0, 1.4f);
            view.newBack = LocalButton(book, "Back", MenuText.Back, 98, 660, 195, 57);

            view.character = JournalInput(book, MenuText.Character, MenuText.CharacterInput, "Character Name",
                711, 140, 487, SaveGameService.CharacterLimit);
            view.world = JournalInput(book, MenuText.World, MenuText.WorldInput, "World Name",
                711, 321, 487, SaveGameService.WorldLimit);
            view.newGameNote = Text("Validation", book, theme, "", 713, 509, 482, 103, 25, RedInk,
                TextAlignmentOptions.TopLeft, wrap:true);
            view.createConfirm = LocalButton(book, "Begin Journey", MenuText.Journey, 854, 660, 346, 57, MenuButtonStyle.Gold);
        }

        TMP_InputField JournalInput(Transform book, MenuText key, MenuText prompt, string name,
            float x, float y, float width, int limit)
        {
            Heading(book, name + " label", key, x, y, width - 74, 49, 34);
            Text(name + " limit", book, theme, $"1–{limit}", x + width - 70, y, 70, 49,
                20, MarginalInk, TextAlignmentOptions.Right);
            var input = Input(name, book, theme, "", x, y + 58, width, 68, limit);
            var frame = input.targetGraphic as Image;
            frame.sprite = theme.bookField;
            frame.pixelsPerUnitMultiplier = 1;
            input.textComponent.color = theme.ink;
            input.textComponent.fontSize = 30;
            input.caretColor = theme.ink;
            input.selectionColor = new Color(.67f, .44f, .22f, .40f);
            var placeholder = (TMP_Text)input.placeholder;
            placeholder.color = MarginalInk;
            Localize(prompt, placeholder);
            return input;
        }

        void BuildSaves(Transform stage)
        {
            view.load = Screen("LoadGamePanel", stage, theme.openBook, 1360, 894, out var book);
            Heading(book, "Title", MenuText.LoadHeading, 101, 103, 510, 72, 45);
            Local(book, "Introduction", MenuText.LoadHint, 103, 173, 502, 36, 21, MarginalInk,
                TextAlignmentOptions.Left, wrap:true);
            InkRule(book, 103, 216, 499);
            for (int y = 314; y <= 717; y += 80)
                InkRule(book, 101, y, 501);
            view.saves = Scroll("Save Slots", book, theme, 99, 237, 520, 473);
            view.emptySaves = Local(book, "Empty Save List", MenuText.NoSaves, 113, 285, 475, 120,
                30, MarginalInk, TextAlignmentOptions.Left, true, true);
            view.loadBack = LocalButton(book, "Back", MenuText.Back, 100, 739, 200, 57);

            var title = Text("Selected World", book, theme, "", 739, 100, 524, 94, 52, theme.ink,
                TextAlignmentOptions.Left, true, true);
            title.fontStyle = FontStyles.Bold;
            Fit(title, 29, 52);
            InkRule(book, 742, 203, 513);
            var preview = Photo(book, theme, 742, 224, 511, 272, theme.journalPhotoMount);
            preview.gameObject.name = "Selected journey photograph";
            var metadata = Rect("Selected Save Details", book, 743, 514, 511, 189);
            var status = Text("Selection status", book, theme, "", 746, 513, 503, 143, 28,
                MarginalInk, TextAlignmentOptions.TopLeft, true, true);
            view.savePage = new SavedJourneyPage
            {
                world = title, preview = preview, metadata = metadata.gameObject, status = status,
                entryTemplate = BuildIndexEntry(book, 492),
                character = LedgerRow(metadata, "Selected Traveler", theme.traveler, 0, 0, 497, 27),
                activity = LedgerRow(metadata, "Selected Play Time", theme.clock, 0, 44, 497, 25),
                timestamp = LedgerRow(metadata, "Selected Date", theme.calendar, 0, 88, 497, 24),
                progress = LedgerRow(metadata, "Selected Progress", theme.location, 0, 132, 497, 23),
                play = LocalButton(book, "Play Selected", MenuText.Play, 742, 739, 235, 57, MenuButtonStyle.Gold),
                remove = LocalButton(book, "Delete Selected", MenuText.Delete, 1071, 739, 182, 57, MenuButtonStyle.Danger)
            };
        }

        SaveIndexEntryView BuildIndexEntry(Transform parent, float width)
        {
            var paper = Image("Journey index entry template", parent, theme.journalIndexSlip, 0, 0, width, 73, true);
            paper.color = new Color(1, 1, 1, .27f);
            paper.raycastTarget = true;
            var button = paper.gameObject.AddComponent<Button>();
            button.targetGraphic = paper;
            var colors = button.colors;
            colors.highlightedColor = new Color(1, .93f, .81f);
            colors.selectedColor = new Color(1, .97f, .91f);
            colors.pressedColor = new Color(.89f, .73f, .51f);
            button.colors = colors;
            var bookmark = Image("Bookmark", paper.transform, theme.bookBookmark, 13, -2, 22, 52);
            bookmark.gameObject.SetActive(false);
            var world = Text("World", paper.transform, theme, "", 47, 4, width - 68, 41,
                32, theme.ink, heading:true);
            world.fontStyle = FontStyles.Bold;
            Fit(world, 21, 32);
            var entry = paper.gameObject.AddComponent<SaveIndexEntryView>();
            entry.button = button;
            entry.paper = paper;
            entry.bookmark = bookmark;
            entry.world = world;
            entry.subtitle = Text("Status", paper.transform, theme, "", 49, 40, width - 71, 32, 19, MarginalInk);
            Fit(entry.subtitle, 16, 19);
            entry.gameObject.SetActive(false);
            return entry;
        }

        void BuildSettings(Transform stage)
        {
            view.settings = Screen("SettingsPanel", stage, theme.settingsBoard, 1380, 830, out var book);
            Heading(book, "Title", MenuText.Settings, 105, 70, 1026, 65, 51).color = theme.cream;
            ColorBlock("Header rule", book, BoardRule, 105, 145, 1176, 2);
            Heading(book, "Audio group", MenuText.Audio, 105, 159, 506, 52, 35).color = theme.goldInk;
            Heading(book, "Graphics group", MenuText.Graphics, 744, 159, 506, 52, 35).color = theme.goldInk;

            var options = new MenuSettingsView { volumes = new VolumeRow[5] };
            view.options = options;
            MenuText[] volumeLabels = { MenuText.Master, MenuText.Music, MenuText.Effects, MenuText.Ambient, MenuText.Interface };
            for (int i = 0; i < volumeLabels.Length; i++)
            {
                float y = 223 + i * 48;
                Local(book, "Volume label", volumeLabels[i], 105, y, 203, 44, 24, theme.cream);
                var slider = Slider(volumeLabels[i] + " Volume", book, theme, 307, y + 3, 219);
                var track = slider.transform.Find("Track").GetComponent<Image>();
                track.sprite = theme.bookField;
                track.color = new Color(.69f, .58f, .45f);
                options.volumes[i] = new VolumeRow
                {
                    control = slider,
                    value = Text("Volume percent", book, theme, "", 534, y, 62, 44, 22,
                        theme.goldInk, TextAlignmentOptions.Right)
                };
            }
            options.previewSound = LocalButton(book, "Sound Preview", MenuText.SettingsTest, 409, 472, 189, 48);
            ColorBlock("Audio rule", book, BoardRule, 105, 549, 504, 1.5f);
            Heading(book, "Language group", MenuText.Language, 104, 565, 261, 55, 31).color = theme.goldInk;
            options.language = Button("Language Option", book, theme, "Tiếng Việt", 374, 568, 225, 48, fontSize:25);
            options.back = LocalButton(book, "Back", MenuText.Back, 105, 687, 200, 56);

            options.fullscreen = Option(book, MenuText.Fullscreen, 224);
            options.resolution = Option(book, MenuText.Resolution, 277);
            options.vsync = Option(book, MenuText.VSync, 330);
            options.frameLimit = Option(book, MenuText.FrameLimit, 383);
            options.reducedMotion = Option(book, MenuText.ReducedMotion, 436);
            options.quality = Option(book, MenuText.Quality, 489);
            Heading(book, "Controls group", MenuText.Control, 743, 554, 485, 45, 27).color = theme.goldInk;
            Local(book, "Keyboard instruction", MenuText.ControlHelp,
                744, 606, 504, 51, 20, theme.cream, TextAlignmentOptions.TopLeft, wrap:true);
            options.status = Text("Settings Status", book, theme, "", 316, 687, 337, 56, 21, theme.goldInk);
            options.reset = LocalButton(book, "Restore Defaults", MenuText.Reset, 741, 687, 289, 56);
            options.apply = LocalButton(book, "Apply", MenuText.Apply, 1054, 687, 195, 56, MenuButtonStyle.Gold);
        }

        MenuButtonMotion Option(Transform book, MenuText key, float y)
        {
            Local(book, key + " label", key, 742, y, 256, 47, 23, theme.cream);
            var control = Button(key + " Option", book, theme, "", 1001, y, 247, 47, fontSize:24);
            var arrow = Image("Cycle", control.face.transform, theme.arrow, 211, 12, 21, 21);
            arrow.preserveAspect = true;
            control.caption.margin = new Vector4(0, 0, 26, 0);
            Fit(control.caption, 18, 24);
            return control;
        }

        void BuildDialogs(Transform stage)
        {
            view.confirm = Screen("ConfirmDialog", stage, theme.paperNotice, 750, 408, out var book);
            view.confirmIllustration = Stamp(book, theme.load, 82, 66, 62);
            view.confirmTitle = Text("Title", book, theme, "", 157, 62, 495, 78,
                41, theme.ink, TextAlignmentOptions.Left, true, true);
            Fit(view.confirmTitle, 27, 43);
            view.confirmBody = DialogText(book, "Message", 27);
            view.confirmNo = Button("Cancel", book, theme, "", 82, 287, 198, 56, fontSize:25);
            view.confirmYes = Button("Confirm", book, theme, "", 449, 287, 216, 56,
                style:MenuButtonStyle.Gold, fontSize:25);
            Fit(view.confirmNo.caption, 19, 25);
            Fit(view.confirmYes.caption, 19, 25);

            view.error = Screen("ErrorDialog", stage, theme.paperNotice, 750, 408, out book);
            Stamp(book, theme.location, 83, 66, 60).color = RedInk;
            Heading(book, "Title", MenuText.Error, 157, 62, 495, 78, 41);
            view.errorBody = DialogText(book, "Message", 26);
            view.errorOkay = LocalButton(book, "Okay", MenuText.Okay, 449, 287, 216, 56, MenuButtonStyle.Gold);
        }

        TMP_Text DialogText(Transform book, string name, float size)
        {
            var message = Text(name, book, theme, "", 84, 169, 580, 102, size,
                theme.ink, TextAlignmentOptions.TopLeft, wrap:true);
            Fit(message, 21, size);
            InkRule(book, 84, 151, 580);
            return message;
        }

        void BuildLoading(Transform stage)
        {
            var prefab = MenuAssetsAuthoring.Asset<GameObject>(MenuAssetsAuthoring.LoadingPrefabPath);
            var loadingObject = (GameObject)PrefabUtility.InstantiatePrefab(prefab, stage.parent);
            view.loading = loadingObject.GetComponent<JourneyLoadingPresentation>();
            loadingObject.SetActive(false);
        }

        CanvasGroup Screen(string name, Transform stage, Sprite sprite, float width, float height,
            out RectTransform book, bool slice = false)
        {
            var screen = Rect(name, stage, 0, 0, StageWidth, StageHeight).gameObject.AddComponent<CanvasGroup>();
            ColorBlock("Scrim", screen.transform, Scrim, 0, 0, StageWidth, StageHeight, true);
            book = Surface("Contents", screen.transform, sprite, (StageWidth - width) * .5f,
                (StageHeight - height) * .5f, width, height, slice);
            book.GetComponent<Image>().raycastTarget = true;
            book.pivot = new Vector2(.5f, .5f);
            book.anchoredPosition += new Vector2(width * .5f, -height * .5f);
            screen.gameObject.SetActive(false);
            return screen;
        }

        RectTransform Surface(string name, Transform parent, Sprite sprite, float x, float y,
            float width, float height, bool slice = false) =>
            Image(name, parent, sprite ? sprite : theme.parchment, x, y, width, height, slice).rectTransform;

        Image Stamp(Transform book, Sprite sprite, float x, float y, float size)
        {
            var image = Image("Journal illustration", book, sprite, x, y, size, size);
            image.preserveAspect = true;
            image.color = new Color(.77f, .62f, .43f);
            return image;
        }

        TMP_Text LedgerRow(Transform page, string name, Sprite icon, float x, float y, float width, float size)
        {
            var row = Text(name, page, theme, "", x + 29, y, width - 29, 32, size, theme.ink);
            Fit(row, size - 3, size);
            var mark = Image(name + " icon", row.transform, icon, -29, 3, 24, 24);
            mark.preserveAspect = true;
            mark.color = new Color(.66f, .48f, .31f);
            return row;
        }

        TMP_Text Heading(Transform page, string name, MenuText key, float x, float y, float width, float height,
            float size, TextAlignmentOptions align = TextAlignmentOptions.Left)
        {
            var title = Local(page, name, key, x, y, width, height, size, theme.ink, align, true, true);
            title.fontStyle = FontStyles.Bold;
            Fit(title, size * .67f, size);
            return title;
        }

        TMP_Text Local(Transform page, string name, MenuText key, float x, float y, float width,
            float height, float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Left,
            bool heading = false, bool wrap = false)
        {
            var target = Text(name, page, theme, "", x, y, width, height, size, color, align, heading, wrap);
            Localize(key, target);
            return target;
        }

        MenuButtonMotion LocalButton(Transform page, string name, MenuText key, float x, float y,
            float width, float height, MenuButtonStyle style = MenuButtonStyle.Wood)
        {
            var control = Button(name, page, theme, "", x, y, width, height, style:style, fontSize:26);
            Localize(key, control.caption);
            Fit(control.caption, 19, 26);
            return control;
        }

        void Localize(MenuText key, TMP_Text target)
        {
            labels.Add(new MenuLabel { key = key, target = target });
            target.text = MenuLanguage.Get(key, false);
        }

        internal static void InkRule(Transform page, float x, float y, float width) =>
            ColorBlock("Ink rule", page, PaperRule, x, y, width, 1.5f);

        internal static void Fit(TMP_Text label, float min, float max)
        {
            label.enableAutoSizing = true;
            label.fontSizeMin = min;
            label.fontSizeMax = max;
        }

        internal static RawImage Photo(Transform page, MenuTheme theme, float x, float y, float width, float height,
            Sprite mountArt = null)
        {
            var card = Rect("Mounted photograph", page, x, y, width, height);
            var photo = Rect("Photograph", card, 4, 4, width - 8, height - 8).gameObject.AddComponent<RawImage>();
            photo.raycastTarget = false;
            MenuWidgets.SetPhoto(photo, theme.vignette.texture);
            var mount = Image("Photo corners", card, mountArt ? mountArt : theme.bookPhotoMount, 0, 0, width, height, true);
            mount.pixelsPerUnitMultiplier = 1.17f;
            return photo;
        }

        public static void ArrangePreview(JourneyPreviewArrival preview)
        {
            var theme = preview.back.theme;
            var book = preview.world.transform.parent.GetComponent<Image>();
            if (!theme.journeyLetter || book.sprite == theme.journeyLetter)
                return;
            book.sprite = theme.journeyLetter;
            book.type = UnityEngine.UI.Image.Type.Simple;
            Place(book.rectTransform, 468, 245, 984, 614);
            Photo(book.transform, theme, 71, 222, 361, 229);
            InkRule(book.transform, 73, 191, 362);
            foreach (var label in preview.labels)
            {
                if (label.key == MenuText.PreviewLabel)
                    SetText(label.target, 77, 86, 361, 95, 43, theme.ink, TextAlignmentOptions.Left);
                if (label.key == MenuText.PreviewHint)
                    SetText(label.target, 550, 280, 349, 89, 23, MarginalInk, TextAlignmentOptions.TopLeft);
            }
            var oldRule = book.transform.Find("Fine divider");
            var oldOrnament = book.transform.Find("Divider ornament");
            if (oldRule)
                oldRule.gameObject.SetActive(false);
            if (oldOrnament)
                oldOrnament.gameObject.SetActive(false);
            SetText(preview.world, 550, 112, 348, 111, 46, theme.ink, TextAlignmentOptions.Left);
            preview.world.textWrappingMode = TextWrappingModes.Normal;
            SetText(preview.character, 550, 229, 348, 47, 26, MarginalInk, TextAlignmentOptions.Left);
            SetText(preview.status, 550, 383, 348, 72, 23, RedInk, TextAlignmentOptions.TopLeft);
            Place((RectTransform)preview.back.transform, 553, 465, 345, 62);
            Fit(preview.back.caption, 21, 28);
        }

        static void SetText(TMP_Text text, float x, float y, float width, float height, float size, Color color,
            TextAlignmentOptions alignment)
        {
            Place(text.rectTransform, x, y, width, height);
            text.color = color;
            text.alignment = alignment;
            Fit(text, size * .68f, size);
        }

        static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
