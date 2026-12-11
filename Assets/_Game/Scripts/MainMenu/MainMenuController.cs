using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public sealed class MainMenuController : MonoBehaviour
    {
        public MenuSceneView view;
        public MenuAudio audioService;
        public MenuAmbience ambience;
        public DefaultMenuSettings defaults;
        public EventSystem events;
        public SceneLoadingService sceneLoading;

        SaveGameService saveService;
        GameSettingsService settingsService;
        SaveBrowser browser;
        SettingsScreenController options;
        MenuNavigation navigation;
        GameSettings settings, pendingDisplay;
        MenuState returnState;
        Action accepted;
        Action canceled;
        bool processing;
        double displayDeadline;
        int lastDisplaySecond;
        float idleLogoElapsed;
        Vector2 logoOrigin;
        GameObject scrollSelection;
        static bool openingSeen;

        public MenuState State { get; private set; } = MenuState.Booting;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOpening() => openingSeen = false;

        IEnumerator Start()
        {
            string dataPath = MenuPaths.DataRoot;
            saveService = new SaveGameService(Path.Combine(dataPath, "Saves"));
            settingsService = new GameSettingsService(dataPath, defaults.values);
            settings = settingsService.Read();
            navigation = new MenuNavigation(events, view.main, view.newGame, view.load,
                view.settings, view.confirm, view.error, view.loading.screen) { BookArtwork = view.theme.openBook };
            browser = new SaveBrowser(view, saveService, LoadSlot, AskDelete, RebuildSaveFocus);
            options = new SettingsScreenController(view.options, audioService, ApplySettings, ResetSettings, Back);
            logoOrigin = view.logo.anchoredPosition;
            view.ArrangeNavigation();
            BindActions();
            ApplyPreferenceEffects(settings);
            view.version.text = $"v{Application.version}";
            view.copyright.text = defaults.copyright;
            Localize();
            browser.Refresh(settings.english);
            UpdateMute();
            bool hasSetup = view.startup && view.startup.configuration && view.startup.configuration.IsReady;
            bool playOpening = !openingSeen && (view.prologue || hasSetup);
            bool playFilm = playOpening && hasSetup;
            Task<bool> settingsWrite = null;
            audioService.PreloadAmbience();
            if (playOpening)
            {
                openingSeen = true;
                State = MenuState.Prologue;
                if (playFilm)
                    yield return view.startup.Play(events, audioService, settings,
                        choice => settingsWrite = ApplyStartupSettings(choice),
                        () =>
                        {
                            if (view.prologue)
                                view.prologue.PrepareBehindFilm(view, settings.english, settings.reducedMotion);
                        });
            }
            audioService.Begin(settings);
            if (playOpening && view.prologue)
                yield return view.prologue.Play(view, events, audioService, settings.english, settings.reducedMotion, playFilm);
            else if (!playOpening)
                yield return null;
            while (settingsWrite is { IsCompleted: false })
                yield return null;
            ShowMenu(animate: !playOpening);
            if (settingsWrite != null && !settingsWrite.GetAwaiter().GetResult())
                ShowError(MenuText.StartupSettingsNotSaved);
        }

        Task<bool> ApplyStartupSettings(GameSettings choice)
        {
            bool changed = !settings.languageChosen || choice.english != settings.english || !choice.SameDisplay(settings) ||
                choice.environmentQuality != settings.environmentQuality || choice.frameLimit != settings.frameLimit ||
                choice.vsync != settings.vsync || choice.reducedMotion != settings.reducedMotion || choice.master != settings.master;
            choice.languageChosen = true;
            settings = choice;
            var writing = changed ? settingsService.TrySaveInBackground(choice) : null;
            ApplyPreferenceEffects(settings);
            if (view.prologue && view.prologue.gameObject.activeSelf)
                view.prologue.Sample(0, settings.reducedMotion, afterFilm: true);
            Localize();
            browser.SetLanguage(settings.english);
            UpdateMute();
            return writing;
        }

        void BindActions()
        {
            view.createButton.button.onClick.AddListener(OpenNew);
            view.continueButton.button.onClick.AddListener(ContinueLatest);
            view.loadButton.button.onClick.AddListener(() => OpenLoad());
            view.settingsButton.button.onClick.AddListener(OpenSettings);
            view.exitButton.button.onClick.AddListener(AskExit);
            view.mute.button.onClick.AddListener(ToggleMute);
            view.createConfirm.button.onClick.AddListener(CreateJourney);
            view.newBack.button.onClick.AddListener(Back);
            view.loadBack.button.onClick.AddListener(Back);
            view.confirmYes.button.onClick.AddListener(() => accepted?.Invoke());
            view.confirmNo.button.onClick.AddListener(() => canceled?.Invoke());
            view.errorOkay.button.onClick.AddListener(CloseOverlay);
            view.character.onValueChanged.AddListener(_ => view.newGameNote.text = "");
            view.world.onValueChanged.AddListener(_ => view.newGameNote.text = "");
        }

        void Update()
        {
            if (navigation == null)
                return;
            navigation.Tick(Time.unscaledDeltaTime);
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                Back();
            if (State == MenuState.ConfirmDisplay)
                TickDisplayConfirmation();

            if (State == MenuState.MainMenu && !settings.reducedMotion)
            {
                idleLogoElapsed += Time.unscaledDeltaTime;
                var glow = view.logoGlow.color;
                glow.a = .23f + .16f*Mathf.Pow(Mathf.Max(0, Mathf.Sin(idleLogoElapsed * .8f)), 5);
                view.logoGlow.color = glow;
                view.logo.anchoredPosition = logoOrigin + new Vector2(0, 2*Mathf.Sin(idleLogoElapsed*.76f));
            }

            if (State == MenuState.LoadGame)
                KeepFocusedSaveVisible();
        }

        void KeepFocusedSaveVisible()
        {
            var focused = events.currentSelectedGameObject;
            if (focused == scrollSelection)
                return;
            scrollSelection = focused;
            if (!focused || !focused.transform.IsChildOf(view.saves.content))
                return;
            if (browser.SelectFocused(focused))
                RebuildSaveFocus(focused.GetComponent<Selectable>());
            if (view.saves.velocity.sqrMagnitude > 4)
                return;
            var rect = (RectTransform)focused.transform;
            var viewport = view.saves.viewport;
            var local = viewport.InverseTransformPoint(rect.TransformPoint(rect.rect.center));
            float visible = viewport.rect.height;
            float range = view.saves.content.rect.height - visible;
            if (range <= 0)
                return;
            const float edge = 42;
            float overflow = local.y > -edge ? local.y + edge : local.y < -visible + edge ? local.y + visible - edge : 0;
            if (Mathf.Abs(overflow) > .1f)
                view.saves.verticalNormalizedPosition = Mathf.Clamp01(view.saves.verticalNormalizedPosition + overflow/range);
        }

        void ShowMenu(Selectable focus = null, bool animate = true)
        {
            if (processing)
                return;
            view.ArrangeNavigation();
            browser.ClearList();
            State = MenuState.MainMenu;
            navigation.Show(view.main, focus ? focus : view.createButton.button, animate);
        }

        void OpenNew()
        {
            if (State != MenuState.MainMenu)
                return;
            view.character.SetTextWithoutNotify("");
            view.world.SetTextWithoutNotify("");
            view.newGameNote.text = "";
            State = MenuState.NewGame;
            audioService.Play(MenuCue.Open);
            navigation.Show(view.newGame, view.character);
        }

        void OpenLoad(bool fromFailure = false)
        {
            if (processing || (!fromFailure && State != MenuState.MainMenu))
                return;
            State = MenuState.LoadGame;
            scrollSelection = null;
            browser.Refresh(settings.english);
            navigation.Show(view.load);
            browser.DrawList();
            RebuildSaveFocus(browser.SelectedButton ?? view.loadBack.button);
            if (!fromFailure)
                audioService.Play(MenuCue.Open);
        }

        void RebuildSaveFocus(Selectable focus)
        {
            navigation.RebuildFocus(focus);
            browser.LinkPages();
        }

        void OpenSettings()
        {
            if (State != MenuState.MainMenu)
                return;
            options.Bind(settings);
            State = MenuState.Settings;
            navigation.Show(view.settings);
            audioService.Play(MenuCue.Open);
        }

        void CreateJourney()
        {
            if (State != MenuState.NewGame || processing)
                return;
            if (!SaveGameService.TryName(view.character.text, SaveGameService.CharacterLimit, out var character))
            {
                InputProblem(MenuText.InvalidCharacter, view.character);
                return;
            }
            if (!SaveGameService.TryName(view.world.text, SaveGameService.WorldLimit, out var world))
            {
                InputProblem(MenuText.InvalidWorld, view.world);
                return;
            }
            view.character.SetTextWithoutNotify(character);
            view.world.SetTextWithoutNotify(world);
            BeginJourney(saveService.Prepare(character, world, MenuPaths.JourneyPreview), true);
        }

        void InputProblem(MenuText issue, Selectable input)
        {
            view.newGameNote.text = Local(issue);
            navigation.Focus(input);
            audioService.Play(MenuCue.Error);
        }

        void ContinueLatest()
        {
            if (State != MenuState.MainMenu || processing || browser.Latest == null)
                return;
            LoadSlot(browser.Latest.Id);
        }

        void LoadSlot(string id)
        {
            if (processing || State is not (MenuState.LoadGame or MenuState.MainMenu))
                return;

            var slot = saveService.Read(id);
            if (slot.Status == SaveStatus.Ready)
                BeginJourney(slot.Record, false);
            else
            {
                OpenLoad(true);
                ShowError(MenuText.SaveLoadError);
            }
        }

        void BeginJourney(SaveRecord record, bool isNew)
        {
            processing = true;
            State = MenuState.Loading;
            view.createConfirm.SetInteractable(false);
            view.loading.PrepareForJourney(settings.reducedMotion);
            navigation.Show(view.loading.screen);
            audioService.Play(MenuCue.Confirm);
            if (!sceneLoading.Begin(record, isNew, settings.english, saveService, view.loading, UpdateJourneyLoading,
                    () => JourneyFailed(isNew)))
                JourneyFailed(isNew);
        }

        void UpdateJourneyLoading(float progress, MenuText stage) => view.loading.SetProgress(progress, Local(stage));

        void JourneyFailed(bool isNew)
        {
            processing = false;
            view.createConfirm.SetInteractable(true);
            if (isNew)
            {
                State = MenuState.NewGame;
                navigation.Show(view.newGame, view.createConfirm.button);
            }
            else
                OpenLoad(true);
            ShowError(isNew ? MenuText.SaveCreateError : MenuText.SaveLoadError);
        }

        void AskDelete(SaveSlot slot)
        {
            if (State != MenuState.LoadGame || processing)
                return;
            var message = string.Format(Local(MenuText.DeleteBody), browser.DisplayName(slot));
            Confirm(MenuState.ConfirmDelete, MenuText.ConfirmDelete, message, MenuText.Delete, MenuText.Cancel, () =>
            {
                CloseOverlay();
                try
                {
                    saveService.Delete(slot.Id);
                    audioService.Play(MenuCue.Confirm);
                    browser.Refresh(settings.english);
                    browser.DrawList();
                    RebuildSaveFocus(browser.SelectedButton ?? view.loadBack.button);
                }
                catch (Exception error) when (SaveGameService.IsStorageError(error))
                {
                    browser.Refresh(settings.english);
                    browser.DrawList();
                    RebuildSaveFocus(browser.SelectedButton ?? view.loadBack.button);
                    ShowError(MenuText.SaveDeleteError);
                }
            });
        }

        void AskExit()
        {
            if (State != MenuState.MainMenu)
                return;
            Confirm(MenuState.ConfirmExit, MenuText.ExitHeading, Local(MenuText.ExitBody),
                MenuText.ExitGame, MenuText.Back, Quit);
        }

        void Quit()
        {
            if (State != MenuState.ConfirmExit || processing)
                return;
            processing = true;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void ToggleMute()
        {
            if (State != MenuState.MainMenu)
                return;
            var next = settings.Copy();
            next.muted = !next.muted;
            CommitSettings(next);
        }

        void ResetSettings()
        {
            if (State != MenuState.Settings)
                return;
            var values = settingsService.Defaults();
            options.Bind(values);
            audioService.SetLevels(values);
        }

        void ApplySettings()
        {
            if (State != MenuState.Settings)
                return;
            var next = options.Draft.Copy();
            next.languageChosen = settings.languageChosen || next.english != settings.english;
            if (settings.SameDisplay(next))
            {
                if (CommitSettings(next))
                    ShowSettingsSaved();
                return;
            }

            pendingDisplay = next;
            GameSettingsService.ApplyGraphics(next);
            displayDeadline = Time.realtimeSinceStartupAsDouble + 15;
            lastDisplaySecond = 15;
            Confirm(MenuState.ConfirmDisplay, MenuText.DisplayHeading, DisplayMessage(15),
                MenuText.Keep, MenuText.Revert, KeepDisplay, RestoreDisplay);
        }

        string DisplayMessage(int seconds) => string.Format(Local(MenuText.DisplayBody), seconds);

        void TickDisplayConfirmation()
        {
            int seconds = (int)Math.Ceiling(displayDeadline - Time.realtimeSinceStartupAsDouble);
            if (seconds <= 0)
                RestoreDisplay();
            else if (seconds != lastDisplaySecond)
            {
                lastDisplaySecond = seconds;
                view.confirmBody.text = DisplayMessage(seconds);
            }
        }

        void KeepDisplay()
        {
            var next = pendingDisplay;
            pendingDisplay = null;
            CloseOverlay();
            if (CommitSettings(next))
                ShowSettingsSaved();
        }

        void RestoreDisplay()
        {
            pendingDisplay = null;
            ApplyPreferenceEffects(settings);
            options.Bind(settings);
            CloseOverlay();
        }

        bool CommitSettings(GameSettings value)
        {
            try
            {
                settingsService.Save(value);
            }
            catch (Exception error) when (SaveGameService.IsStorageError(error))
            {
                ApplyPreferenceEffects(settings);
                ShowError(MenuText.SaveSettingsError);
                return false;
            }

            bool changedLanguage = settings.english != value.english;
            settings = value;
            ApplyPreferenceEffects(settings);
            if (changedLanguage)
            {
                Localize();
                browser.Refresh(settings.english);
            }
            UpdateMute();
            return true;
        }

        void ShowSettingsSaved()
        {
            options.Bind(settings);
            view.options.status.text = Local(MenuText.SettingsSaved);
            audioService.Play(MenuCue.Confirm);
        }

        void ApplyPreferenceEffects(GameSettings value)
        {
            navigation.ReducedMotion = value.reducedMotion;
            MenuButtonMotion.ReducedMotion = value.reducedMotion;
            audioService.SetLevels(value);
            GameSettingsService.ApplyGraphics(value);
            ambience.Apply(value.reducedMotion, value.environmentQuality);
            var glow = view.logoGlow.color;
            glow.a = value.reducedMotion ? .18f : .28f;
            view.logoGlow.color = glow;
            if (value.reducedMotion)
                view.logo.anchoredPosition = logoOrigin;
        }

        void Localize()
        {
            view.Localize(settings.english);
            options.SetLanguage(settings.english);
        }

        void UpdateMute()
        {
            view.mute.icon.sprite = settings.muted ? view.theme.mute : view.theme.sound;
            view.muteTip.text = Local(settings.muted ? MenuText.Unmute : MenuText.Mute);
        }

        void Confirm(MenuState modal, MenuText title, string message, MenuText yes, MenuText no, Action confirm, Action cancel = null)
        {
            returnState = State;
            State = modal;
            accepted = confirm;
            canceled = cancel ?? CloseOverlay;
            view.confirmTitle.text = Local(title);
            view.confirmIllustration.sprite = modal switch
            {
                MenuState.ConfirmDelete => view.theme.delete,
                MenuState.ConfirmExit => view.theme.exit,
                _ => view.theme.settings
            };
            view.confirmBody.text = message;
            view.confirmYes.caption.text = Local(yes);
            view.confirmNo.caption.text = Local(no);
            audioService.Play(MenuCue.Open);
            navigation.OpenOverlay(view.confirm, view.confirmNo.button);
        }

        void ShowError(MenuText error)
        {
            returnState = State;
            State = MenuState.Error;
            view.errorBody.text = Local(error);
            audioService.Play(MenuCue.Error);
            navigation.OpenOverlay(view.error, view.errorOkay.button);
        }

        void CloseOverlay()
        {
            State = returnState;
            accepted = canceled = null;
            navigation.CloseOverlay();
            if (State == MenuState.LoadGame)
                browser.LinkPages();
            audioService.Play(MenuCue.Close);
        }

        public void Back()
        {
            switch (State)
            {
                case MenuState.Booting:
                case MenuState.Loading: return;
                case MenuState.Prologue:
                    if (view.startup && view.startup.isActiveAndEnabled)
                        view.startup.RequestSkip();
                    else if (view.prologue)
                        view.prologue.RequestSkip();
                    return;
                case MenuState.ConfirmDelete:
                case MenuState.ConfirmExit:
                case MenuState.ConfirmDisplay: canceled?.Invoke(); return;
                case MenuState.Error: CloseOverlay(); return;
                case MenuState.MainMenu: AskExit(); return;
                case MenuState.NewGame:
                    view.character.DeactivateInputField();
                    view.world.DeactivateInputField();
                    ShowMenu(view.createButton.button);
                    break;
                case MenuState.LoadGame: ShowMenu(view.loadButton.button); break;
                case MenuState.Settings:
                    audioService.SetLevels(settings);
                    ShowMenu(view.settingsButton.button);
                    break;
            }
            audioService.Play(MenuCue.Close);
        }

        string Local(MenuText key) => MenuLanguage.Get(key, settings.english);
        void OnDestroy() => browser?.ClearList();
    }
}
