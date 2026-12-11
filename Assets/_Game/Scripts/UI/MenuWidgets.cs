using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public enum MenuButtonStyle { Wood, Gold, Danger, Navigation, PlayPrimary }

    public static class MenuWidgets
    {
        public const float StageWidth = 1920, StageHeight = 1080;

        public static RectTransform Rect(string name, Transform parent, float x, float y, float width, float height)
        {
            var node = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            node.SetParent(parent, false);
            node.anchorMin = node.anchorMax = node.pivot = new Vector2(0, 1);
            node.anchoredPosition = new Vector2(x, -y);
            node.sizeDelta = new Vector2(width, height);
            return node;
        }

        public static void Stretch(RectTransform node, float padding = 0)
        {
            node.anchorMin = Vector2.zero;
            node.anchorMax = Vector2.one;
            node.offsetMin = new Vector2(padding, padding);
            node.offsetMax = new Vector2(-padding, -padding);
        }

        public static Image Image(string name, Transform parent, Sprite sprite, float x, float y,
            float width, float height, bool slice = false)
        {
            var image = Rect(name, parent, x, y, width, height).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            if (slice)
            {
                image.type = UnityEngine.UI.Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = .72f;
            }
            return image;
        }

        public static Image ColorBlock(string name, Transform parent, Color color, float x, float y,
            float width, float height, bool hit = false)
        {
            var image = Image(name, parent, null, x, y, width, height);
            image.color = color;
            image.raycastTarget = hit;
            return image;
        }

        public static TextMeshProUGUI Text(string name, Transform parent, MenuTheme theme, string value,
            float x, float y, float width, float height, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Left, bool heading = false, bool wrap = false)
        {
            var text = Rect(name, parent, x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = heading ? theme.titleFont : theme.textFont;
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = align;
            text.raycastTarget = false;
            text.richText = false;
            text.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Truncate;
            return text;
        }

        public static void Outline(TMP_Text text, Color32 color, float thickness = .20f)
        {
            text.outlineColor = color;
            text.outlineWidth = thickness;
        }

        public static MenuButtonMotion Button(string name, Transform parent, MenuTheme theme, string label,
            float x, float y, float width, float height, Sprite icon = null,
            MenuButtonStyle style = MenuButtonStyle.Wood, float fontSize = 24)
        {
            var root = Rect(name, parent, x, y, width, height);
            var target = root.gameObject.AddComponent<UnityEngine.UI.Image>();
            target.color = Color.clear;
            var face = Image("Wooden Face", root, theme.wood, 0, 0, width, height, true);
            Stretch(face.rectTransform);
            face.rectTransform.pivot = new Vector2(.5f, .5f);
            var button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            button.transition = Selectable.Transition.None;
            var caption = Text("Label", face.transform, theme, label, 16, 0, width - 32, height,
                fontSize, theme.cream,
                TextAlignmentOptions.Center, true);
            if (icon)
            {
                var mark = Image("Icon", face.transform, icon, 23, (height - 35) * .5f, 35, 35);
                mark.preserveAspect = true;
                caption.rectTransform.offsetMin += new Vector2(28, 0);
            }
            var motion = root.gameObject.AddComponent<MenuButtonMotion>();
            motion.theme = theme;
            motion.style = style;
            motion.face = face;
            motion.caption = caption;
            motion.button = button;
            motion.icon = face.transform.Find("Icon")?.GetComponent<Image>();
            motion.Refresh();
            return motion;
        }

        public static TMP_InputField Input(string name, Transform parent, MenuTheme theme, string placeholder,
            float x, float y, float width, float height, int limit)
        {
            var frame = Image(name, parent, theme.field, x, y, width, height, true);
            frame.raycastTarget = true;
            var input = frame.gameObject.AddComponent<TMP_InputField>();
            input.targetGraphic = frame;
            var colors = input.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, .94f, .81f);
            colors.selectedColor = new Color(1f, .88f, .68f);
            input.colors = colors;
            var viewport = Rect("Viewport", frame.transform, 18, 0, width - 36, height);
            viewport.gameObject.AddComponent<RectMask2D>();
            var text = Text("Text", viewport, theme, "", 0, 0, width - 36, height, 25, theme.cream);
            var hint = Text("Placeholder", viewport, theme, placeholder, 0, 0, width - 36, height, 24, theme.muted);
            text.overflowMode = TextOverflowModes.Overflow;
            input.textViewport = viewport;
            input.textComponent = text;
            input.placeholder = hint;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.characterLimit = limit * 8;
            input.customCaretColor = true;
            input.caretColor = theme.goldInk;
            input.selectionColor = new Color(.62f, .37f, .16f, .68f);
            input.richText = false;
            return input;
        }

        public static Slider Slider(string name, Transform parent, MenuTheme theme, float x, float y, float width)
        {
            const float height = 38;
            var root = Rect(name, parent, x, y, width, height);
            var track = Image("Track", root, theme.track, 0, 10, width, 18, true);
            track.raycastTarget = true;
            var fillArea = Rect("Fill Area", root, 12, 16, width - 24, 6);
            var fill = ColorBlock("Fill", fillArea, new Color(.84f, .55f, .25f), 0, 0, 0, 0);
            Stretch(fill.rectTransform);
            var handleArea = Rect("Handle Area", root, 15, 0, width - 30, height);
            var knob = Image("Handle", handleArea, theme.knob, -14, 0, 28, height, true);
            knob.rectTransform.pivot = new Vector2(.5f, .5f);
            knob.rectTransform.anchorMin = Vector2.zero;
            knob.rectTransform.anchorMax = Vector2.up;
            knob.rectTransform.anchoredPosition = Vector2.zero;
            knob.rectTransform.sizeDelta = new Vector2(23, -6);
            knob.raycastTarget = true;
            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = knob.rectTransform;
            slider.targetGraphic = knob;
            var colors = slider.colors;
            colors.highlightedColor = new Color(1f, .97f, .80f);
            colors.selectedColor = new Color(1f, .84f, .47f);
            slider.colors = colors;
            slider.minValue = 0;
            slider.maxValue = 1;
            return slider;
        }

        public static ScrollRect Scroll(string name, Transform parent, MenuTheme theme, float x, float y,
            float width, float height)
        {
            var root = Rect(name, parent, x, y, width, height);
            ColorBlock("Scroll Bounds", root, Color.clear, 0, 0, width, height, true);
            var viewport = Rect("Viewport", root, 0, 0, width - 28, height);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = Rect("Content", viewport, 0, 0, width - 28, height);
            content.anchorMax = new Vector2(1, 1);
            content.sizeDelta = new Vector2(0, height);
            var gutter = Image("Scrollbar", root, theme.journalScrollTrack, width - 18, 0, 17, height, true);
            gutter.raycastTarget = true;
            var handleArea = Rect("Sliding Area", gutter.transform, 0, 0, 17, height);
            Stretch(handleArea, 2);
            var handle = Image("Handle", handleArea, theme.journalScrollThumb, 0, 0, 0, 0, true);
            Stretch(handle.rectTransform);
            var bar = gutter.gameObject.AddComponent<Scrollbar>();
            bar.targetGraphic = handle;
            bar.handleRect = handle.rectTransform;
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.navigation = new Navigation { mode = Navigation.Mode.None };
            var scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.verticalScrollbar = bar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            scroll.scrollSensitivity = 34;
            return scroll;
        }

        public static void Rule(Transform parent, MenuTheme theme, float x, float y, float width, float opacity = .5f)
        {
            var tint = theme.goldInk;
            tint.a = opacity;
            ColorBlock("Fine divider", parent, tint, x, y, width, 1.5f);
            var star = Image("Divider ornament", parent, theme.star, x + width/2 - 7, y - 6, 14, 14);
            star.preserveAspect = true;
            star.color = new Color(1, 1, 1, Mathf.Min(1, opacity + .27f));
        }

        public static void SetPhoto(RawImage photo, Texture texture)
        {
            photo.texture = texture;
            if (!texture)
                return;
            Vector2 size = photo.rectTransform.sizeDelta;
            float aspect = (float)texture.width / texture.height / (size.x / size.y);
            float width = Mathf.Min(1, 1 / aspect);
            float height = Mathf.Min(1, aspect);
            photo.uvRect = new UnityEngine.Rect((1 - width) * .5f, (1 - height) * .5f, width, height);
        }
    }
}
