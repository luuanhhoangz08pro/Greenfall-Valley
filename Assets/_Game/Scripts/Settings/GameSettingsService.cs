using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace Willowhaven.MainMenu
{
    [Serializable]
    public sealed class GameSettings
    {
        static readonly int[] FrameLimits = { 30, 60, 120, 144, 0 };
        public float master = .90f;
        public float music = .72f;
        public float effects = .70f;
        public float ambient = .65f;
        public float ui = .75f;
        public bool muted;
        public bool fullscreen = true;
        public int width;
        public int height;
        public bool vsync = true;
        public int frameLimit = 60;
        public bool reducedMotion;
        public int environmentQuality = 2;
        public bool english;
        public bool languageChosen;

        public GameSettings Copy() => (GameSettings)MemberwiseClone();

        public bool SameDisplay(GameSettings other) =>
            fullscreen == other.fullscreen && width == other.width && height == other.height;

        internal void CycleFrameLimit()
        {
            if (vsync)
            {
                vsync = false;
                return;
            }
            frameLimit = FrameLimits[(Array.IndexOf(FrameLimits, frameLimit) + 1) % FrameLimits.Length];
        }
    }

    public sealed class GameSettingsService
    {
        const int CurrentVersion = 1;
        readonly GameSettings defaults;
        readonly string path;

        [Serializable]
        sealed class SettingsFile
        {
            public int version;
            public GameSettings values;
        }

        public GameSettingsService(string root, GameSettings defaults)
        {
            path = Path.Combine(root, "settings.json");
            this.defaults = defaults.Copy();
        }

        public GameSettings Read()
        {
            try
            {
                var file = new FileInfo(path);
                if (file.Exists && file.Length is > 0 and < 32768)
                {
                    var data = JsonUtility.FromJson<SettingsFile>(File.ReadAllText(path));
                    if (data?.version == CurrentVersion && data.values != null)
                        return Normalize(data.values);
                }
            }
            catch (Exception error) when (SaveGameService.IsStorageError(error) || error is ArgumentException) { }
            return Defaults();
        }

        public GameSettings Defaults() => Normalize(defaults.Copy());

        public void Save(GameSettings values)
            => AtomicFile.WriteText(path, Serialize(values), true);

        internal Task<bool> TrySaveInBackground(GameSettings values)
        {
            string payload = Serialize(values);
            return Task.Run(() =>
            {
                try
                {
                    AtomicFile.WriteText(path, payload, true);
                    return true;
                }
                catch (Exception error) when (SaveGameService.IsStorageError(error))
                {
                    return false;
                }
            });
        }

        static string Serialize(GameSettings values)
        {
            var data = new SettingsFile { version = CurrentVersion, values = Normalize(values.Copy()) };
            return JsonUtility.ToJson(data, true);
        }

        static GameSettings Normalize(GameSettings values)
        {
            values.master = Volume(values.master);
            values.music = Volume(values.music);
            values.effects = Volume(values.effects);
            values.ambient = Volume(values.ambient);
            values.ui = Volume(values.ui);
            values.frameLimit = values.frameLimit is 30 or 60 or 120 or 144 ? values.frameLimit : 0;
            values.environmentQuality = Mathf.Clamp(values.environmentQuality, 0, 2);
            if (values.width < 640 || values.width > 15360 || values.height < 360 || values.height > 8640)
                values.width = values.height = 0;
            return values;
        }

        static float Volume(float value) => float.IsNaN(value) ? .75f : Mathf.Clamp01(value);

        public static void ApplyGraphics(GameSettings values)
        {
            string tier = values.environmentQuality switch { 0 => "Low", 1 => "Medium", _ => "Ultra" };
            int quality = Array.IndexOf(QualitySettings.names, tier);
            if (quality >= 0 && QualitySettings.GetQualityLevel() != quality)
                QualitySettings.SetQualityLevel(quality, false);
            QualitySettings.vSyncCount = values.vsync ? 1 : 0;
            Application.targetFrameRate = values.frameLimit == 0 ? -1 : values.frameLimit;
#if !UNITY_EDITOR
            int width = values.width > 0 ? values.width : Screen.currentResolution.width;
            int height = values.height > 0 ? values.height : Screen.currentResolution.height;
            var mode = values.fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if (Screen.width != width || Screen.height != height || Screen.fullScreenMode != mode)
                Screen.SetResolution(width, height, mode);
#endif
        }
    }
}
