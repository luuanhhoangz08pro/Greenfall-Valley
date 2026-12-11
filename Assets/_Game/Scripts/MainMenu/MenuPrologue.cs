using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public sealed class MenuPrologue : MonoBehaviour
    {
        public const float BannerSettledAt = 4.44f;
        public const float FirstButtonAt = 4.56f;
        public const float Duration = 5.65f;
        public const float ReducedDuration = 2.05f;

        const float GlideAt = 1.34f;
        const float LandAt = 2.63f;
        const float PeelAt = LandAt - .045f;
        const float GripAt = 3.11f;
        const float TugAt = 3.43f;
        const float ImpactAt = 3.94f;
        const float ReleaseAt = 4.48f;
        const float SpriteScale = 2.75f;
        static readonly Vector2 Landing = new(561, 817);
        static readonly Vector2 BootOrigin = new(32, 57);

        public Image duskVeil, vignette, storyShade, willowMark;
        public TMP_Text storyLine, welcomeLine;
        public Image highCloud, lowCloud, riverMist;
        public Image courier, wing, groundShadow, ropeEye;
        public MenuPrologueRope rope;
        public Image[] dust, leaves;
        public Sprite glide, land, reach, brace, tug, wave, walkA, walkB;
        public CanvasGroup skipGroup;
        public Button skipButton;
        public TMP_Text skipLabel;
        public AudioClip leafBrush, bootstep, bannerKnock;

        MenuSceneView view;
        Reveal[] reveals;
        Image bannerImage;
        Vector2 bannerRest, glowRest;
        Quaternion bannerRotation, glowRotation;
        Color bannerColor, glowColor;
        bool skipRequested;

        readonly struct Reveal
        {
            readonly RectTransform rect;
            readonly Vector2 origin;
            readonly CanvasGroup group;
            readonly float opacity;

            public Reveal(RectTransform rect)
            {
                this.rect = rect;
                origin = rect.anchoredPosition;
                group = rect.TryGetComponent<CanvasGroup>(out var existing)
                    ? existing : rect.gameObject.AddComponent<CanvasGroup>();
                opacity = group.alpha;
            }

            public void Show(float fraction, float rise)
            {
                group.alpha = opacity * fraction;
                rect.anchoredPosition = origin + Vector2.down * (rise*(1-fraction));
            }
        }

        public IEnumerator Play(MenuSceneView menu, EventSystem events, MenuAudio audio, bool english, bool reducedMotion,
            bool afterFilm = false)
        {
            if (reveals == null || view != menu)
                Prepare(menu, english);
            else
                UpdateLanguage(english);

            float firstFrame = afterFilm ? (reducedMotion ? 1.08f : GlideAt + .20f) : 0;
            Sample(firstFrame, reducedMotion, afterFilm);
            skipButton.onClick.AddListener(RequestSkip);
            events.SetSelectedGameObject(skipButton.gameObject);

            float duration = reducedMotion ? ReducedDuration : Duration;
            float time = firstFrame;
            while (!skipRequested && time < duration)
            {
                yield return null;
                if (skipRequested)
                    break;
                float previous = time;
                time = Mathf.Min(time + MenuTransitionTime.Step * (afterFilm && !reducedMotion ? 1.10f : 1), duration);
                Sample(time, reducedMotion, afterFilm);
                if (!reducedMotion)
                {
                    if (Crossed(previous, time, GlideAt + .37f))
                        audio.PlayWorld(leafBrush, .48f);
                    if (Crossed(previous, time, LandAt))
                        audio.PlayWorld(bootstep, .66f);
                    if (Crossed(previous, time, ImpactAt))
                        audio.PlayWorld(bannerKnock, .69f);
                }
            }

            skipButton.onClick.RemoveListener(RequestSkip);
            Finish();
        }

        public void RequestSkip() => skipRequested = true;

        internal void PrepareBehindFilm(MenuSceneView menu, bool english, bool reducedMotion)
        {
            Prepare(menu, english);
            Sample(0, reducedMotion, afterFilm: true);
        }

        // The Editor also samples these poses to inspect the opening without playing the scene.
        public void Prepare(MenuSceneView menu, bool english)
        {
            view = menu;
            skipRequested = false;
            bannerImage = view.logo.GetComponent<Image>();
            bannerRest = TopLeft(view.logo);
            glowRest = TopLeft(view.logoGlow.rectTransform);
            bannerRotation = view.logo.localRotation;
            glowRotation = view.logoGlow.rectTransform.localRotation;
            bannerColor = bannerImage.color;
            glowColor = view.logoGlow.color;

            var buttons = new[] { view.createButton, view.continueButton, view.loadButton,
                view.settingsButton, view.exitButton, view.mute };
            reveals = new Reveal[buttons.Length + 2];
            view.main.interactable = false;
            view.main.blocksRaycasts = false;
            view.main.alpha = 1;
            view.main.gameObject.SetActive(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                reveals[i] = new Reveal((RectTransform)buttons[i].transform);
                buttons[i].RefreshForEntrance();
            }
            reveals[6] = new Reveal(view.version.rectTransform);
            reveals[7] = new Reveal(view.copyright.rectTransform);

            UpdateLanguage(english);
            gameObject.SetActive(true);
        }

        void UpdateLanguage(bool english)
        {
            storyLine.text = MenuLanguage.Get(MenuText.ProloguePath, english);
            welcomeLine.text = MenuLanguage.Get(MenuText.PrologueHome, english);
            skipLabel.text = MenuLanguage.Get(MenuText.PrologueSkip, english);
        }

        public void Sample(float time, bool reducedMotion, bool afterFilm = false)
        {
            float curtain = reducedMotion ? 1 - Ramp(time, 0, .56f) : 1 - Ramp(time, 0, 1.05f);
            float storyOut = 1 - (reducedMotion ? Ramp(time, 1.14f, 1.64f) : Ramp(time, 2.67f, 3.29f));
            float story = Ramp(time, .28f, .90f) * storyOut;
            float welcome = Ramp(time, reducedMotion ? .35f : .86f, reducedMotion ? .74f : 1.42f) * storyOut;
            float skipEnds = reducedMotion ? 1.61f : 5.02f;
            float skip = Ramp(time, .07f, .50f) * (1 - Ramp(time, skipEnds, skipEnds + .34f));
            skipGroup.alpha = skip;
            skipGroup.blocksRaycasts = skip > .12f;

            Alpha(duskVeil, afterFilm ? 0 : .95f * curtain);
            float vignetteAlpha = reducedMotion ? story*.8f : 1 - Ramp(time, 3.35f, 4.56f);
            Alpha(vignette, afterFilm ? .25f*vignetteAlpha : vignetteAlpha);
            Alpha(storyShade, afterFilm ? 0 : story*.94f);
            Alpha(storyLine, afterFilm ? 0 : story);
            Alpha(welcomeLine, afterFilm ? 0 : welcome);
            Alpha(willowMark, afterFilm ? 0 : welcome*.88f);

            if (reducedMotion)
            {
                Banner(Vector2.zero, 0, 0);
                Alpha(bannerImage, bannerColor.a * Ramp(time, 1.15f, 1.57f));
                Alpha(view.logoGlow, glowColor.a * Ramp(time, 1.15f, 1.57f));
                Weather(0, 0);
                HideCourier();
                RevealButtons(time, 1.61f, 0, 0);
                return;
            }

            Alpha(bannerImage, bannerColor.a);
            Weather(time, (afterFilm ? .12f : 1)*Ramp(time, .05f, .75f) * (1 - Ramp(time, 3.62f, 5.24f)));
            Vector2 hook = AnimateBanner(time);
            AnimateCourier(time, hook);
            RevealButtons(time, FirstButtonAt, .13f, 13);
        }

        public void Finish()
        {
            foreach (var item in reveals)
                item.Show(1, 0);
            reveals = null;
            Place(view.logo, bannerRest);
            Place(view.logoGlow.rectTransform, glowRest);
            view.logo.localRotation = bannerRotation;
            view.logoGlow.rectTransform.localRotation = glowRotation;
            bannerImage.color = bannerColor;
            view.logoGlow.color = glowColor;
            gameObject.SetActive(false);
        }

        void RevealButtons(float time, float start, float delay, float rise)
        {
            for (int i = 0; i < reveals.Length; i++)
            {
                float began = start + Mathf.Min(i, 5)*delay;
                reveals[i].Show(Ramp(time, began, began + .34f), rise);
            }
        }

        void Weather(float time, float opacity)
        {
            Place(highCloud.rectTransform, new Vector2(-65 + 161*time, 236 - 12*time));
            Place(lowCloud.rectTransform, new Vector2(1605 - 106*time, 288 + 15*time));
            Place(riverMist.rectTransform, new Vector2(351 + 195*time, 908 - 12*time));
            Alpha(highCloud, .85f*opacity);
            Alpha(lowCloud, .71f*opacity);
            Alpha(riverMist, .67f*opacity);
        }

        Vector2 AnimateBanner(float time)
        {
            float firstPull = Ramp(time, GripAt, TugAt);
            float drop = Fraction(time, TugAt, ImpactAt);
            float settle = Fraction(time, ImpactAt, BannerSettledAt);
            float swing = (1 - settle)*(1 - settle);
            // The left edge leads the fall. The weight swings past its seat and is caught.
            float height = Mathf.Lerp(-310, -217, firstPull) + 237*drop*drop;
            float angle = Mathf.Lerp(4, -7.5f, firstPull) + 10.5f*drop;
            if (time >= ImpactAt)
            {
                height = 20 * Mathf.Cos(settle*Mathf.PI*1.92f) * swing;
                angle = 3 * Mathf.Cos(settle*Mathf.PI*2.1f) * swing;
            }
            return Banner(new Vector2(18*(1 - drop), height), angle,
                Mathf.Sin(Mathf.PI*Ramp(time, ImpactAt, ImpactAt+.28f))*.14f);
        }

        Vector2 Banner(Vector2 offset, float angle, float glowKick)
        {
            Vector2 center = bannerRest + view.logo.sizeDelta*.5f;
            Place(view.logo, center + offset + Rotate(bannerRest - center, angle));
            Place(view.logoGlow.rectTransform, center + offset + Rotate(glowRest - center, angle));
            var rotation = Quaternion.Euler(0, 0, -angle);
            view.logo.localRotation = rotation * bannerRotation;
            view.logoGlow.rectTransform.localRotation = rotation * glowRotation;
            Alpha(view.logoGlow, glowColor.a + glowKick);
            return center + offset + Rotate(bannerRest + new Vector2(33, 150) - center, angle);
        }

        void AnimateCourier(float time, Vector2 hook)
        {
            float flight = Fraction(time, GlideAt, LandAt);
            Vector2 foot = FlightFoot(flight);
            float tilt = FlightTilt(flight);
            float gripFade = Ramp(time, 2.45f, GripAt);
            float ropeFade = gripFade * (1 - Ramp(time, ReleaseAt, 4.76f));
            Vector2 handPixel = new(50, 29);
            Sprite pose = glide;
            float opacity = time >= GlideAt ? 1 : 0;
            bool walking = time >= 4.97f;

            if (time >= LandAt)
            {
                tilt = 0;
                pose = land;
                if (time >= 2.84f)
                    pose = reach;
                if (time >= GripAt)
                {
                    float braceStep = Ramp(time, GripAt, TugAt);
                    foot += new Vector2(-19*braceStep - 15*Ramp(time, TugAt, ImpactAt), 2*braceStep);
                    if (time < TugAt)
                    {
                        pose = brace;
                        handPixel = new Vector2(47, 35);
                    }
                    else
                    {
                        pose = tug;
                        handPixel = new Vector2(43, 42);
                    }
                    if (time >= ReleaseAt)
                        pose = wave;
                }
                if (walking)
                {
                    float exit = Fraction(time, 4.97f, Duration);
                    foot += new Vector2(-118*exit, 11*exit);
                    pose = Mathf.FloorToInt((time-4.97f)*11)%2 == 0 ? walkA : walkB;
                    opacity = 1 - Ramp(time, 5.26f, Duration);
                }
            }

            courier.sprite = pose;
            RotateImage(courier, tilt, walking);
            Place(courier.rectTransform, foot);
            Alpha(courier, opacity);

            float wingFlight = Fraction(Mathf.Min(time, PeelAt), GlideAt, LandAt);
            float wingTilt = FlightTilt(wingFlight);
            float peel = Fraction(time, PeelAt, 3.28f);
            Vector2 wingAnchor = FlightFoot(wingFlight) + Rotate(new Vector2(-8, -118.25f), wingTilt) +
                new Vector2(-144*peel, -89*peel + 8*Mathf.Sin(7*peel));
            Place(wing.rectTransform, wingAnchor);
            RotateImage(wing, wingTilt - 41*peel);
            Alpha(wing, opacity * (1 - Ramp(peel, .27f, 1)));

            float contact = Ramp(flight, .49f, 1);
            Place(groundShadow.rectTransform, new Vector2(foot.x - 8, Landing.y + 1 + (walking ? foot.y - Landing.y : 0)));
            groundShadow.rectTransform.localScale = new Vector3(.57f+.43f*contact, .61f+.39f*contact, 1);
            Alpha(groundShadow, opacity * (.15f + .72f*contact));
            LandingDust(time);
            LooseLeaves(time);

            Vector2 hand = foot + (handPixel - BootOrigin)*SpriteScale;
            if (time < GripAt)
                hand = Landing + (handPixel - BootOrigin)*SpriteScale +
                    new Vector2(12*Mathf.Sin((1-gripFade)*2.5f), -72*(1-gripFade));
            if (time >= ReleaseAt)
                hand += new Vector2(24, -218)*Ramp(time, ReleaseAt, 4.77f);
            float tension = Ramp(time, GripAt, TugAt) * (1 - Ramp(time, ReleaseAt, 4.77f));
            Vector2 curve = (hook + hand)*.5f + new Vector2(-58, 32)*(1-tension);
            rope.SetShape(hook, curve, hand, ropeFade);
            Place(ropeEye.rectTransform, hook);
            Alpha(ropeEye, ropeFade);
        }

        static Vector2 FlightFoot(float progress)
        {
            float descent = progress*progress*(2-progress);
            return Landing + new Vector2(-150*(1-progress) + 47*Mathf.Sin(Mathf.PI*progress), -850*(1-descent));
        }

        static float FlightTilt(float progress) => (11 - 15*progress)*Mathf.Sin(Mathf.PI*progress);

        void LandingDust(float time)
        {
            for (int i = 0; i < dust.Length; i++)
            {
                float spread = Fraction(time, LandAt + i*.035f, LandAt + .49f);
                float direction = i == 0 ? -1 : 1;
                Place(dust[i].rectTransform, Landing + new Vector2(direction*(21 + 43*spread), -3 - 22*spread));
                dust[i].rectTransform.localScale = Vector3.one * (.54f+.67f*spread);
                Alpha(dust[i], .95f*Mathf.Sin(Mathf.PI*spread)*(1-.48f*spread));
            }
        }

        void LooseLeaves(float time)
        {
            for (int i = 0; i < leaves.Length; i++)
            {
                float off = i*.077f;
                float travel = Fraction(time, LandAt-.12f + off, 3.76f + off);
                var point = Landing + new Vector2(-21 - 194*travel + 15*i, -145 - 11*i + 53*travel*travel);
                point.y -= Mathf.Sin(travel*Mathf.PI*2 + i) * 13;
                Place(leaves[i].rectTransform, point);
                RotateImage(leaves[i], travel*(126 + 24*i) + 28*i);
                Alpha(leaves[i], .9f*Ramp(travel, 0, .2f)*(1 - Ramp(travel, .53f, 1)));
            }
        }

        void HideCourier()
        {
            Alpha(courier, 0);
            Alpha(wing, 0);
            Alpha(groundShadow, 0);
            Alpha(ropeEye, 0);
            rope.SetShape(Vector2.zero, Vector2.zero, Vector2.zero, 0);
            foreach (var image in dust)
                Alpha(image, 0);
            foreach (var image in leaves)
                Alpha(image, 0);
        }

        static bool Crossed(float previous, float current, float cue) => previous < cue && current >= cue;
        static float Fraction(float time, float start, float end) => Mathf.InverseLerp(start, end, time);
        static float Ramp(float time, float start, float end) => Mathf.SmoothStep(0, 1, Fraction(time, start, end));
        static Vector2 TopLeft(RectTransform rect) => new(rect.anchoredPosition.x, -rect.anchoredPosition.y);
        static void Place(RectTransform rect, Vector2 point) => rect.anchoredPosition = new Vector2(point.x, -point.y);

        static Vector2 Rotate(Vector2 point, float angle)
        {
            float radians = angle * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians), sin = Mathf.Sin(radians);
            return new Vector2(point.x*cos - point.y*sin, point.x*sin + point.y*cos);
        }

        static void RotateImage(Image image, float angle, bool flip = false)
        {
            image.rectTransform.localRotation = Quaternion.Euler(0, 0, -angle);
            image.rectTransform.localScale = new Vector3(flip ? -1 : 1, 1, 1);
        }

        static void Alpha(Graphic graphic, float value)
        {
            var tint = graphic.color;
            tint.a = Mathf.Clamp01(value);
            graphic.color = tint;
        }
    }
}
