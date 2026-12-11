using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public sealed class StartupSetupPanel : MonoBehaviour
    {
        [Serializable]
        public struct LanguageChoice
        {
            public Button button;
            public Image face, lantern, halo;
            public TMP_Text label;
        }

        [Serializable]
        public sealed class Option
        {
            public Button button;
            public TMP_Text value, previous;
            [NonSerialized] public float roll = 1;
        }

        enum Phase { Arrival, Language, ToSettings, Settings, ToLanguage, Leaving }

        public CanvasGroup group, languagePage, settingsPage, current;
        public AnimationClip arrival, pageTurn, departure;
        public MenuLabel[] labels;
        public LanguageChoice vietnamese, english;
        public Option quality, frameLimit, vsync, display, motion;
        public Slider volume;
        public TMP_Text volumeValue;
        public Button nextButton, backButton, continueButton;
        public Selectable[] languageOrder, settingsOrder;

        GameSettings draft;
        MenuAudio audio;
        EventSystem events;
        Option[] options;
        Phase phase;
        float phaseTime, elapsed, languageMix;
        bool wired;

        public bool Accepted { get; private set; }
        public GameSettings Draft => draft;
        public bool IsOpen => gameObject.activeSelf;
        public bool OnLanguagePage => IsOpen && phase == Phase.Language;
        public bool OnSettingsPage => IsOpen && phase == Phase.Settings;
        internal bool IsReady => arrival && pageTurn && departure && languagePage && settingsPage;
        internal float CameraShift { get; private set; }
        internal float DepartureSeconds => draft.reducedMotion ? .20f : departure.length;

        public void Open(GameSettings settings, EventSystem eventSystem, MenuAudio mix)
        {
            WireControls();
            draft = settings.Copy();
            events = eventSystem;
            audio = mix;
            Accepted = false;
            group.alpha = 0;
            group.interactable = true;
            group.blocksRaycasts = false;
            elapsed = CameraShift = 0;
            languageMix = draft.english ? 1 : 0;
            volume.SetValueWithoutNotify(draft.master);
            foreach (var option in options)
                option.roll = 1;
            Refresh(false);
            gameObject.SetActive(true);
            Begin(Phase.Arrival);
            SampleArrival(0);
            DrawControls(0);
        }

        public void Sample(float opacity)
        {
            group.alpha = opacity;
            group.blocksRaycasts = group.interactable && opacity > .25f;
        }

        public void Tick(float step)
        {
            elapsed += step;
            phaseTime += step;
            switch (phase)
            {
                case Phase.Arrival:
                    float entrance = Fraction(phaseTime, draft.reducedMotion ? .27f : arrival.length);
                    SampleArrival(entrance);
                    if (entrance >= 1)
                        Begin(Phase.Language);
                    break;
                case Phase.ToSettings:
                case Phase.ToLanguage:
                    float turn = Fraction(phaseTime, draft.reducedMotion ? .25f : pageTurn.length);
                    bool forward = phase == Phase.ToSettings;
                    SampleTurn(forward ? turn : 1-turn);
                    if (turn >= 1)
                        Begin(forward ? Phase.Settings : Phase.Language);
                    break;
            }
            DrawControls(step);
            HandleTab();
        }

        public void RequestBack()
        {
            if (phase != Phase.Settings)
                return;
            PlayCue(MenuCue.Close);
            Begin(Phase.ToLanguage);
        }

        public void SampleDeparture(float progress)
        {
            if (draft.reducedMotion)
                settingsPage.alpha = 1 - Ease(progress);
            else
                departure.SampleAnimation(gameObject, Mathf.Clamp01(progress)*departure.length);
        }

        public void Hide()
        {
            group.alpha = 0;
            group.blocksRaycasts = false;
            group.interactable = false;
            gameObject.SetActive(false);
        }

        void Begin(Phase next)
        {
            phase = next;
            phaseTime = 0;
            bool inLanguage = next == Phase.Language;
            bool inSettings = next == Phase.Settings;
            EnableInput(languagePage, inLanguage);
            EnableInput(settingsPage, inSettings);
            if (!events)
                return;
            var selected = inLanguage ? (draft.english ? english.button : vietnamese.button)
                         : inSettings ? quality.button : null;
            events.SetSelectedGameObject(selected ? selected.gameObject : null);
        }

        static void EnableInput(CanvasGroup page, bool enabled)
        {
            page.interactable = enabled;
            page.blocksRaycasts = enabled;
        }

        void SampleArrival(float progress)
        {
            if (draft.reducedMotion)
                SampleFade(Ease(progress), 0);
            else
                arrival.SampleAnimation(gameObject, progress*arrival.length);
        }

        void SampleTurn(float progress)
        {
            CameraShift = draft.reducedMotion ? 0 : Ease(progress);
            if (draft.reducedMotion)
                SampleFade(1-Ease(progress), Ease(progress));
            else
                pageTurn.SampleAnimation(gameObject, progress*pageTurn.length);
        }

        void SampleFade(float language, float settings)
        {
            ResetPage(languagePage, language);
            ResetPage(settingsPage, settings);
            current.alpha = 0;
        }

        static void ResetPage(CanvasGroup page, float opacity)
        {
            var rect = (RectTransform)page.transform;
            rect.anchoredPosition = Vector2.zero;
            rect.localScale = Vector3.one;
            page.alpha = opacity;
        }

        void HandleTab()
        {
            var keyboard = Keyboard.current;
            if (!events || keyboard?.tabKey.wasPressedThisFrame != true || (!OnLanguagePage && !OnSettingsPage))
                return;

            var order = OnLanguagePage ? languageOrder : settingsOrder;
            int index = Array.FindIndex(order, control => control.gameObject == events.currentSelectedGameObject);
            int direction = keyboard.shiftKey.isPressed ? -1 : 1;
            if (index < 0)
                index = direction < 0 ? 0 : -1;
            int next = (index + direction + order.Length) % order.Length;
            events.SetSelectedGameObject(order[next].gameObject);
        }

        void WireControls()
        {
            if (wired)
                return;
            wired = true;
            options = new[] { quality, frameLimit, vsync, display, motion };
            vietnamese.button.onClick.AddListener(() => ChooseLanguage(false));
            english.button.onClick.AddListener(() => ChooseLanguage(true));
            nextButton.onClick.AddListener(OpenSettings);
            backButton.onClick.AddListener(RequestBack);
            continueButton.onClick.AddListener(Accept);
            quality.button.onClick.AddListener(() => ChangeSetting(() => draft.environmentQuality = (draft.environmentQuality + 1) % 3));
            frameLimit.button.onClick.AddListener(() => ChangeSetting(draft.CycleFrameLimit));
            vsync.button.onClick.AddListener(() => ChangeSetting(() => draft.vsync = !draft.vsync));
            display.button.onClick.AddListener(() => ChangeSetting(() => draft.fullscreen = !draft.fullscreen));
            motion.button.onClick.AddListener(() => ChangeSetting(() => draft.reducedMotion = !draft.reducedMotion));
            volume.onValueChanged.AddListener(ChangeVolume);
        }

        void ChooseLanguage(bool useEnglish)
        {
            if (phase != Phase.Language || draft.english == useEnglish)
                return;
            draft.english = useEnglish;
            Refresh(false);
            PlayCue(MenuCue.Click);
        }

        void OpenSettings()
        {
            if (phase != Phase.Language)
                return;
            PlayCue(MenuCue.Open);
            Begin(Phase.ToSettings);
        }

        void ChangeSetting(Action change)
        {
            if (phase != Phase.Settings)
                return;
            change();
            if (draft.reducedMotion)
                CameraShift = 0;
            Refresh(!draft.reducedMotion);
            PlayCue(MenuCue.Click);
        }

        void ChangeVolume(float value)
        {
            if (phase != Phase.Settings)
                return;
            draft.master = value;
            ShowVolume();
            if (Application.IsPlaying(gameObject))
                audio.SetLevels(draft);
        }

        void Accept()
        {
            if (phase != Phase.Settings)
                return;
            Accepted = true;
            group.interactable = false;
            group.blocksRaycasts = false;
            Begin(Phase.Leaving);
        }

        void Refresh(bool roll)
        {
            foreach (var label in labels)
                label.target.text = Local(label.key);
            SetValue(quality, Local(draft.environmentQuality switch
            {
                0 => MenuText.Low,
                1 => MenuText.Medium,
                _ => MenuText.High
            }), roll);
            SetValue(frameLimit, MenuLanguage.FrameLimit(draft, draft.english), roll);
            SetValue(vsync, Local(draft.vsync ? MenuText.Yes : MenuText.No), roll);
            SetValue(display, Local(draft.fullscreen ? MenuText.FullscreenOn : MenuText.Windowed), roll);
            SetValue(motion, Local(draft.reducedMotion ? MenuText.Yes : MenuText.No), roll);
            ShowVolume();
        }

        static void SetValue(Option option, string text, bool roll)
        {
            if (option.value.text == text)
                return;
            option.previous.text = option.value.text;
            option.value.text = text;
            option.roll = roll ? 0 : 1;
        }

        void DrawControls(float step)
        {
            bool reduced = draft.reducedMotion;
            languageMix = reduced ? (draft.english ? 1 : 0)
                : Mathf.MoveTowards(languageMix, draft.english ? 1 : 0, step*6.5f);
            float wick = reduced ? .72f : .74f + .13f*Mathf.Sin(elapsed*4.3f) + .08f*Mathf.Sin(elapsed*6.7f);
            DrawLanguage(vietnamese, 1-languageMix, wick);
            DrawLanguage(english, languageMix, wick);
            foreach (var option in options)
            {
                option.roll = reduced ? 1 : Mathf.Min(1, option.roll + step/.25f);
                float roll = Ease(option.roll);
                DrawValue(option.value, -34*(1-roll), roll);
                DrawValue(option.previous, 34*roll, 1-roll);
            }
        }

        static void DrawLanguage(LanguageChoice choice, float intensity, float wick)
        {
            Alpha(choice.face, intensity);
            Alpha(choice.halo, intensity*.62f*wick);
            choice.lantern.color = Color.Lerp(new Color(.74f, .80f, .77f, .64f), Color.white, intensity);
            choice.label.color = Color.Lerp(new Color32(205, 217, 213, 255), new Color32(255, 232, 181, 255), intensity);
        }

        static void DrawValue(TMP_Text text, float y, float opacity)
        {
            var rect = text.rectTransform;
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
            Alpha(text, opacity);
        }

        static void Alpha(Graphic graphic, float value)
        {
            var color = graphic.color;
            color.a = value;
            graphic.color = color;
        }

        void ShowVolume() => volumeValue.text = $"{Mathf.RoundToInt(draft.master * 100)}%";
        void PlayCue(MenuCue cue)
        {
            if (Application.IsPlaying(gameObject))
                audio.Play(cue);
        }

        string Local(MenuText key) => MenuLanguage.Get(key, draft.english);
        static float Ease(float value) => Mathf.SmoothStep(0, 1, value);
        static float Fraction(float elapsed, float duration) => Mathf.Clamp01(elapsed / duration);
    }
}
