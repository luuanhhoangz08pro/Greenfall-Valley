#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using InputPointer = UnityEngine.InputSystem.Pointer;

namespace Willowhaven.MainMenu.Tests
{
    public sealed class MenuPlayModeTests
    {
        static readonly string Evidence = Path.GetFullPath("Temp/WillowhavenQA");
        string sandbox;
        SaveGameService saves;
        InputDevice[] liveControls;
        MainMenuController Menu => UnityEngine.Object.FindFirstObjectByType<MainMenuController>();

        [UnitySetUp]
        public IEnumerator Begin()
        {
            sandbox = Path.Combine(Path.GetTempPath(), "WillowhavenQA-" + Guid.NewGuid().ToString("N"));
            MenuPaths.VerificationDataRoot = sandbox;
            saves = new SaveGameService(Path.Combine(sandbox, "Saves"));
            liveControls = InputSystem.devices.Where(device => device.enabled &&
                device is Keyboard or InputPointer or Gamepad or Joystick).ToArray();
            foreach (var device in liveControls)
                InputSystem.DisableDevice(device);
            Directory.CreateDirectory(Evidence);
            Assert.That(SceneUtility.GetScenePathByBuildIndex(0), Is.EqualTo(MenuPaths.MainMenu), "AC-001 startup scene");
            yield return SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
            yield return Until(() => Menu && Menu.State != MenuState.Booting);
            if (Menu.State == MenuState.Prologue && Menu.view.startup)
            {
                yield return Until(() => Menu.State == MenuState.MainMenu || Menu.view.startup.gameObject.activeSelf ||
                    Menu.view.prologue && Menu.view.prologue.gameObject.activeSelf);
                if (Menu.view.startup.gameObject.activeSelf)
                {
                    Menu.Back();
                    var setup = Menu.view.startup.configuration;
                    yield return Until(() => setup.OnLanguagePage);
                    setup.nextButton.onClick.Invoke();
                    yield return Until(() => setup.OnSettingsPage);
                    setup.continueButton.onClick.Invoke();
                }
            }
            yield return Until(() => Menu && Menu.State == MenuState.MainMenu);
            yield return new WaitForSecondsRealtime(.28f);
        }

        [UnityTearDown]
        public IEnumerator Finish()
        {
            foreach (var device in liveControls)
                if (device.added)
                    InputSystem.EnableDevice(device);
            MenuPaths.VerificationDataRoot = null;
            if (Directory.Exists(sandbox))
                Directory.Delete(sandbox,true);
            yield return null;
        }

        [UnityTest]
        public IEnumerator BootArtTypographyAndMotion()
        {
            var view = Menu.view;
            Assert.That(view.theme.logo, Is.Not.Null, "AC-002 logo");
            Assert.That(view.main.alpha, Is.GreaterThan(.99f), "AC-001 fade");
            Assert.That(view.createButton.style, Is.EqualTo(MenuButtonStyle.PlayPrimary), "AC-002");
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.EqualTo(view.createButton.gameObject));
            Assert.That(view.continueButton.button.IsInteractable(), Is.False, "AC-016");
            Assert.That(view.main.transform.Find("Contents/LatestSavePanel"), Is.Null);
            Assert.That(view.main.transform.Find("Contents/Decorative banner"), Is.Null);
            Assert.That(view.continueTip.text, Is.EqualTo(MenuLanguage.Get(MenuText.NoSave,false)));

            foreach (bool english in new[] {false,true})
                foreach (var label in view.labels)
                {
                    string text = MenuLanguage.Get(label.key, english);
                    bool hasGlyphs = label.target.font.HasCharacters(text, out uint[] missing, true, true);
                    Assert.That(hasGlyphs, Is.True, $"AC-003 {text} U+{string.Join(",", missing ?? Array.Empty<uint>())}");
                }

            var testButton = view.loadButton;
            var pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            view.createButton.OnPointerExit(pointer);
            Assert.That(view.createButton.face.sprite, Is.EqualTo(view.theme.playPrimary.selected), "Primary keyboard focus");
            view.createButton.OnPointerEnter(pointer);
            Assert.That(view.createButton.face.sprite, Is.EqualTo(view.theme.playPrimary.hover), "Primary hover");
            view.createButton.OnPointerDown(pointer);
            Assert.That(view.createButton.face.sprite, Is.EqualTo(view.theme.playPrimary.pressed), "Primary pressed");
            view.createButton.OnPointerUp(pointer);
            view.createButton.OnPointerExit(pointer);
            Assert.That(testButton.face.sprite, Is.EqualTo(view.theme.navigation.normal), "AC-011 normal");
            testButton.OnPointerEnter(pointer);
            Assert.That(testButton.face.sprite, Is.EqualTo(view.theme.navigation.hover), "AC-011 hover");
            testButton.OnPointerDown(pointer);
            Assert.That(testButton.face.sprite, Is.EqualTo(view.theme.navigation.pressed), "AC-011 pressed");
            testButton.OnPointerUp(pointer);
            testButton.OnPointerExit(pointer);
            EventSystem.current.SetSelectedGameObject(testButton.gameObject);
            Assert.That(testButton.face.sprite, Is.EqualTo(view.theme.navigation.selected), "AC-011 selected");
            Assert.That(view.continueButton.face.sprite, Is.EqualTo(view.theme.navigationDisabled), "AC-011 disabled");
            EventSystem.current.SetSelectedGameObject(view.createButton.gameObject);

            Assert.That(Menu.audioService.music.isPlaying && Menu.audioService.music.loop, Is.True);
            Assert.That(Menu.audioService.ambience.All(sound => sound.isPlaying && sound.loop), Is.True);
            var env = Menu.ambience;
            float water0 = env.water.material.GetFloat("_FlowTime");
            float fall0 = env.waterfall.material.GetFloat("_FlowTime");
            var foam0 = env.foam[0].rectTransform.anchoredPosition;
            var smoke0 = env.smoke[0].rectTransform.anchoredPosition;
            var leaf0 = env.leaves[0].rectTransform.localRotation;
            var bob0 = env.bobber.anchoredPosition;
            var dog0 = env.tail.localRotation;
            var firefly0 = env.fireflies[0].rectTransform.anchoredPosition;
            var glow0 = env.lanterns[0].light.intensity;
            yield return new WaitForSecondsRealtime(.35f);
            Assert.That(env.water.material.GetFloat("_FlowTime"), Is.GreaterThan(water0), "AC-004");
            Assert.That(env.waterfall.material.GetFloat("_FlowTime"), Is.GreaterThan(fall0), "AC-005 waterfall");
            Assert.That(env.foam[0].rectTransform.anchoredPosition, Is.Not.EqualTo(foam0), "AC-005 foam");
            Assert.That(env.leaves[0].rectTransform.localRotation, Is.Not.EqualTo(leaf0), "AC-006");
            Assert.That(env.smoke[0].rectTransform.anchoredPosition, Is.Not.EqualTo(smoke0), "AC-007");
            Assert.That(env.smoke[0].rectTransform.anchoredPosition.x, Is.InRange(744, 825), "AC-007 chimney x");
            Assert.That(env.smoke[0].rectTransform.anchoredPosition.y, Is.InRange(-290, -157), "AC-007 chimney y");
            Assert.That(env.lanterns[0].light.intensity, Is.Not.EqualTo(glow0), "AC-008");
            Assert.That(env.bobber.anchoredPosition, Is.Not.EqualTo(bob0), "AC-009");
            Assert.That(env.tail.localRotation, Is.Not.EqualTo(dog0), "pet idle");
            Assert.That(env.fireflies[0].rectTransform.anchoredPosition, Is.Not.EqualTo(firefly0), "AC-010");
        }

        [UnityTest]
        public IEnumerator NewContinueLoadDeleteAndCorrupt()
        {
            var view = Menu.view;
            Click(view.createButton);
            Assert.That(Menu.State, Is.EqualTo(MenuState.NewGame));
            view.character.text = "   ";
            view.world.text = "Một thung lũng";
            Click(view.createConfirm);
            Assert.That(Menu.State, Is.EqualTo(MenuState.NewGame), "AC-013 blank");
            Assert.That(view.newGameNote.text, Is.EqualTo(MenuLanguage.Get(MenuText.InvalidCharacter,false)));
            Assert.That(saves.Scan(), Is.Empty);
            view.character.text = new string('A',25);
            Click(view.createConfirm);
            Assert.That(Menu.State, Is.EqualTo(MenuState.NewGame), "AC-013 maximum");
            view.character.text = "  Mộc An  ";
            view.world.text = new string('B',33);
            Click(view.createConfirm);
            Assert.That(Menu.State, Is.EqualTo(MenuState.NewGame), "world maximum");
            view.world.text = "  Vườn Nguyệt  ";
            double loadStartedAt = Time.realtimeSinceStartupAsDouble;
            Click(view.createConfirm);
            view.createConfirm.button.onClick.Invoke();
            Assert.That(view.createConfirm.button.IsInteractable(), Is.False, "AC-024 processing lock");
            Assert.That(Menu.State, Is.EqualTo(MenuState.Loading));
            Assert.That(view.loading.Status, Is.EqualTo(MenuLanguage.Get(MenuText.LoadingData, false)));
            yield return Until(() => view.loading.Progress > .05f);
            Assert.That(view.loading.logo.alpha, Is.Zero, "The logo stays above the frame while data loads");
            Assert.That(saves.Scan(), Is.Empty, "A new save is committed only after the world loads");
            yield return Until(() => view.loading.Progress == 1, SceneLoadingService.MaxDataLoadSeconds + 10);
            Assert.That(view.loading.Status, Is.EqualTo(MenuLanguage.Get(MenuText.LoadingReady, false)));
            yield return Until(() => view.loading.logo.alpha > .8f);
            Assert.That(view.loading.screen.gameObject.activeInHierarchy, Is.True, "The logo arrives before revealing the world");
            yield return WaitForJourney();
            Assert.That(Time.realtimeSinceStartupAsDouble - loadStartedAt,
                Is.GreaterThanOrEqualTo(SceneLoadingService.MinDataLoadSeconds));
            var slots = saves.Scan();
            Assert.That(slots.Count, Is.EqualTo(1), "AC-012 and AC-024");
            var older = slots[0];
            Assert.That(older.Record.characterName, Is.EqualTo("Mộc An"));
            Assert.That(older.Record.worldName, Is.EqualTo("Vườn Nguyệt"));
            var preview = UnityEngine.Object.FindFirstObjectByType<JourneyPreviewArrival>();
            Assert.That(preview.world.text, Is.EqualTo(older.Record.worldName));
            Assert.That(preview.WorldData.text.Trim(), Is.EqualTo("{}"));
            yield return new WaitForSecondsRealtime(1.12f);
            Click(preview.back);
            yield return Until(() => Menu && Menu.State == MenuState.MainMenu);
            Assert.That(saves.Read(older.Id).Record.playtimeSeconds, Is.GreaterThanOrEqualTo(1));

            view = Menu.view;
            Click(view.createButton);
            view.character.text = "Mộc An";
            view.world.text = "Vườn Nguyệt";
            Click(view.createConfirm);
            yield return WaitForJourney();
            slots = saves.Scan();
            Assert.That(slots.Count, Is.EqualTo(2), "AC-014");
            var recent = slots[0];
            Assert.That(recent.Id, Is.Not.EqualTo(older.Id), "AC-014 distinct ID");
            Assert.That(saves.Read(older.Id).Record.createdAtUtc, Is.EqualTo(older.Record.createdAtUtc));
            Click(UnityEngine.Object.FindFirstObjectByType<JourneyPreviewArrival>().back);
            yield return Until(() => Menu && Menu.State == MenuState.MainMenu);

            view = Menu.view;
            Click(view.continueButton);
            yield return WaitForJourney();
            yield return new WaitForSecondsRealtime(1.12f);
            Click(UnityEngine.Object.FindFirstObjectByType<JourneyPreviewArrival>().back);
            yield return Until(() => Menu && Menu.State == MenuState.MainMenu);
            Assert.That(saves.Read(recent.Id).Record.playtimeSeconds, Is.GreaterThanOrEqualTo(1), "AC-015 continued most recent");

            var corrupt = Guid.NewGuid().ToString("N");
            WriteSlot(corrupt, "{broken");
            var newerVersion = saves.Prepare("Mai", "Bến Hồ", MenuPaths.JourneyPreview);
            newerVersion.saveVersion++;
            WriteSlot(newerVersion.saveId, JsonUtility.ToJson(newerVersion));
            view = Menu.view;
            Click(view.loadButton);
            yield return null;
            Assert.That(Menu.State, Is.EqualTo(MenuState.LoadGame));
            var goodCard = Card(recent.Id);
            Assert.That(goodCard.Find("World").GetComponent<TMP_Text>().text, Is.EqualTo("Vườn Nguyệt"), "AC-017");
            var corruptedCard = Card(corrupt);
            Assert.That(corruptedCard.Find("Status").GetComponent<TMP_Text>().text,
                Is.EqualTo(MenuLanguage.Get(MenuText.Damaged,false)), "AC-020");
            corruptedCard.GetComponent<Button>().onClick.Invoke();
            Assert.That(view.savePage.play.button.IsInteractable(), Is.False);
            Card(newerVersion.saveId).GetComponent<Button>().onClick.Invoke();
            Assert.That(view.savePage.play.button.IsInteractable(), Is.False);
            goodCard.GetComponent<Button>().onClick.Invoke();
            Assert.That(view.savePage.world.text, Is.EqualTo("Vườn Nguyệt"), "AC-017 selected journey");

            var remove = view.savePage.remove;
            var pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            remove.OnPointerEnter(pointer);
            Assert.That(remove.face.sprite, Is.EqualTo(view.theme.dangerHover), "Delete hover stays red");
            remove.OnPointerDown(pointer);
            Assert.That(remove.face.sprite, Is.EqualTo(view.theme.dangerDown), "Delete pressed stays red");
            remove.OnPointerUp(pointer);
            remove.OnPointerExit(pointer);
            EventSystem.current.SetSelectedGameObject(remove.gameObject);
            Assert.That(remove.face.sprite, Is.EqualTo(view.theme.dangerFocus), "Delete keyboard focus");
            Click(remove);
            Assert.That(Menu.State, Is.EqualTo(MenuState.ConfirmDelete), "AC-018");
            Assert.That(view.confirmBody.text, Does.Contain("Vườn Nguyệt"));
            Assert.That(saves.Read(recent.Id).Status, Is.EqualTo(SaveStatus.Ready), "AC-018 prior to confirmation");
            Assert.That(view.loadBack.button.IsInteractable(), Is.False, "AC-023");
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.EqualTo(view.confirmNo.gameObject));
            Click(view.confirmNo);
            Assert.That(saves.Read(recent.Id).Status, Is.EqualTo(SaveStatus.Ready), "AC-019");
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.EqualTo(remove.gameObject), "focus restored");
            Click(remove);
            Click(view.confirmYes);
            Assert.That(saves.Read(recent.Id).Status, Is.EqualTo(SaveStatus.Unavailable));
            Assert.That(saves.Read(older.Id).Status, Is.EqualTo(SaveStatus.Ready));
            Assert.That(saves.Read(corrupt).Status, Is.EqualTo(SaveStatus.Damaged));
            Assert.That(view.continueButton.button.interactable, Is.True);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator SettingsKeyboardAndExitConfirmation()
        {
            var view = Menu.view;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Tab));
                yield return Until(() => EventSystem.current.currentSelectedGameObject == view.loadButton.gameObject);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return null;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.DownArrow));
                yield return Until(() => EventSystem.current.currentSelectedGameObject == view.settingsButton.gameObject);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return null;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Enter));
                yield return Until(() => Menu.State == MenuState.Settings);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return null;
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
            }

            Assert.That(Menu.State, Is.EqualTo(MenuState.Settings), "AC-025");
            view.options.volumes[1].control.value = .36f;
            yield return null;
            Assert.That(Menu.audioService.mixer.GetFloat("MusicVolume",out float gain), Is.True, "AC-021");
            Assert.That(gain, Is.EqualTo(20*Mathf.Log10(.36f)).Within(.1f));
            Click(view.options.reducedMotion);
            Click(view.options.language);
            Click(view.options.apply);
            Assert.That(view.createButton.caption.text, Is.EqualTo("New Game"));
            var settingsService = new GameSettingsService(sandbox, new GameSettings());
            Assert.That(settingsService.Read().reducedMotion, Is.True, "AC-026");
            Assert.That(Menu.ambience.fireflies.Count(item => item.gameObject.activeSelf), Is.Zero);
            var water = Menu.ambience.water.material.GetFloat("_FlowTime");
            yield return new WaitForSecondsRealtime(.30f);
            Assert.That(Menu.ambience.water.material.GetFloat("_FlowTime"), Is.EqualTo(water));

            Click(view.options.fullscreen);
            Click(view.options.apply);
            Assert.That(Menu.State, Is.EqualTo(MenuState.ConfirmDisplay));
            Assert.That(view.options.apply.button.IsInteractable(), Is.False);
            yield return Until(() => Menu.State == MenuState.Settings, 18);
            Assert.That(settingsService.Read().fullscreen, Is.True, "display timeout reverted");
            Click(view.options.fullscreen);
            Click(view.options.apply);
            Click(view.confirmYes);
            Assert.That(settingsService.Read().fullscreen, Is.False, "display change confirmed");

            yield return SceneManager.LoadSceneAsync(MenuPaths.MainMenu, LoadSceneMode.Single);
            yield return Until(() => Menu && Menu.State == MenuState.MainMenu);
            view = Menu.view;
            Assert.That(view.createButton.caption.text, Is.EqualTo("New Game"), "AC-022 restored language");
            Assert.That(settingsService.Read().music, Is.EqualTo(.36f).Within(.01f), "AC-022 restored volume");
            Assert.That(Menu.ambience.fallingLeaves.Count(item => item.gameObject.activeSelf), Is.Zero);
            Menu.Back();
            Assert.That(Menu.State, Is.EqualTo(MenuState.ConfirmExit), "AC-028");
            Assert.That(view.confirmBody.text, Is.EqualTo(MenuLanguage.Get(MenuText.ExitBody,true)));
            Assert.That(view.createButton.button.IsInteractable(), Is.False, "AC-023");
            Click(view.confirmNo);
            Assert.That(Menu.State, Is.EqualTo(MenuState.MainMenu));
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator ResponsiveGameViewAtRequestedResolutions()
        {
            var sizes = new[] {new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1440),
                new Vector2Int(3440,1440),new Vector2Int(1920,1200)};
            var view = Menu.view;
            using var game = new GameViewSizesScope();
            foreach (var size in sizes)
            {
                game.Select(size);
                yield return Until(() => Screen.width == size.x && Screen.height == size.y, 6,
                    $"Expected {size}, got {Screen.width}×{Screen.height}");
                yield return new WaitForSecondsRealtime(.23f);
                Canvas.ForceUpdateCanvases();
                AssertInside(view.logo, size);
                AssertInside(view.exitButton.transform as RectTransform, size);
                AssertInside(view.createButton.transform as RectTransform, size);
                var play = (RectTransform)view.createButton.transform;
                Assert.That(RectTransformUtility.WorldToScreenPoint(null, play.TransformPoint(play.rect.center)).x,
                    Is.EqualTo(size.x * .5f).Within(1), "Centered navigation");
                Assert.That(EventSystem.current.currentSelectedGameObject, Is.EqualTo(view.createButton.gameObject));
                foreach (var button in new[] {view.createButton, view.continueButton, view.loadButton, view.settingsButton, view.exitButton})
                {
                    button.caption.ForceMeshUpdate();
                    Assert.That(button.caption.isTextOverflowing, Is.False, $"AC-027 {size}: {button.caption.text}");
                }
                ScreenCapture.CaptureScreenshot(Path.Combine(Evidence,$"MainMenu-{size.x}x{size.y}.png"));
                yield return new WaitForSecondsRealtime(.14f);
            }

            game.Select(sizes[1]);
            yield return Until(() => Screen.width == 1920 && Screen.height == 1080);
            Click(view.createButton);
            yield return new WaitForSecondsRealtime(.28f);
            AssertInside(view.createConfirm.transform as RectTransform,sizes[1]);
            ScreenCapture.CaptureScreenshot(Path.Combine(Evidence,"NewGame-1920x1080.png"));
            yield return new WaitForSecondsRealtime(.20f);
            Click(view.newBack);
            Click(view.settingsButton);
            yield return new WaitForSecondsRealtime(.28f);
            AssertInside(view.options.apply.transform as RectTransform,sizes[1]);
            foreach (var row in view.options.volumes)
            {
                var bounds = (RectTransform)row.control.transform;
                AssertWithinControl(bounds,row.control.fillRect);
                AssertWithinControl(bounds,row.control.handleRect);
            }
            foreach (var label in view.settings.GetComponentsInChildren<TMP_Text>())
            {
                label.ForceMeshUpdate();
                Assert.That(label.isTextOverflowing,Is.False,$"Settings label clipped: {label.text}");
            }
            ScreenCapture.CaptureScreenshot(Path.Combine(Evidence,"Settings-1920x1080.png"));
            yield return new WaitForSecondsRealtime(.20f);

            Click(view.options.back);
            yield return new WaitForSecondsRealtime(.50f);
            var milliseconds = new float[120];
            for (int i = 0; i < milliseconds.Length; i++)
            {
                yield return null;
                milliseconds[i] = Time.unscaledDeltaTime*1000;
            }
            Array.Sort(milliseconds);
            File.WriteAllText(Path.Combine(Evidence,"EditorIdle.txt"),
                $"Game View {Screen.width}x{Screen.height}; {milliseconds.Length} frames; " +
                $"median {milliseconds[60]:F1} ms; p95 {milliseconds[113]:F1} ms; max {milliseconds[119]:F1} ms");
        }

        static void AssertInside(RectTransform rect, Vector2Int size)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            foreach (var corner in corners)
            {
                var point = RectTransformUtility.WorldToScreenPoint(null,corner);
                Assert.That(point.x, Is.InRange(-1f,size.x+1f), $"AC-027 horizontal bounds for {rect.name}");
                Assert.That(point.y, Is.InRange(-1f,size.y+1f), $"AC-027 vertical bounds for {rect.name}");
            }
        }

        static void AssertWithinControl(RectTransform bounds, RectTransform piece)
        {
            var corners = new Vector3[4];
            piece.GetWorldCorners(corners);
            foreach (var corner in corners)
            {
                var point = bounds.InverseTransformPoint(corner);
                Assert.That(point.x,Is.InRange(bounds.rect.xMin-1,bounds.rect.xMax+1),piece.name);
                Assert.That(point.y,Is.InRange(bounds.rect.yMin-1,bounds.rect.yMax+1),piece.name);
            }
        }

        Transform Card(string id)
        {
            var row = Menu.view.saves.content.Find("Save "+id);
            Assert.That(row, Is.Not.Null);
            return row;
        }

        void WriteSlot(string id,string json)
        {
            var dir = Path.Combine(sandbox,"Saves",id);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir,"save.json"),json);
        }

        static void Click(MenuButtonMotion button)
        {
            Assert.That(button.button.IsInteractable(), Is.True, $"{button.name} expected interactable");
            button.button.onClick.Invoke();
        }

        static IEnumerator WaitForJourney() => Until(() =>
            SceneManager.GetActiveScene().path == MenuPaths.JourneyPreview &&
            !SceneManager.GetSceneByPath(MenuPaths.MainMenu).isLoaded, SceneLoadingService.MaxDataLoadSeconds + 10);

        static IEnumerator Until(Func<bool> ready,float limit = 9,string detail = "")
        {
            double expiry = Time.realtimeSinceStartupAsDouble+limit;
            while (!ready() && Time.realtimeSinceStartupAsDouble<expiry)
                yield return null;
            Assert.That(ready(),Is.True, $"Timed out waiting for {SceneManager.GetActiveScene().name}. {detail}");
        }

        sealed class GameViewSizesScope : IDisposable
        {
            const BindingFlags All = BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
            readonly EditorWindow window;
            readonly PropertyInfo selection;
            readonly object group;
            readonly Type sizeType;
            readonly object fixedMode;
            readonly int original;
            const string VerificationSize = "Willowhaven verification";

            public GameViewSizesScope()
            {
                var assembly = typeof(EditorWindow).Assembly;
                var gameView = assembly.GetType("UnityEditor.GameView",true);
                window = EditorWindow.GetWindow(gameView);
                window.Focus();
                selection = gameView.GetProperty("selectedSizeIndex",All);
                original = (int)selection.GetValue(window);
                var sizeHost = assembly.GetType("UnityEditor.GameViewSizes",true);
                var instance = typeof(ScriptableSingleton<>).MakeGenericType(sizeHost)
                    .GetProperty("instance",All).GetValue(null);
                group = sizeHost.GetMethod("GetGroup",All).Invoke(instance,
                    new[] {sizeHost.GetProperty("currentGroupType",All).GetValue(instance)});
                sizeType = assembly.GetType("UnityEditor.GameViewSize",true);
                fixedMode = Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeType",true),"FixedResolution");
            }

            public void Select(Vector2Int size)
            {
                var type = group.GetType();
                object entry = Activator.CreateInstance(sizeType,All,null,
                    new[] {fixedMode,(object)size.x,size.y,VerificationSize},null);
                int target = (int)type.GetMethod("GetTotalCount",All).Invoke(group,null);
                type.GetMethod("AddCustomSize",All).Invoke(group,new[] {entry});
                selection.SetValue(window,target);
                window.Repaint();
            }

            public void Dispose()
            {
                selection.SetValue(window,0);
                var type = group.GetType();
                var read = type.GetMethod("GetGameViewSize",All);
                var remove = type.GetMethod("RemoveCustomSize",All);
                var label = sizeType.GetProperty("baseText",All);
                int total = (int)type.GetMethod("GetTotalCount",All).Invoke(group,null);
                int builtIn = (int)type.GetMethod("GetBuiltinCount",All).Invoke(group,null);
                int restored = original;
                for (int i = total-1; i >= builtIn; i--)
                {
                    var index = new object[] {i};
                    if ((string)label.GetValue(read.Invoke(group,index)) != VerificationSize)
                        continue;
                    remove.Invoke(group,index);
                    restored = restored == i ? 0 : restored > i ? restored-1 : restored;
                }
                selection.SetValue(window,restored);
                window.Repaint();
            }
        }
    }
}
#endif
