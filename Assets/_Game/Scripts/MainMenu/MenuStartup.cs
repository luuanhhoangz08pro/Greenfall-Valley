using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public sealed class MenuStartup : MonoBehaviour
    {
        public const float FilmDuration = 6.1f;
        public const float CloudDuration = 1.46f;
        const float CloudSwap = .43f;
        const float OpenFog = -.20f;
        const float ClosedFog = 1.26f;
        static readonly int Front = Shader.PropertyToID("_Front");
        static readonly int Clearing = Shader.PropertyToID("_Clearing");
        static readonly int DriftTime = Shader.PropertyToID("_DriftTime");

        [Serializable]
        public struct MovingCel
        {
            public Image image;
            public Vector2 point;
            public float size, opacity, phase;
        }

        [Serializable]
        public sealed class Shot
        {
            public CanvasGroup layer;
            public RectTransform plate;
            public MovingCel[] mist, glints;
        }

        public CanvasGroup daylight, captions, skipArea;
        public StartupSetupPanel configuration;
        public Shot landing, bend;
        public Image lanternBloom, exposure, setupShade, wake;
        public Image[] birds;
        public Sprite wingHigh, wingLow;
        public TMP_Text caption, skipLabel;
        public Button skipButton;
        public Image fog;
        public AudioSource morning;
        public AudioClip rustle, choiceBell;

        Material fogMaterial;
        bool skipRequested;

        public bool IsConfiguring => configuration && configuration.IsOpen && !configuration.Accepted;

        public IEnumerator Play(EventSystem events, MenuAudio mix, GameSettings settings,
            Action<GameSettings> applySetup, Action prepareNext)
        {
            bool reduced = settings.reducedMotion;
            Prepare(settings.english, !settings.languageChosen);
            skipButton.onClick.AddListener(RequestSkip);
            events.SetSelectedGameObject(skipButton.gameObject);
            morning.outputAudioMixerGroup = mix.music.outputAudioMixerGroup;
            morning.volume = .60f;
            if (Application.IsPlaying(gameObject))
            {
                rustle.LoadAudioData();
                choiceBell.LoadAudioData();
                morning.Play();
            }

            // Submit both plates and the fog behind the first dark frame.
            SampleFilm(0, settings.english, reduced);
            int fogLayer = fog.transform.GetSiblingIndex();
            fog.transform.SetAsFirstSibling();
            SetFog(false, ClosedFog, 1, 0);
            bend.layer.alpha = 1;
            yield return null;
            fog.enabled = false;
            fog.transform.SetSiblingIndex(fogLayer);
            prepareNext?.Invoke();

            float duration = reduced ? 3.6f : FilmDuration;
            float time = 0;
            while (!skipRequested && time < duration)
            {
                SampleFilm(time / duration * FilmDuration, settings.english, reduced);
                yield return null;
                time += MenuTransitionTime.Step;
            }
            skipButton.onClick.RemoveListener(RequestSkip);
            skipArea.blocksRaycasts = false;
            skipArea.interactable = false;
            SampleFilm(FilmDuration, settings.english, reduced);

            float riverTime = FilmDuration;
            configuration.Open(settings, events, mix);
            float setupTime = 0;
            while (!configuration.Accepted)
            {
                configuration.Tick(MenuTransitionTime.Step);
                bool staticSetup = configuration.Draft.reducedMotion;
                SampleConfiguration(Ramp(setupTime, 0, reduced ? .22f : .36f));
                SampleRiver(riverTime + setupTime, staticSetup, configuration.CameraShift);
                yield return null;
                setupTime += MenuTransitionTime.Step;
            }

            events.SetSelectedGameObject(null);
            var selected = configuration.Draft;
            reduced = selected.reducedMotion;
            if (Application.IsPlaying(gameObject))
                mix.PlayWorld(choiceBell, .63f);

            float confirmation = configuration.DepartureSeconds;
            for (float elapsed = 0; elapsed < confirmation; elapsed += MenuTransitionTime.Step)
            {
                configuration.SampleDeparture(elapsed / confirmation);
                SampleRiver(riverTime + setupTime + elapsed, reduced, configuration.CameraShift);
                yield return null;
            }
            configuration.SampleDeparture(1);
            riverTime += setupTime + confirmation;

            if (Application.IsPlaying(gameObject))
                mix.PlayWorld(rustle, .43f);

            duration = reduced ? .78f : CloudDuration;
            float setupOpacity = configuration.group.alpha;
            time = 0;
            bool applied = false;
            while (time < duration)
            {
                float phase = time / duration;
                if (!applied && phase >= CloudSwap)
                {
                    // Let the covered frame reach the display before changing display mode or quality.
                    SampleCloud(CloudSwap, reduced, setupOpacity);
                    yield return null;
                    applySetup(selected);
                    applied = true;
                    yield return null;
                }
                if (phase < CloudSwap)
                    SampleRiver(riverTime + time, reduced, configuration.CameraShift);
                SampleCloud(phase, reduced, setupOpacity);
                morning.volume = .60f * (1 - Ramp(phase, .15f, .75f));
                yield return null;
                time += MenuTransitionTime.Step;
            }
            SampleCloud(1, reduced, setupOpacity);
            Finish();
        }

        public void RequestSkip()
        {
            if (configuration && configuration.IsOpen)
                configuration.RequestBack();
            else
                skipRequested = true;
        }

        public void Prepare(bool useEnglish, bool needsLanguage)
        {
            skipRequested = false;
            skipLabel.text = needsLanguage ? "Bỏ qua  /  Skip" : MenuLanguage.Get(MenuText.PrologueSkip, useEnglish);
            skipArea.interactable = true;
            configuration.Hide();
            Alpha(setupShade, 0);
            gameObject.SetActive(true);
            if (!fogMaterial)
            {
                fogMaterial = new Material(fog.material) { hideFlags = HideFlags.HideAndDontSave };
                fog.material = fogMaterial;
            }
        }

        public void SampleFilm(float time, bool useEnglish, bool reduced)
        {
            daylight.alpha = 1;
            fog.enabled = false;
            SampleRiver(time, reduced);

            bool first = time < 2.94f;
            caption.text = MenuLanguage.Get(first ? MenuText.StartupLantern : MenuText.StartupRiver, useEnglish);
            captions.alpha = first
                ? Ramp(time, .55f, 1.11f) * (1 - Ramp(time, 2.02f, 2.73f))
                : Ramp(time, 3.72f, 4.26f) * (1 - Ramp(time, 5.23f, 5.98f));
            Alpha(exposure, 1 - Ramp(time, 0, .81f));
            skipArea.alpha = Ramp(time, .15f, .70f) * (1 - Ramp(time, 5.78f, FilmDuration));
            skipArea.blocksRaycasts = skipArea.interactable && skipArea.alpha > .16f;
        }

        public void SampleRiver(float time, bool reduced, float focus = 0)
        {
            float dissolve = Ramp(time, 2.63f, 3.64f);
            landing.layer.alpha = dissolve < 1 ? 1 : 0;
            bend.layer.alpha = dissolve;

            float push = Ramp(time, 0, 3.64f);
            float arrive = Ramp(time, 2.65f, FilmDuration + 1.8f);
            Pose(landing.plate, reduced ? Vector2.zero : Vector2.Lerp(new Vector2(26, -12), new Vector2(-29, 9), push),
                 reduced ? 1 : Mathf.Lerp(1.044f, 1.085f, push));
            var bendPosition = Vector2.Lerp(new Vector2(36, -13), new Vector2(-13, 7), arrive);
            Pose(bend.plate, reduced ? Vector2.zero : bendPosition + new Vector2(-46*focus, 16*focus),
                 reduced ? 1 : Mathf.Lerp(1.066f, 1.018f, arrive) + .056f*focus);

            float movement = reduced ? 0 : time;
            if (dissolve < 1)
            {
                float flame = .58f + .11f * Mathf.Sin(movement * 6.2f) + .07f * Mathf.Sin(movement * 3.4f);
                Alpha(lanternBloom, flame);
                AnimateShot(landing, movement);
            }

            if (dissolve <= 0)
                return;

            AnimateShot(bend, movement);
            for (int i = 0; i < birds.Length; i++)
            {
                float flight = Mathf.Clamp01((movement - 3.02f - i*.16f) / 2.24f);
                birds[i].sprite = Mathf.FloorToInt(movement*7 + i*.8f)%2 == 0 ? wingHigh : wingLow;
                Move(birds[i].rectTransform, 1055 - 565*flight + i*59, 314 - 117*flight + i*13);
                Alpha(birds[i], reduced ? 0 : .83f*Ramp(flight, 0, .11f)*(1 - Ramp(flight, .81f, 1)));
            }
        }

        static void AnimateShot(Shot shot, float time)
        {
            foreach (var layer in shot.mist)
            {
                float cycle = time * .37f + layer.phase;
                Move(layer.image.rectTransform, layer.point.x + Mathf.Sin(cycle)*layer.size, layer.point.y + Mathf.Cos(cycle)*8);
                Alpha(layer.image, layer.opacity*(.82f + .18f*Mathf.Sin(cycle)));
            }
            foreach (var light in shot.glints)
            {
                float wave = time*2.75f + light.phase;
                float gleam = .40f + .60f*Mathf.Pow(Mathf.Max(0, Mathf.Sin(wave)), 2);
                Move(light.image.rectTransform, light.point.x + Mathf.Sin(wave*.68f)*light.size, light.point.y);
                light.image.rectTransform.localScale = new Vector3(.80f+.27f*gleam, 1, 1);
                Alpha(light.image, light.opacity * gleam);
            }
        }

        public void SampleConfiguration(float opacity)
        {
            configuration.Sample(opacity);
            Alpha(setupShade, opacity);
        }

        public void SampleCloud(float progress, bool reduced, float panelOpacity)
        {
            float remaining = panelOpacity * (1 - Ramp(progress, .03f, .35f));
            SampleConfiguration(remaining);

            bool clearing = progress >= CloudSwap;
            daylight.alpha = clearing ? 0 : 1;
            if (reduced)
            {
                float opacity = Ramp(progress, 0, CloudSwap) * (1 - Ramp(progress, CloudSwap, 1));
                SetFog(false, ClosedFog, opacity, 0);
                Alpha(wake, 0);
                return;
            }
            float travel = clearing ? Mathf.InverseLerp(CloudSwap, 1, progress)
                : Mathf.InverseLerp(0, CloudSwap, progress);
            float edge = Mathf.Lerp(OpenFog, ClosedFog, Mathf.Lerp(travel, Mathf.SmoothStep(0, 1, travel), .24f));
            SetFog(clearing, edge, 1, progress);
            Move(wake.rectTransform, 1030 + 480*progress, 995 - 860*progress);
            Alpha(wake, .62f * Ramp(progress, 0, .16f) * (1 - Ramp(progress, .58f, .96f)));
        }

        void SetFog(bool clearing, float front, float opacity, float time)
        {
            fog.enabled = true;
            fogMaterial.SetFloat(Clearing, clearing ? 1 : 0);
            fogMaterial.SetFloat(Front, front);
            fogMaterial.SetFloat(DriftTime, time);
            Alpha(fog, opacity);
        }

        public void Finish()
        {
            configuration.Hide();
            morning.Stop();
            gameObject.SetActive(false);
        }

        static void Pose(RectTransform rect, Vector2 position, float scale)
        {
            rect.anchoredPosition = position;
            rect.localScale = new Vector3(scale, scale, 1);
        }

        static void Move(RectTransform rect, float x, float y) => rect.anchoredPosition = new Vector2(x, -y);
        static float Ramp(float time, float from, float to) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, to, time));

        static void Alpha(Graphic image, float value)
        {
            var color = image.color;
            color.a = value;
            image.color = color;
        }

        void OnDestroy()
        {
            if (!fogMaterial)
                return;
            if (Application.isPlaying)
                Destroy(fogMaterial);
            else
                DestroyImmediate(fogMaterial);
        }
    }
}

