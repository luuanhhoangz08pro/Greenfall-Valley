using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Willowhaven.MainMenu
{
    public enum MenuCue { Hover, Click, Open, Close, Confirm, Error, WaterSplash }

    [Serializable]
    public struct MenuSound
    {
        public MenuCue cue;
        public AudioClip clip;
    }

    public sealed class MenuAudio : MonoBehaviour
    {
        public static MenuAudio Current { get; private set; }

        public AudioMixer mixer;
        public AudioSource music;
        public AudioSource[] ambience;
        public AudioSource effects;
        public AudioSource ui;
        public MenuSound[] cues;

        AudioClip[] clipForCue;
        bool paused;

        void Awake()
        {
            Current = this;
            clipForCue = new AudioClip[Enum.GetValues(typeof(MenuCue)).Length];
            foreach (var entry in cues)
                clipForCue[(int)entry.cue] = entry.clip;
        }

        public void Begin(GameSettings settings)
        {
            SetLevels(settings);
            music.Play();
            foreach (var source in ambience)
                source.Play();
        }

        internal void PreloadAmbience()
        {
            music.clip.LoadAudioData();
            foreach (var source in ambience)
                source.clip.LoadAudioData();
        }

        public void SetLevels(GameSettings settings)
        {
            var master = settings.muted ? 0 : settings.master;
            SetParameter("Master", master);
            SetParameter("Music", settings.music);
            SetParameter("Ambient", settings.ambient);
            SetParameter("SFX", settings.effects);
            SetParameter("UI", settings.ui);
        }

        void SetParameter(string group, float level)
        {
            if (mixer)
                mixer.SetFloat(group + "Volume", level <= .0001f ? -80 : 20 * Mathf.Log10(level));
        }

        public void Play(MenuCue cue)
        {
            if (paused || clipForCue == null)
                return;
            var clip = clipForCue[(int)cue];
            if (clip)
                (cue == MenuCue.WaterSplash ? effects : ui).PlayOneShot(clip);
        }

        internal void PlayWorld(AudioClip clip, float level)
        {
            if (!paused && effects && clip)
                effects.PlayOneShot(clip, level);
        }

        public void SetPaused(bool value)
        {
            paused = value;
            SetPaused(music, value);
            foreach (var source in ambience)
                SetPaused(source, value);
        }

        static void SetPaused(AudioSource source, bool value)
        {
            if (value)
                source.Pause();
            else
                source.UnPause();
        }

        void OnDestroy()
        {
            if (Current == this)
                Current = null;
        }
    }
}
