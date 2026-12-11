using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    internal sealed class SettingsScreenController
    {
        readonly List<Vector2Int> resolutions = new() { Vector2Int.zero };
        readonly MenuSettingsView view;
        readonly MenuAudio audio;

        public GameSettings Draft { get; private set; }

        public SettingsScreenController(MenuSettingsView view, MenuAudio audio, Action apply, Action reset, Action back)
        {
            this.view = view;
            this.audio = audio;
            foreach (var size in Screen.resolutions)
                AddResolution(size.width, size.height);
            AddResolution(Screen.currentResolution.width, Screen.currentResolution.height);
            AddResolution(1280, 720);
            AddResolution(1920, 1080);
            AddResolution(1920, 1200);
            if (Screen.currentResolution.width >= 2560)
                AddResolution(2560, 1440);
            if (Screen.currentResolution.width >= 3440)
                AddResolution(3440, 1440);
            resolutions.Sort((a,b) => a.x == b.x ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));

            for (int i = 0; i < view.volumes.Length; i++)
            {
                int channel = i;
                view.volumes[i].control.onValueChanged.AddListener(value => SetVolume(channel, value));
            }
            view.fullscreen.button.onClick.AddListener(() => Adjust(() => Draft.fullscreen = !Draft.fullscreen));
            view.resolution.button.onClick.AddListener(() => Adjust(CycleResolution));
            view.vsync.button.onClick.AddListener(() => Adjust(() => Draft.vsync = !Draft.vsync));
            view.frameLimit.button.onClick.AddListener(() => Adjust(Draft.CycleFrameLimit));
            view.reducedMotion.button.onClick.AddListener(() => Adjust(() => Draft.reducedMotion = !Draft.reducedMotion));
            view.quality.button.onClick.AddListener(() => Adjust(() => Draft.environmentQuality = (Draft.environmentQuality + 1) % 3));
            view.language.button.onClick.AddListener(() => Adjust(() => Draft.english = !Draft.english));
            view.apply.button.onClick.AddListener(() => apply());
            view.reset.button.onClick.AddListener(() => reset());
            view.back.button.onClick.AddListener(() => back());
            view.previewSound.button.onClick.AddListener(() => { audio.Play(MenuCue.WaterSplash); audio.Play(MenuCue.Confirm); });
        }

        public void Bind(GameSettings values)
        {
            Draft = values.Copy();
            AddResolution(values.width, values.height);
            view.status.text = "";
            float[] levels = { values.master, values.music, values.effects, values.ambient, values.ui };
            for (int i = 0; i < view.volumes.Length; i++)
            {
                view.volumes[i].control.SetValueWithoutNotify(levels[i]);
                ShowPercent(i, levels[i]);
            }
            RefreshOptions();
        }

        public void RefreshOptions()
        {
            view.fullscreen.caption.text = Draft.fullscreen ? Local(MenuText.FullscreenOn) : Local(MenuText.Windowed);
            view.resolution.caption.text = Draft.width == 0 ? Local(MenuText.Desktop) : $"{Draft.width} × {Draft.height}";
            view.vsync.caption.text = OnOff(Draft.vsync);
            view.frameLimit.caption.text = MenuLanguage.FrameLimit(Draft, displayEnglish);
            view.reducedMotion.caption.text = OnOff(Draft.reducedMotion);
            view.quality.caption.text = Local(Draft.environmentQuality switch
                { 0 => MenuText.Low, 1 => MenuText.Medium, _ => MenuText.High });
            view.language.caption.text = Draft.english ? "English" : "Tiếng Việt";
        }

        bool displayEnglish;
        public void SetLanguage(bool english)
        {
            displayEnglish = english;
            if (Draft != null)
                RefreshOptions();
        }

        void Adjust(Action mutate)
        {
            mutate();
            view.status.text = "";
            RefreshOptions();
        }

        void SetVolume(int index, float value)
        {
            switch (index)
            {
                case 0: Draft.master = value; break;
                case 1: Draft.music = value; break;
                case 2: Draft.effects = value; break;
                case 3: Draft.ambient = value; break;
                case 4: Draft.ui = value; break;
            }
            ShowPercent(index, value);
            audio.SetLevels(Draft);
        }

        void ShowPercent(int index, float value) => view.volumes[index].value.text = $"{Mathf.RoundToInt(value * 100)}%";
        string Local(MenuText key) => MenuLanguage.Get(key, displayEnglish);
        string OnOff(bool value) => Local(value ? MenuText.Yes : MenuText.No);

        void AddResolution(int width, int height)
        {
            var candidate = new Vector2Int(width, height);
            if (width >= 640 && height >= 360 && !resolutions.Contains(candidate))
                resolutions.Add(candidate);
        }

        void CycleResolution()
        {
            int next = (resolutions.IndexOf(new Vector2Int(Draft.width,Draft.height)) + 1) % resolutions.Count;
            Draft.width = resolutions[next].x;
            Draft.height = resolutions[next].y;
        }
    }
}
