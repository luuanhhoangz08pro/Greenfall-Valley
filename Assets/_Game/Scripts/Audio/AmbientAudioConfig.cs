using System;
using UnityEngine;

namespace Willowhaven.MainMenu
{
    [Serializable]
    public struct AmbientLoop
    {
        public AudioClip clip;
        [Range(0,1)] public float gain;
    }

    [CreateAssetMenu(menuName = "Willowhaven/Menu Audio")]
    public sealed class AmbientAudioConfig : ScriptableObject
    {
        public AmbientLoop music;
        public AmbientLoop[] nature;
        public MenuSound[] cues;
        [Range(0,1)] public float uiGain = .75f;
        [Range(0,1)] public float effectsGain = .52f;
    }
}
