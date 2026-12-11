using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public sealed class MenuHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        public TMP_Text caption;
        public Button button;
        public bool onlyWhenDisabled;

        void OnDisable() => Hide();
        public void OnPointerEnter(PointerEventData data) => Show();
        public void OnPointerExit(PointerEventData data) => Hide();
        public void OnSelect(BaseEventData data) => Show();
        public void OnDeselect(BaseEventData data) => Hide();

        void Show()
        {
            if (caption && (!onlyWhenDisabled || !button.IsInteractable()) && !string.IsNullOrEmpty(caption.text))
                caption.transform.parent.gameObject.SetActive(true);
        }

        void Hide()
        {
            if (caption)
                caption.transform.parent.gameObject.SetActive(false);
        }
    }
}
