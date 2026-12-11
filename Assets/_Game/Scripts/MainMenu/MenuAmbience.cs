using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    [Serializable]
    public struct Lantern
    {
        public Image halo;
        public Light2D light;
        public Vector2 center;
    }

    public sealed class MenuAmbience : MonoBehaviour
    {
        static readonly int FlowTime = Shader.PropertyToID("_FlowTime");
        static readonly int Strength = Shader.PropertyToID("_Strength");
        static readonly int Waterfall = Shader.PropertyToID("_Waterfall");

        public MainMenuAnimationConfig tuning;
        public MenuAudio menuAudio;
        public Camera stageCamera;
        public Image water, waterfall, skyTint;
        public Image[] leaves, stars, clouds, smoke, fireflies, fallingLeaves, dust, drops, foam, reflections, ripples;
        public Image[] butterflies, chicken;
        public Lantern[] lanterns;
        public Image crystalGlow;
        public RectTransform fisher, pet, tail, blink, rod, line, bobber, meteor;

        Vector2[] cloudOrigin, butterflyOrigin, chickenOrigin;
        Material waterMaterial, fallMaterial;
        Image meteorImage;
        MenuRiverFish riverFish;
        bool reduced;
        float elapsed;
        int lastWidth, lastHeight;

        void Awake()
        {
            cloudOrigin = Origins(clouds);
            butterflyOrigin = Origins(butterflies);
            chickenOrigin = Origins(chicken);
            meteorImage = meteor.GetComponent<Image>();
            waterMaterial = new Material(water.material);
            fallMaterial = new Material(waterfall.material);
            water.material = waterMaterial;
            waterfall.material = fallMaterial;
            if (tuning.silverFish is { Length: >= 2 } && tuning.silverFish[0] && tuning.silverFish[1])
                riverFish = new MenuRiverFish(water, tuning.silverFish, tuning.goldFish,
                    ripples[0].sprite, drops[0].sprite, menuAudio);
        }

        public void Apply(bool reducedMotion, int quality)
        {
            reduced = reducedMotion;
            quality = Mathf.Clamp(quality, 0, 2);
            Activate(fireflies, reduced ? 0 : quality == 0 ? 5 : quality == 1 ? 10 : fireflies.Length);
            Activate(fallingLeaves, reduced ? 0 : 2 + quality * 3);
            Activate(dust, reduced ? 0 : 2 + quality * 4);
            Activate(drops, reduced ? 0 : 4 + quality * 6);
            Activate(foam, reduced ? 0 : 2 + quality * 4);
            Activate(reflections, reduced ? 0 : 6 + quality * 6);
            Activate(ripples, reduced ? 0 : quality == 0 ? 1 : ripples.Length);
            Activate(butterflies, reduced ? 0 : quality == 0 ? 1 : butterflies.Length);
            Activate(chicken, reduced ? 0 : chicken.Length);
            Activate(smoke, reduced ? 0 : quality == 0 ? 3 : smoke.Length);
            riverFish?.Apply(reduced, quality, elapsed);
            meteor.gameObject.SetActive(!reduced && quality > 0);
            SetAlpha(crystalGlow, reduced ? .46f : .64f);
            SetAlpha(skyTint, reduced ? .15f : .29f);

            waterMaterial.SetFloat(Strength, reduced ? 0 : tuning.waterStrength);
            fallMaterial.SetFloat(Strength, reduced ? 0 : tuning.waterfallStrength);
            fallMaterial.SetFloat(Waterfall, 1);
            if (reduced)
            {
                AnimateCharacter(0, true);
                foreach (var leaf in leaves)
                    leaf.rectTransform.localRotation = Quaternion.identity;
                for (int i = 0; i < clouds.Length; i++)
                    clouds[i].rectTransform.anchoredPosition = cloudOrigin[i];
                foreach (var star in stars)
                    SetAlpha(star, .31f);
                foreach (var lantern in lanterns)
                    Light(lantern, .81f);
            }
        }

        void Update()
        {
            if (lastWidth != Screen.width || lastHeight != Screen.height)
                PlaceWorldLights();
            if (reduced)
                return;

            float step = Time.unscaledDeltaTime * tuning.tempo;
            elapsed += step;
            waterMaterial.SetFloat(FlowTime, elapsed);
            fallMaterial.SetFloat(FlowTime, elapsed);
            AnimateSky(elapsed);
            AnimateFarm(elapsed);
            AnimateWater(elapsed);
            riverFish?.Update(elapsed, step);
            AnimateCharacter(elapsed, false);
            AnimateSpecks(elapsed);
        }

        void AnimateSky(float time)
        {
            SetAlpha(skyTint, (.21f + .15f * Mathf.Sin(time*.035f)) * tuning.skyShift);
            for (int i = 0; i < clouds.Length; i++)
            {
                clouds[i].rectTransform.anchoredPosition = cloudOrigin[i] + new Vector2(Mathf.Sin(time*.039f+i)*66*tuning.drift, 0);
                SetAlpha(clouds[i], .16f+.065f*Mathf.Sin(time*.12f + i));
            }
            for (int i = 0; i < stars.Length; i++)
                SetAlpha(stars[i], .29f+.24f*Mathf.Sin(time*.93f*(.62f + Hash(i,7)) + i*2.1f));

            if (meteor.gameObject.activeSelf)
            {
                float cycle = Mathf.Repeat(time+4, tuning.shootingStarInterval);
                SetAlpha(meteorImage, cycle < 1.35f ? .82f * Mathf.Sin(Mathf.PI * cycle/1.35f) : 0);
                Place(meteorImage, 1640 - Mathf.Min(cycle, 1.4f)*175, 29 + Mathf.Min(cycle,1.4f)*110);
            }
        }

        void AnimateFarm(float time)
        {
            for (int i = 0; i < leaves.Length; i++)
            {
                float angle = tuning.sway * (3.1f*Mathf.Sin(time*.66f + 1.8f*i) + 1.5f*Mathf.Sin(time*1.17f + i));
                leaves[i].rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
            }
            for (int i = 0; i < smoke.Length; i++)
            {
                if (!smoke[i].gameObject.activeSelf)
                    continue;
                float t = Mathf.Repeat(time*.24f + (float)i/smoke.Length, 1);
                Place(smoke[i], 755 + 64*t*t + Mathf.Sin(8*t)*4, 290 - 129*t);
                smoke[i].rectTransform.localScale = Vector3.one * (.55f + 2.3f*t);
                SetAlpha(smoke[i], .35f*Mathf.Sin(Mathf.PI*t)*(1-.43f*t));
            }
            for (int i = 0; i < lanterns.Length; i++)
                Light(lanterns[i], .78f + tuning.lightFlicker*(.12f*Mathf.Sin(time*2.03f+i*2.7f)+.065f*Mathf.Sin(time*3.2f+i)));
            for (int i = 0; i < butterflies.Length; i++)
            {
                if (!butterflies[i].gameObject.activeSelf)
                    continue;
                butterflies[i].rectTransform.anchoredPosition = butterflyOrigin[i] +
                    new Vector2(23*Mathf.Sin(time*.79f+i), 11*Mathf.Sin(time*1.7f+i*1.8f));
                butterflies[i].rectTransform.localScale = new Vector3(.7f+.3f*Mathf.Cos(time*11+i), 1, 1);
            }
            for (int i = 0; i < chicken.Length; i++)
            {
                if (!chicken[i].gameObject.activeSelf)
                    continue;
                float angle = time*.49f + i*2;
                chicken[i].rectTransform.anchoredPosition = chickenOrigin[i] +
                    new Vector2(10*Mathf.Sin(angle), Mathf.Abs(Mathf.Sin(time*4.8f+i))*2);
                chicken[i].rectTransform.localScale = new Vector3(Mathf.Cos(angle) < 0 ? -1 : 1, 1, 1);
            }
            SetAlpha(crystalGlow, .52f+.22f*Mathf.Sin(time*1.13f));
            crystalGlow.rectTransform.localScale = Vector3.one * (1.06f+.10f*Mathf.Sin(time*.81f));
        }

        void AnimateWater(float time)
        {
            for (int i = 0; i < reflections.Length; i++)
            {
                if (!reflections[i].gameObject.activeSelf)
                    continue;
                int source = i % 3;
                float x = source == 0 ? 663 : source == 1 ? 1100 : 1397;
                float depth = Hash(i, 1);
                Place(reflections[i], x + (18+64*depth)*Mathf.Sin(time*.82f+i*2), 881 + 155*depth);
                SetAlpha(reflections[i], .28f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(time*1.4f+i*3)),2));
            }
            for (int i = 0; i < drops.Length; i++)
            {
                if (!drops[i].gameObject.activeSelf)
                    continue;
                float t = Mathf.Repeat(time*1.6f+i*.677f, 1);
                float spread = Hash(i, 2) - .5f;
                Place(drops[i], 1416 + spread*(36+118*t), 851 - 83*t*(1-t));
                SetAlpha(drops[i], .67f * (1-t));
            }
            for (int i = 0; i < foam.Length; i++)
            {
                if (!foam[i].gameObject.activeSelf)
                    continue;
                float t = Mathf.Repeat(time*.57f + i*.347f, 1);
                float direction = (Hash(i,1)-.5f)*2;
                Place(foam[i], 1416 + direction*(24+75*t), 851+22*t+Hash(i,2)*9);
                foam[i].rectTransform.localScale = new Vector3(.45f+1.65f*t, .70f+.3f*t, 1);
                SetAlpha(foam[i], .37f*(1-t));
            }
            for (int i = 0; i < ripples.Length; i++)
            {
                if (!ripples[i].gameObject.activeSelf)
                    continue;
                float wave = Mathf.Repeat(time*.35f + i*.333f, 1);
                Place(ripples[i], i == 2 ? 1417 : 1119, i == 2 ? 866 : 948);
                ripples[i].rectTransform.localScale = Vector3.one * (.32f+1.15f*wave);
                SetAlpha(ripples[i], .54f * Mathf.Sin(Mathf.PI*wave)*(1-wave*.67f));
            }
        }

        void AnimateCharacter(float time, bool still)
        {
            float breath = still ? 0 : Mathf.Sin(time*1.85f);
            float shake = still ? 0 : 6*Mathf.Sin(time*.75f) + 2*Mathf.Sin(time*1.9f);
            float floatY = still ? 0 : 2.8f*Mathf.Sin(time*2.7f) + .8f*Mathf.Sin(time*4.4f);
            fisher.localScale = new Vector3(1, 1+.019f*breath, 1);
            float crouch = still ? 0 : Mathf.Pow(Mathf.Max(0,Mathf.Sin(time*.61f+1.9f)),15);
            pet.localScale = new Vector3(1+.045f*crouch, 1-.11f*crouch+.019f*breath, 1);
            tail.localRotation = Quaternion.Euler(0, 0, still ? 0 : 12*Mathf.Sin(time*4.9f)*(.45f+.55f*crouch));
            blink.gameObject.SetActive(!still && Mathf.Repeat(time+2.7f, 5.5f) < .12f);
            var tip = new Vector2(1093 + shake*.4f, 781 + shake);
            var start = new Vector2(857, 836 - breath*1.3f);
            Segment(rod, start, tip, 3.6f);
            Segment(line, tip, new Vector2(1119, 943+floatY), 1.35f);
            bobber.anchoredPosition = new Vector2(1119, -943-floatY);
        }

        void AnimateSpecks(float time)
        {
            for (int i = 0; i < fireflies.Length; i++)
            {
                if (!fireflies[i].gameObject.activeSelf)
                    continue;
                float x = 478 + 868*Hash(i,3);
                float y = 681 + 157*Hash(i,4);
                Place(fireflies[i], x + 39*Mathf.Sin(time*.40f+i*2), y + 18*Mathf.Cos(time*.61f+i*1.7f));
                SetAlpha(fireflies[i], tuning.fireflyGlow*Mathf.Pow(Mathf.Max(0,Mathf.Sin(time*(.61f+Hash(i,5)) + i*3.2f)),2));
            }
            for (int i = 0; i < fallingLeaves.Length; i++)
            {
                if (!fallingLeaves[i].gameObject.activeSelf)
                    continue;
                float t = Mathf.Repeat(.089f*time + i*.416f,1);
                Place(fallingLeaves[i], 172+337*Hash(i,10) + (100*t + Mathf.Sin(15*t+i)*19)*tuning.drift,
                    44 + 471*t + Hash(i,14)*94);
                fallingLeaves[i].rectTransform.localRotation = Quaternion.Euler(0,0, 85*Mathf.Sin(12*t+i));
                SetAlpha(fallingLeaves[i], .59f*Mathf.Sin(Mathf.PI*t));
            }
            for (int i = 0; i < dust.Length; i++)
            {
                if (!dust[i].gameObject.activeSelf)
                    continue;
                float t = Mathf.Repeat(time*.23f + i*.67f,1);
                Place(dust[i], 1656 + (Hash(i, 5)-.45f)*102 + Mathf.Sin(t*5+i)*15, 825-95*t+34*Hash(i,1));
                SetAlpha(dust[i], .62f*Mathf.Sin(Mathf.PI*t)*(1-t*.45f));
            }
        }

        void PlaceWorldLights()
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            float unit = Mathf.Min(lastWidth / MenuWidgets.StageWidth, lastHeight / MenuWidgets.StageHeight);
            float marginX = (lastWidth - MenuWidgets.StageWidth*unit)*.5f;
            float marginY = (lastHeight - MenuWidgets.StageHeight*unit)*.5f;
            float visibleX = MenuWidgets.StageWidth*unit/Mathf.Max(1,lastWidth);
            float visibleY = MenuWidgets.StageHeight*unit/Mathf.Max(1,lastHeight);

            foreach (var lantern in lanterns)
            {
                if (!lantern.light)
                    continue;
                var xy = lantern.center;
                lantern.light.transform.position = stageCamera.ViewportToWorldPoint(new Vector3(
                    marginX / Mathf.Max(1,lastWidth) + xy.x/MenuWidgets.StageWidth * visibleX,
                    1f - marginY / Mathf.Max(1,lastHeight) - xy.y/MenuWidgets.StageHeight * visibleY,
                    9f));
            }
        }

        void OnDestroy()
        {
            if (waterMaterial)
                Destroy(waterMaterial);
            if (fallMaterial)
                Destroy(fallMaterial);
        }

        static Vector2[] Origins(Image[] images)
        {
            var positions = new Vector2[images.Length];
            for (int i = 0; i < positions.Length; i++)
                positions[i] = images[i].rectTransform.anchoredPosition;
            return positions;
        }

        static void Activate(Image[] set, int count)
        {
            for (int i = 0; i < set.Length; i++)
                set[i].gameObject.SetActive(i < count);
        }

        static void Light(Lantern lantern, float brightness)
        {
            SetAlpha(lantern.halo, brightness);
            if (lantern.light)
                lantern.light.intensity = brightness;
        }

        static float Hash(int i, int seed)
        {
            uint bits = unchecked((uint)(i + 1) * 747796405u + (uint)seed * 2891336453u);
            bits = ((bits >> (int)((bits >> 28) + 4)) ^ bits) * 277803737u;
            return ((bits >> 22) ^ bits) * (1f / 4294967295f);
        }

        static void Place(Image image, float x, float y) =>
            image.rectTransform.anchoredPosition = new Vector2(Mathf.Round(x*.5f)*2, -Mathf.Round(y*.5f)*2);

        static void SetAlpha(Image image, float opacity)
        {
            var color = image.color;
            color.a = Mathf.Clamp01(opacity);
            image.color = color;
        }

        static void Segment(RectTransform value, Vector2 from, Vector2 to, float thickness)
        {
            var delta = to-from;
            value.anchoredPosition = new Vector2((to.x+from.x)*.5f,-(to.y+from.y)*.5f);
            value.sizeDelta = new Vector2(delta.magnitude,thickness);
            value.localRotation = Quaternion.Euler(0,0,-Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
        }
    }
}
