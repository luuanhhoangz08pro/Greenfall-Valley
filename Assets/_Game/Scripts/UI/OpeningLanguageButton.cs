using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public sealed class OpeningLanguageButton : Button
    {
        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (IsInteractable())
                Select();
        }
    }
}
