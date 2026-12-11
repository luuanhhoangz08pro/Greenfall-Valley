using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Willowhaven.MainMenu.Editor.MenuAssetsAuthoring;

namespace Willowhaven.MainMenu.Editor
{
    public static class MainMenuAuthoring
    {
        static readonly Color Backdrop = new(.047f, .040f, .069f);

        [MenuItem("Tools/Willowhaven/Build Main Menu Scenes")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Build the scenes in Edit Mode.");
            EnsureFolders();
            MenuTextureImporter.EnsureImported();
            var theme = Theme();
            var navPrefab = NavPrefab(theme);
            var mixer = Mixer();
            var defaults = LoadOrCreate<DefaultMenuSettings>(Config + "/DefaultGameSettings.asset");
            var motion = LoadOrCreate<MainMenuAnimationConfig>(Config + "/MainMenuAnimation.asset");
            motion.silverFish = new[] { Sprite("Water/RiverSilver"), Sprite("Water/RiverSilverFlick") };
            motion.goldFish = new[] { Sprite("Water/RiverGold"), Sprite("Water/RiverGoldFlick") };
            EditorUtility.SetDirty(motion);
            var audio = AudioConfig();
            SaveGeneratedScene(MenuPaths.MainMenu, () => BuildMainMenu(theme, navPrefab, mixer, defaults, motion, audio));
            SaveGeneratedScene(MenuPaths.JourneyPreview, () => BuildPreview(theme));
            AddToBuild();
            AssetDatabase.SaveAssets();
            Debug.Log("Willowhaven Main Menu and Journey Preview were generated and registered in Build Settings.");
        }

        [MenuItem("Tools/Willowhaven/Open Main Menu")]
        public static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(MenuPaths.MainMenu, OpenSceneMode.Single);
        }

        static void SaveGeneratedScene(string path, Action build)
        {
            Scene existing = SceneManager.GetSceneByPath(path);
            if (existing.IsValid() && existing.isLoaded)
                throw new InvalidOperationException("Close the generated scene before rebuilding: " + path);

            Scene previous = SceneManager.GetActiveScene();
            Scene generated = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(generated);
            try
            {
                build();
                if (!EditorSceneManager.SaveScene(generated, path))
                    throw new InvalidOperationException("Failed to save " + path);
            }
            finally
            {
                if (previous.IsValid() && previous.isLoaded)
                    SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(generated, true);
            }
        }

        static void BuildMainMenu(MenuTheme theme, MenuButtonMotion navPrefab, AudioMixer mixer,
            DefaultMenuSettings defaults, MainMenuAnimationConfig animation, AmbientAudioConfig audioConfig)
        {
            var root = new GameObject("MainMenu").transform;
            var camera = Camera(root);
            var environment = Child("Environment", root);
            var system = Child("Systems", root);
            var view = system.AddComponent<MenuSceneView>();
            var ambience = system.AddComponent<MenuAmbience>();
            var loader = system.AddComponent<SceneLoadingService>();
            var controller = system.AddComponent<MainMenuController>();
            ambience.tuning = animation;
            var audio = BuildAudio(root, mixer, audioConfig);
            ambience.menuAudio = audio;
            MenuAmbienceAuthoring.Populate(root, environment, camera, ambience);

            var menuCanvas = Canvas("MainCanvas", root, 10, input:true);
            new MenuLayoutAuthoring(view, theme, navPrefab).Build(Stage(menuCanvas));
            var events = Input(root);

            loader.artwork = environment;
            loader.menuCanvas = menuCanvas.gameObject;
            loader.menuCamera = camera;
            loader.menuEvents = events;
            controller.view = view;
            controller.audioService = audio;
            controller.ambience = ambience;
            controller.defaults = defaults;
            controller.events = events;
            controller.sceneLoading = loader;
        }

        static void BuildPreview(MenuTheme theme)
        {
            var root = new GameObject("JourneyPreview").transform;
            var preview = root.gameObject.AddComponent<JourneyPreviewArrival>();
            preview.previewCamera = Camera(root);
            preview.previewEvents = Input(root);
            var canvas = Canvas("JourneyCanvas", root, 10, input:true);
            preview.previewCanvas = canvas.gameObject;
            var frame = Stage(canvas);
            var poster = MenuWidgets.Image("Cottage", frame, theme.vignette, 0, 0, 1920, 1080);
            poster.preserveAspect = false;
            MenuWidgets.ColorBlock("Shade", frame, new Color(.05f,.035f,.06f,.54f), 0, 0, 1920, 1080);
            var panel = MenuWidgets.Image("Journey Details", frame, theme.frame, 535, 267, 850, 523, true).transform;
            var labels = new List<MenuLabel>();
            var label = MenuWidgets.Text("Preview Title", panel, theme,
                MenuLanguage.Get(MenuText.PreviewLabel,false), 44, 26, 762, 65, 36,
                theme.goldInk, TMPro.TextAlignmentOptions.Center, true);
            labels.Add(new MenuLabel {key=MenuText.PreviewLabel, target=label});
            MenuWidgets.Rule(panel, theme, 98, 105, 654);
            preview.world = MenuWidgets.Text("World", panel, theme, "", 52, 133, 746, 86, 55,
                theme.cream, TMPro.TextAlignmentOptions.Center, true);
            preview.character = MenuWidgets.Text("Character", panel, theme, "", 52, 218, 746, 46, 28,
                theme.goldInk, TMPro.TextAlignmentOptions.Center);
            var hint = MenuWidgets.Text("Preview Description", panel, theme,
                MenuLanguage.Get(MenuText.PreviewHint,false), 95, 276, 660, 62, 23,
                theme.cream, TMPro.TextAlignmentOptions.Center, wrap:true);
            labels.Add(new MenuLabel {key=MenuText.PreviewHint, target=hint});
            preview.status = MenuWidgets.Text("Save Status", panel, theme, "", 100, 344, 650, 35, 21,
                theme.dangerInk, TMPro.TextAlignmentOptions.Center, wrap:true);
            preview.back = MenuWidgets.Button("Back to Main Menu", panel, theme,
                MenuLanguage.Get(MenuText.ReturnToMenu,false), 238, 399, 374, 62,
                style:MenuButtonStyle.Gold, fontSize:28);
            labels.Add(new MenuLabel {key=MenuText.ReturnToMenu, target=preview.back.caption});
            preview.labels = labels.ToArray();
            MenuPanelAuthoring.ArrangePreview(preview);
            preview.previewEvents.gameObject.SetActive(false);
            preview.previewCanvas.SetActive(false);
            preview.previewCamera.gameObject.SetActive(false);
        }

        static AmbientAudioConfig AudioConfig()
        {
            var config = LoadOrCreate<AmbientAudioConfig>(Config + "/MenuAudio.asset");
            if (config.music.clip)
                return config;

            config.music = new AmbientLoop {clip=Asset<AudioClip>(AudioRoot+"/Music/WillowAtDusk.wav"),gain=.65f};
            string[] ambience = { "River", "Waterfall", "Wind", "Birds", "EveningInsects" };
            float[] level = { .40f, .17f, .19f, .38f, .24f };
            config.nature = ambience.Select((name,index) => new AmbientLoop
                {clip=Asset<AudioClip>($"{AudioRoot}/Ambient/{name}.wav"),gain=level[index]}).ToArray();
            config.cues = Enum.GetValues(typeof(MenuCue)).Cast<MenuCue>().Select(cue =>
                new MenuSound {cue=cue,clip=Asset<AudioClip>($"{AudioRoot}/SFX/{cue}.wav")}).ToArray();
            EditorUtility.SetDirty(config);
            return config;
        }

        static MenuAudio BuildAudio(Transform root, AudioMixer mixer, AmbientAudioConfig config)
        {
            var audioRoot = Child("Audio",root);
            var service = audioRoot.AddComponent<MenuAudio>();
            service.mixer = mixer;
            service.music = Source("Acoustic score", audioRoot.transform, mixer, "Music",
                config.music.clip, config.music.gain, true);
            service.ambience = new AudioSource[config.nature.Length];
            var nature = Child("Nature loops",audioRoot.transform);
            for (int i = 0; i < config.nature.Length; i++)
            {
                var loop = config.nature[i];
                service.ambience[i] = Source(loop.clip.name, nature.transform, mixer, "Ambient", loop.clip, loop.gain, true);
            }
            service.ui = Source("Interface SFX", audioRoot.transform, mixer, "UI", null, config.uiGain, false);
            service.effects = Source("World SFX", audioRoot.transform, mixer, "SFX", null, config.effectsGain, false);
            service.cues = config.cues;
            return service;
        }

        static AudioSource Source(string title, Transform parent, AudioMixer mixer, string bus, AudioClip clip,
            float level, bool loop)
        {
            var source = Child(title,parent).AddComponent<AudioSource>();
            source.outputAudioMixerGroup = mixer.FindMatchingGroups("Master/"+bus).Single();
            source.clip = clip;
            source.volume = level;
            source.loop = loop;
            source.spatialBlend = 0;
            source.playOnAwake = false;
            return source;
        }

        static Camera Camera(Transform parent)
        {
            var node = Child("MainCamera",parent);
            node.tag = "MainCamera";
            node.transform.position = new Vector3(0,0,-10);
            var camera = node.AddComponent<UnityEngine.Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Backdrop;
            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            camera.nearClipPlane = .1f;
            camera.farClipPlane = 60;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            node.AddComponent<AudioListener>();
            return camera;
        }

        static EventSystem Input(Transform root)
        {
            var node = Child("EventSystem",root);
            var events = node.AddComponent<EventSystem>();
            node.AddComponent<InputSystemUIInputModule>();
            return events;
        }

        internal static Canvas Canvas(string name, Transform parent, int sort, Camera camera = null, bool input = false)
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            node.transform.SetParent(parent,false);
            var canvas = node.GetComponent<UnityEngine.Canvas>();
            canvas.sortingOrder = sort;
            canvas.renderMode = camera ? RenderMode.ScreenSpaceCamera : RenderMode.ScreenSpaceOverlay;
            if (camera)
            {
                canvas.worldCamera = camera;
                canvas.planeDistance = 13;
            }
            canvas.pixelPerfect = false;
            var scaler = node.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920,1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = .5f;
            if (input)
                node.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        internal static RectTransform Stage(Canvas canvas)
        {
            var rect = MenuWidgets.Rect("Stage 16×9",canvas.transform,0,0,1920,1080);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f,.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.gameObject.AddComponent<MenuViewport>();
            rect.gameObject.AddComponent<RectMask2D>();
            return rect;
        }

        static GameObject Child(string name, Transform parent)
        {
            var node = new GameObject(name);
            node.transform.SetParent(parent, false);
            return node;
        }

        static void AddToBuild()
        {
            var paths = new[] { MenuPaths.MainMenu, MenuPaths.JourneyPreview };
            var scenes = new List<EditorBuildSettingsScene>(paths.Select(path => new EditorBuildSettingsScene(path,true)));
            scenes.AddRange(EditorBuildSettings.scenes.Where(item => !paths.Contains(item.path)));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
