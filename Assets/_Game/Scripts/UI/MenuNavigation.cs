using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    public enum MenuState
    {
        Booting, MainMenu, NewGame, LoadGame, Settings, ConfirmDelete, ConfirmExit,
        ConfirmDisplay, Loading, Error, Prologue
    }

    public sealed class MenuNavigation
    {
        readonly List<Selectable> focusOrder = new();
        readonly CanvasGroup[] all;
        readonly EventSystem events;

        CanvasGroup screen, overlay, leaving;
        GameObject behindFocus;
        RectTransform enteringContents;
        Vector2 restingPosition;
        Vector3 restingScale;
        bool enteringBook;
        float elapsed, duration;

        public CanvasGroup Front => overlay ? overlay : screen;
        public bool ReducedMotion { get; set; }
        public Sprite BookArtwork { private get; set; }

        public MenuNavigation(EventSystem events, params CanvasGroup[] groups)
        {
            this.events = events;
            all = groups;
            foreach (var group in all)
                Hide(group);
        }

        public void Show(CanvasGroup value, Selectable first = null, bool animate = true)
        {
            FinishPrevious();
            var old = Front;
            if (overlay && overlay != value)
                Hide(overlay);
            overlay = null;
            if (old && old != value && old == screen && animate && !ReducedMotion)
            {
                leaving = old;
                SetInput(leaving, false);
            }
            else if (screen && screen != value)
            {
                Hide(screen);
            }

            screen = value;
            ShowFront(value, first, animate);
        }

        public void OpenOverlay(CanvasGroup value, Selectable first)
        {
            FinishPrevious();
            if (overlay)
            {
                Hide(overlay);
            }
            else
            {
                behindFocus = events.currentSelectedGameObject;
                if (screen)
                    SetInput(screen, false);
            }
            overlay = value;
            ShowFront(value, first, true);
        }

        public void CloseOverlay()
        {
            FinishPrevious();
            if (!overlay)
                return;
            Hide(overlay);
            overlay = null;
            if (!screen)
                return;
            SetInput(screen, true);
            RebuildFocus(behindFocus ? behindFocus.GetComponent<Selectable>() : null);
            behindFocus = null;
        }

        public void Tick(float delta)
        {
            if (duration > 0)
            {
                elapsed += Mathf.Min(delta, MenuTransitionTime.MaximumStep);
                float fraction = Mathf.Clamp01(elapsed / duration);
                float eased = 1 - (1-fraction)*(1-fraction);
                Front.alpha = eased;
                if (enteringContents)
                {
                    enteringContents.anchoredPosition = restingPosition + new Vector2(0, -15 * (1-eased));
                    if (enteringBook)
                        enteringContents.localScale = new Vector3(restingScale.x * Mathf.Lerp(.86f, 1, eased),
                            restingScale.y, restingScale.z);
                }
                if (leaving)
                    leaving.alpha = 1 - eased;
                if (fraction == 1)
                    FinishPrevious();
            }

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame && focusOrder.Count > 0)
            {
                var selected = events.currentSelectedGameObject;
                int old = selected ? focusOrder.IndexOf(selected.GetComponent<Selectable>()) : -1;
                int step = keyboard.shiftKey.isPressed ? -1 : 1;
                Focus(focusOrder[(old + step + focusOrder.Count) % focusOrder.Count]);
            }
        }

        public void RebuildFocus(Selectable first = null)
        {
            focusOrder.Clear();
            if (!Front)
                return;
            foreach (var selectable in Front.GetComponentsInChildren<Selectable>())
            {
                if (selectable is Scrollbar || !selectable.IsInteractable())
                    continue;
                focusOrder.Add(selectable);
            }
            int count = focusOrder.Count;
            for (int i = 0; i < count; i++)
            {
                var item = focusOrder[i];
                var previous = focusOrder[(i + count - 1) % count];
                var next = focusOrder[(i + 1) % count];
                var nav = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = previous, selectOnDown = next };
                if (overlay && item is Button)
                {
                    nav.selectOnLeft = previous;
                    nav.selectOnRight = next;
                }
                item.navigation = nav;
            }

            if (!first || !focusOrder.Contains(first))
                first = count > 0 ? focusOrder[0] : null;
            Focus(first);
        }

        public void Focus(Selectable item)
        {
            events.SetSelectedGameObject(item ? item.gameObject : null);
        }

        void ShowFront(CanvasGroup value, Selectable first, bool animate)
        {
            value.gameObject.SetActive(true);
            SetInput(value, true);
            duration = animate && !ReducedMotion ? .22f : 0;
            elapsed = 0;
            value.alpha = duration > 0 ? 0 : 1;
            enteringContents = value.transform.Find("Contents") as RectTransform;
            if (enteringContents)
            {
                restingPosition = enteringContents.anchoredPosition;
                restingScale = enteringContents.localScale;
                enteringBook = enteringContents.TryGetComponent<Image>(out var artwork) &&
                    BookArtwork && artwork.sprite == BookArtwork;
            }
            RebuildFocus(first);
        }

        void FinishPrevious()
        {
            if (leaving)
                Hide(leaving);
            if (enteringContents)
            {
                enteringContents.anchoredPosition = restingPosition;
                enteringContents.localScale = restingScale;
            }
            if (Front)
                Front.alpha = 1;
            enteringContents = null;
            enteringBook = false;
            leaving = null;
            duration = 0;
        }

        static void SetInput(CanvasGroup group, bool active)
        {
            group.interactable = active;
            group.blocksRaycasts = active;
            if (group.gameObject.activeInHierarchy)
                foreach (var button in group.GetComponentsInChildren<MenuButtonMotion>())
                    button.Refresh();
        }

        static void Hide(CanvasGroup group)
        {
            SetInput(group, false);
            group.gameObject.SetActive(false);
        }
    }
}
