using UnityEngine;

namespace Willowhaven.MainMenu
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public sealed class MenuViewport : MonoBehaviour
    {
        RectTransform frame;

        void OnEnable() => Fit();
        void OnRectTransformDimensionsChange() => Fit();
        void OnTransformParentChanged() => Fit();

        void Fit()
        {
            if (!frame)
                frame = GetComponent<RectTransform>();
            if (frame.parent is not RectTransform parent || parent.rect.width <= 0 || parent.rect.height <= 0)
                return;

            float scale = Mathf.Min(parent.rect.width / MenuWidgets.StageWidth, parent.rect.height / MenuWidgets.StageHeight);
            var value = new Vector3(scale, scale, 1);
            if (frame.localScale != value)
                frame.localScale = value;
        }
    }
}
