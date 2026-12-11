using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public sealed class JourneyLoadingPresentation : MonoBehaviour
    {
        [Serializable]
        public struct Drift
        {
            public Image image;
            public Vector2 from, to;
            public float duration, phase, opacity;
        }

        public CanvasGroup screen;
        public RectTransform landscape;
        public Image lanternGlow;
        public Drift[] driftingLayers;
        public Image progressFill;
        public TMP_Text status, percentage;
        public CanvasGroup logo;
        public Image impactGlow;
        public Image[] impactMotes;
        public AnimationCurve logoTravel = new(
            new Keyframe(0f, 1f, 0f, 0f),
            new Keyframe(.55f, 0f, -3.45f, -.7f),
            new Keyframe(.66f, -.035f, 0f, 0f),
            new Keyframe(.81f, .016f, 0f, 0f),
            new Keyframe(1f, 0f, 0f, 0f));

        public float Progress => progressFill.fillAmount;
        public string Status => status.text;

        bool reducedMotion;
        double enteredAt;

        public void PrepareForJourney(bool reduceMotion)
        {
            reducedMotion = reduceMotion;
            enteredAt = Time.realtimeSinceStartupAsDouble;
            SampleAtmosphere(0);
            SampleLogoArrival(0);
        }

        public void SetProgress(float fraction, string message)
        {
            float progress = Mathf.Clamp01(fraction);
            progressFill.fillAmount = progress;
            status.text = message;
            percentage.SetText("{0}%", Mathf.FloorToInt(progress * 100));
        }

        void Update() => SampleAtmosphere((float)(Time.realtimeSinceStartupAsDouble - enteredAt));

        void SampleAtmosphere(float elapsed)
        {
            float time = reducedMotion ? 0 : elapsed;
            float zoom = 1.045f + .014f * (1 - Mathf.Cos(time * .28f));
            Vector2 overscan = landscape.rect.size * ((zoom - 1) * .45f);
            landscape.anchoredPosition = new Vector2(Mathf.Min(14, overscan.x) * Mathf.Sin(time * .23f),
                Mathf.Min(7, overscan.y) * Mathf.Sin(time * .32f));
            landscape.localScale = Vector3.one * zoom;
            Opacity(lanternGlow, .15f + .035f * Mathf.Sin(time * 3.4f) + .02f * Mathf.Sin(time * 6.8f));

            foreach (var layer in driftingLayers)
            {
                float cycle = Mathf.Repeat(time / layer.duration + layer.phase, 1);
                layer.image.rectTransform.anchoredPosition = Vector2.Lerp(layer.from, layer.to, cycle);
                Opacity(layer.image, layer.opacity * Mathf.Sin(cycle * Mathf.PI));
            }
        }

        public IEnumerator PlayArrival()
        {
            yield return Animate(reducedMotion ? .25f : 1.22f, SampleLogoArrival);
        }

        public IEnumerator RevealWorld()
        {
            yield return Animate(reducedMotion ? .18f : .56f, phase => screen.alpha = 1 - phase);
        }

        void SampleLogoArrival(float phase)
        {
            var mark = (RectTransform)logo.transform;
            float distance = ((RectTransform)transform).rect.height * .34f + mark.rect.height * .5f + 42;
            float contact = Mathf.InverseLerp(.54f, .70f, phase);
            float squash = reducedMotion ? 0 : Mathf.Sin(contact * Mathf.PI);
            mark.anchoredPosition = new Vector2(0, reducedMotion ? 0 : distance * logoTravel.Evaluate(phase));
            mark.localScale = new Vector3(1 + .045f * squash, 1 - .065f * squash, 1);
            logo.alpha = reducedMotion ? Mathf.SmoothStep(0, 1, phase) : Mathf.Clamp01(phase * 12);

            float burst = phase < .55f || reducedMotion ? 0 : Mathf.InverseLerp(.55f, .96f, phase);
            float bright = Mathf.Sin(burst * Mathf.PI) * (1 - burst);
            Opacity(impactGlow, bright * .58f);
            for (int i = 0; i < impactMotes.Length; i++)
            {
                float direction = Mathf.Lerp(-1, 1, (i + .5f) / impactMotes.Length);
                var mote = impactMotes[i];
                float travel = 1 - (1 - burst) * (1 - burst);
                mote.rectTransform.anchoredPosition = new Vector2(
                    direction * Mathf.Lerp(70, 372, travel), Mathf.Sin(burst * Mathf.PI) * (16 + i % 4 * 8));
                Opacity(mote, bright * 1.25f);
            }
        }

        static IEnumerator Animate(float duration, Action<float> sample)
        {
            float elapsed = 0;
            while (elapsed < duration)
            {
                sample(elapsed / duration);
                yield return null;
                elapsed += MenuTransitionTime.Step;
            }
            sample(1);
        }

        static void Opacity(Graphic image, float alpha)
        {
            Color color = image.color;
            color.a = Mathf.Clamp01(alpha);
            image.color = color;
        }
    }
}
