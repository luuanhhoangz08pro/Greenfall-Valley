using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public sealed class MenuButtonMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
    {
        public MenuTheme theme;
        public MenuButtonStyle style;
        public Image face;
        public Image icon;
        public TMP_Text caption;
        public Button button;

        public static bool ReducedMotion { private get; set; }
        bool IsTextNavigation => style is MenuButtonStyle.Navigation or MenuButtonStyle.PlayPrimary;
        bool pointer, held, focused;
        Coroutine motion;

        void Awake()
        {
            button = GetComponent<Button>();
            if (IsTextNavigation && face && caption && theme)
                SetNavigationLayout();
            button.onClick.AddListener(PlayClick);
        }

        void OnEnable()
        {
            if (IsTextNavigation && face && caption && theme && caption.fontStyle != FontStyles.UpperCase)
                SetNavigationLayout();
            Refresh();
        }
        void OnDisable()
        {
            pointer = held = focused = false;
            motion = null;
            if (face)
                face.rectTransform.localScale = Vector3.one;
        }

        public void SetInteractable(bool value)
        {
            button.interactable = value;
            if (!value)
                held = pointer = false;
            Refresh();
        }

        public void SetNavigationLayout()
        {
            bool primary = style == MenuButtonStyle.PlayPrimary;
            face.name = "Focus Glow";
            face.type = Image.Type.Simple;
            face.preserveAspect = false;
            var label = caption.rectTransform;
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.offsetMin = new Vector2(8, 0);
            label.offsetMax = new Vector2(-8, 0);
            caption.font = theme.titleFont;
            if (theme.navigationText)
                caption.fontSharedMaterial = theme.navigationText;
            caption.fontStyle = FontStyles.UpperCase;
            caption.fontSize = primary ? 36 : 32;
            caption.alignment = TextAlignmentOptions.Center;
            caption.characterSpacing = 2.4f;
            RefreshArtwork(button.IsInteractable());

            var inlay = face.transform.Find("Icon Inlay");
            if (inlay)
                inlay.gameObject.SetActive(false);

            if (icon)
                icon.gameObject.SetActive(false);
        }

        public void Refresh()
        {
            if (!face || !theme || !button || !caption)
                return;

            bool interactable = button.IsInteractable();
            RefreshArtwork(interactable);
            if (IsTextNavigation && ReducedMotion && face.enabled)
                face.color = Color.white;
            if (!Application.IsPlaying(gameObject) || !isActiveAndEnabled)
                return;
            float target = ReducedMotion || !interactable ? 1 : held ? .976f : pointer ? 1.02f : 1;
            if (motion != null)
                StopCoroutine(motion);
            motion = StartCoroutine(Animate(target));
        }

        internal void RefreshForEntrance() => RefreshArtwork(button.interactable);

        void RefreshArtwork(bool interactable)
        {
            face.sprite = ResolveFace(interactable);
            if (IsTextNavigation)
            {
                bool visible = face.sprite != null;
                if (!visible || !face.enabled)
                    face.color = new Color(1, 1, 1, 0);
                face.enabled = visible;
                caption.color = !interactable ? new Color32(182, 173, 165, 255)
                    : pointer || focused ? new Color32(255, 249, 224, 255)
                    : new Color32(240, 231, 213, 255);
                return;
            }
            caption.color = interactable ? theme.cream : theme.muted * new Color(.76f, .76f, .76f, 1);
            if (icon)
                icon.color = interactable ? Color.white : new Color(.67f, .62f, .58f, .8f);
        }

        Sprite ResolveFace(bool interactable)
        {
            if (!interactable)
                return style is MenuButtonStyle.Navigation or MenuButtonStyle.PlayPrimary
                    ? theme.navigationDisabled : theme.disabled;

            (Sprite rest, Sprite hover, Sprite down, Sprite selection) frames = style switch
            {
                MenuButtonStyle.Navigation => (theme.navigation.normal, theme.navigation.hover,
                    theme.navigation.pressed, theme.navigation.selected),
                MenuButtonStyle.PlayPrimary => (theme.playPrimary.normal, theme.playPrimary.hover,
                    theme.playPrimary.pressed, theme.playPrimary.selected),
                MenuButtonStyle.Gold => (theme.gold, theme.goldHover, theme.goldDown, theme.goldFocus),
                MenuButtonStyle.Danger => (theme.danger, theme.dangerHover, theme.dangerDown, theme.dangerFocus),
                _ => (theme.wood, theme.woodHover, theme.woodDown, theme.woodFocus)
            };
            if (held && frames.down)
                return frames.down;
            if (pointer && frames.hover)
                return frames.hover;
            if (focused && frames.selection)
                return frames.selection;
            return frames.rest;
        }

        IEnumerator Animate(float target)
        {
            float start = face.rectTransform.localScale.x;
            float startAlpha = face.color.a;
            bool revealGlow = IsTextNavigation && face.enabled && startAlpha < 1;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / .13f)
            {
                float eased = 1 - (1-t)*(1-t);
                float value = Mathf.Lerp(start, target, eased);
                face.rectTransform.localScale = new Vector3(value, value, 1);
                if (revealGlow)
                    face.color = new Color(1, 1, 1, Mathf.Lerp(startAlpha, 1, eased));
                yield return null;
            }
            face.rectTransform.localScale = new Vector3(target, target, 1);
            if (revealGlow)
                face.color = Color.white;
            motion = null;
        }

        void PlayClick()
        {
            if (button.IsInteractable())
                MenuAudio.Current?.Play(MenuCue.Click);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            pointer = button.IsInteractable();
            if (pointer)
                MenuAudio.Current?.Play(MenuCue.Hover);
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            pointer = held = false;
            Refresh();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && button.IsInteractable())
            {
                held = true;
                Refresh();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            held = false;
            Refresh();
        }

        public void OnSelect(BaseEventData eventData) { focused = true; Refresh(); }
        public void OnDeselect(BaseEventData eventData) { focused = held = false; Refresh(); }

        public void OnSubmit(BaseEventData eventData)
        {
            if (button.IsInteractable() && isActiveAndEnabled)
                StartCoroutine(PressBriefly());
        }

        IEnumerator PressBriefly()
        {
            held = true;
            Refresh();
            yield return new WaitForSecondsRealtime(.11f);
            held = false;
            Refresh();
        }
    }
}
