using UnityEngine;
using UnityEngine.UI;
using static Willowhaven.MainMenu.MenuWidgets;

namespace Willowhaven.MainMenu
{
    internal sealed class MenuRiverFish
    {
        const float JumpDuration = .94f;
        const float JumpDistance = 102f;
        const float SplashDuration = .90f;

        static readonly Lane[] Lanes =
        {
            new(1020, 1314, 973, 28, 49),
            new(410, 740, 993, 24, 54),
            new(1470, 1762, 935, 33, 43),
            new(780, 1075, 1041, 20, 57)
        };

        readonly RectTransform shallows, surface;
        readonly Swimmer[] swimmers = new Swimmer[Lanes.Length];
        readonly Image airborne;
        readonly WaterHit takeoff, landing;
        readonly MenuAudio audio;
        int activeCount, nextSwimmer;
        Swimmer jumping;
        float jumpTime, startX, surfaceY, distance, height, nextJump = 2.35f;

        public MenuRiverFish(Image water, Sprite[] silver, Sprite[] gold, Sprite ripple, Sprite drop, MenuAudio audio)
        {
            this.audio = audio;
            var river = water.transform.parent;
            shallows = Rect("Fish Shadows", river, 0, 0, StageWidth, StageHeight);
            shallows.SetSiblingIndex(water.transform.GetSiblingIndex() + 1);
            surface = Rect("Jumping Fish", river, 0, 0, StageWidth, StageHeight);
            for (int i = 0; i < swimmers.Length; i++)
            {
                var frames = i % 2 == 0 || gold is not { Length: >= 2 } || !gold[0] || !gold[1] ? silver : gold;
                var shadow = Piece("Fish Shadow " + (i + 1), shallows, frames[0], Lanes[i].Width, .46f);
                swimmers[i] = new Swimmer(shadow, frames, Lanes[i], i);
            }
            takeoff = new WaterHit("Takeoff", surface, ripple, drop);
            landing = new WaterHit("Landing", surface, ripple, drop);
            airborne = Piece("Leaping Fish", surface, silver[0], Lanes[0].Width, .5f);
            airborne.enabled = false;
        }

        public void Apply(bool reduced, int quality, float time)
        {
            activeCount = reduced ? 0 : quality + 2;
            shallows.gameObject.SetActive(!reduced);
            surface.gameObject.SetActive(!reduced);
            for (int i = 0; i < swimmers.Length; i++)
                swimmers[i].Shadow.enabled = i < activeCount && swimmers[i] != jumping;
            if (jumping != null && System.Array.IndexOf(swimmers, jumping) >= activeCount)
            {
                EndJump();
                nextJump = time + 2.35f;
            }
            if (reduced)
            {
                takeoff.Reset();
                landing.Reset();
                nextJump = time + 2.35f;
            }
        }

        public void Update(float time, float step)
        {
            if (activeCount == 0)
                return;

            for (int i = 0; i < activeCount; i++)
            {
                var fish = swimmers[i];
                float swim = time * 1.7f + fish.Phase;
                float depth = .5f + .5f * Mathf.Sin(swim * .59f);
                if (fish != jumping)
                {
                    fish.Move(step);
                    DrawShadow(fish, time, swim, depth);
                }
            }

            if (jumping == null && time >= nextJump)
                BeginJump(time);
            if (jumping != null)
                DrawJump(time);

            takeoff.Update(time);
            landing.Update(time);
        }

        void BeginJump(float time)
        {
            jumping = swimmers[nextSwimmer % activeCount];
            nextSwimmer++;
            jumpTime = time;
            startX = jumping.X;
            surfaceY = jumping.Depth(time) - 5;
            var lane = jumping.Route;
            var direction = jumping.Direction;
            if (startX + direction * JumpDistance < lane.Min || startX + direction * JumpDistance > lane.Max)
                direction = -direction;
            distance = direction * JumpDistance;
            height = 65 + 6 * (nextSwimmer % 3);
            jumping.Shadow.enabled = false;
            airborne.rectTransform.sizeDelta = new Vector2(lane.Width, lane.Width * .5f);
            airborne.enabled = true;
            takeoff.Start(time, startX, surfaceY, .74f);
        }

        void DrawJump(float time)
        {
            float age = time - jumpTime;
            float phase = Mathf.Clamp01(age / JumpDuration);
            float x = startX + distance * phase;
            float sign = Mathf.Sign(distance);
            if (age >= JumpDuration)
            {
                jumping.X = x;
                jumping.Direction = sign;
                landing.Start(time, x, surfaceY, 1);
                audio?.Play(MenuCue.WaterSplash);
                EndJump();
                nextJump = time + 6.2f + 1.4f * (nextSwimmer % 3);
                return;
            }

            Place(airborne, x, surfaceY - 4 * height * phase * (1 - phase));
            airborne.sprite = jumping.Frame(time);
            airborne.rectTransform.localScale = new Vector3(sign, 1, 1);
            float slope = 4 * height * (1 - 2 * phase);
            airborne.rectTransform.localRotation = Quaternion.Euler(0, 0,
                sign * Mathf.Atan2(slope, JumpDistance) * Mathf.Rad2Deg);
            float opacity = Mathf.Min(1, Mathf.Min(phase, 1 - phase) * 12);
            airborne.color = new Color(1, 1, 1, opacity);
        }

        void EndJump()
        {
            if (jumping != null)
                jumping.Shadow.enabled = System.Array.IndexOf(swimmers, jumping) < activeCount;
            jumping = null;
            airborne.enabled = false;
        }

        static void DrawShadow(Swimmer fish, float time, float swim, float depth)
        {
            Place(fish.Shadow, fish.X, fish.Depth(time));
            fish.Shadow.sprite = fish.Frame(time);
            fish.Shadow.rectTransform.localRotation = Quaternion.Euler(0, 0, 5 * Mathf.Sin(swim));
            fish.Shadow.rectTransform.localScale = new Vector3(fish.Direction, .84f + .16f * depth, 1);
            fish.Shadow.color = new Color(.22f, .34f, .50f, .30f + .22f * depth);
        }

        static Image Piece(string name, Transform parent, Sprite sprite, float width, float ratio)
        {
            var image = Image(name, parent, sprite, 0, 0, width, width * ratio);
            image.rectTransform.pivot = new Vector2(.5f, .5f);
            return image;
        }

        static void Place(Image image, float x, float y) =>
            image.rectTransform.anchoredPosition = new Vector2(2 * Mathf.Round(x * .5f), -2 * Mathf.Round(y * .5f));

        readonly struct Lane
        {
            public readonly float Min, Max, Waterline, Speed, Width;

            public Lane(float min, float max, float waterline, float speed, float width)
            {
                Min = min;
                Max = max;
                Waterline = waterline;
                Speed = speed;
                Width = width;
            }
        }

        sealed class Swimmer
        {
            public readonly Image Shadow;
            public readonly Lane Route;
            public readonly float Phase;
            readonly Sprite[] frames;
            public float X, Direction;

            public Swimmer(Image shadow, Sprite[] frames, Lane route, int index)
            {
                Shadow = shadow;
                this.frames = frames;
                Route = route;
                Phase = 1.83f * index;
                Direction = index % 2 == 0 ? 1 : -1;
                X = Mathf.Lerp(route.Min, route.Max, .20f + .18f * index);
            }

            public void Move(float step)
            {
                X = Mathf.Clamp(X + Direction * Route.Speed * step, Route.Min, Route.Max);
                if (X == Route.Min || X == Route.Max)
                    Direction = X == Route.Min ? 1 : -1;
            }

            public Sprite Frame(float time) => frames[Mathf.FloorToInt(time * 7 + Phase) % 2];
            public float Depth(float time) => Route.Waterline + 7 * Mathf.Sin(time * 1.28f + Phase);
        }

        sealed class WaterHit
        {
            readonly Image ring;
            readonly Image[] drops = new Image[5];
            float started = float.NegativeInfinity, x, y, strength;

            public WaterHit(string name, Transform parent, Sprite ripple, Sprite drop)
            {
                ring = Piece(name + " Ripple", parent, ripple, 87, .30f);
                for (int i = 0; i < drops.Length; i++)
                    drops[i] = Piece(name + " Drop " + (i + 1), parent, drop, 6 - i % 2, 1);
                Reset();
            }

            public void Start(float time, float x, float y, float strength)
            {
                started = time;
                this.x = x;
                this.y = y;
                this.strength = strength;
                ring.enabled = true;
                foreach (var drop in drops)
                    drop.enabled = true;
            }

            public void Update(float time)
            {
                if (!ring.enabled)
                    return;
                float t = (time - started) / SplashDuration;
                if (t >= 1)
                {
                    Reset();
                    return;
                }
                Place(ring, x, y);
                ring.rectTransform.localScale = Vector3.one * (.17f + t * .98f) * strength;
                ring.color = new Color(.74f, .91f, 1, (.72f - .65f * t) * strength);
                for (int i = 0; i < drops.Length; i++)
                {
                    var drop = drops[i];
                    float spray = Mathf.Clamp01(t / (.50f + i * .04f));
                    float side = i - 2;
                    Place(drop, x + 17 * side * spray * strength,
                        y - (22 + 5 * (i % 3)) * 4 * spray * (1 - spray) * strength);
                    drop.color = new Color(.78f, .94f, 1, .78f * (1 - spray) * strength);
                }
            }

            public void Reset()
            {
                ring.enabled = false;
                foreach (var drop in drops)
                    drop.enabled = false;
            }
        }
    }
}
