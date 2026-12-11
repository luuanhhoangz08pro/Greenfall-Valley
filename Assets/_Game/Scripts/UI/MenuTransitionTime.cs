using UnityEngine;

namespace Willowhaven.MainMenu
{
    internal static class MenuTransitionTime
    {
        // A single late frame should not skip through the animation's remaining poses.
        internal const float MaximumStep = 1f / 24f;
        internal static float Step => Mathf.Min(Time.unscaledDeltaTime, MaximumStep);
    }
}
