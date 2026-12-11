using UnityEngine;

namespace Willowhaven.MainMenu
{
    [CreateAssetMenu(menuName = "Willowhaven/Menu Animation Settings")]
    public sealed class MainMenuAnimationConfig : ScriptableObject
    {
        [Range(.2f, 2f)] public float tempo = 1;
        [Range(0, 1f)] public float waterStrength = .77f;
        [Range(0, 1f)] public float waterfallStrength = .72f;
        [Range(0, 1f)] public float lightFlicker = .72f;
        [Range(0, 2f)] public float sway = 1;
        [Range(0, 2f)] public float drift = 1;
        [Range(0, 1f)] public float fireflyGlow = .7f;
        [Range(0, 1f)] public float skyShift = .60f;
        [Min(4)] public float shootingStarInterval = 25;
        public Sprite[] silverFish;
        public Sprite[] goldFish;
    }
}
