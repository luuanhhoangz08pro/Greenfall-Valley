using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    [Serializable]
    public struct MenuLabel
    {
        public MenuText key;
        public TMP_Text target;
    }

    [Serializable]
    public sealed class SavedJourneyPage
    {
        public TMP_Text world, character, activity, timestamp, progress, status;
        public GameObject metadata;
        public RawImage preview;
        public MenuButtonMotion play, remove;
        public SaveIndexEntryView entryTemplate;
    }

    [Serializable]
    public struct VolumeRow
    {
        public Slider control;
        public TMP_Text value;
    }

    [Serializable]
    public sealed class MenuSettingsView
    {
        public VolumeRow[] volumes;
        public MenuButtonMotion fullscreen;
        public MenuButtonMotion resolution;
        public MenuButtonMotion vsync;
        public MenuButtonMotion frameLimit;
        public MenuButtonMotion reducedMotion;
        public MenuButtonMotion quality;
        public MenuButtonMotion language;
        public MenuButtonMotion previewSound;
        public MenuButtonMotion apply;
        public MenuButtonMotion reset;
        public MenuButtonMotion back;
        public TMP_Text status;
    }

    public sealed class MenuSceneView : MonoBehaviour
    {
        public const float NavigationWidth = 420;
        public const float NavigationRowHeight = 58;
        const float NavigationTop = 514;
        const float NavigationStep = 62;

        public MenuTheme theme;
        public MenuLabel[] labels;
        public CanvasGroup main;
        public CanvasGroup newGame;
        public CanvasGroup load;
        public CanvasGroup settings;
        public CanvasGroup confirm;
        public CanvasGroup error;
        public JourneyLoadingPresentation loading;
        public MenuPrologue prologue;
        public MenuStartup startup;

        public RectTransform logo;
        public Image logoGlow;
        public MenuButtonMotion createButton;
        public MenuButtonMotion continueButton;
        public MenuButtonMotion loadButton;
        public MenuButtonMotion settingsButton;
        public MenuButtonMotion exitButton;
        public MenuButtonMotion mute;
        public TMP_Text muteTip;
        public TMP_Text continueTip;
        public TMP_Text version;
        public TMP_Text copyright;

        public TMP_InputField character;
        public TMP_InputField world;
        public TMP_Text newGameNote;
        public MenuButtonMotion createConfirm;
        public MenuButtonMotion newBack;

        public ScrollRect saves;
        public SavedJourneyPage savePage;
        public TMP_Text emptySaves;
        public MenuButtonMotion loadBack;

        public MenuSettingsView options;

        public Image confirmIllustration;
        public TMP_Text confirmTitle;
        public TMP_Text confirmBody;
        public MenuButtonMotion confirmYes;
        public MenuButtonMotion confirmNo;
        public TMP_Text errorBody;
        public MenuButtonMotion errorOkay;

        public void ArrangeNavigation()
        {
            var group = (RectTransform)createButton.transform.parent;
            float left = (MenuWidgets.StageWidth - NavigationWidth) * .5f;
            var position = new Vector2(left, -NavigationTop);
            var size = new Vector2(NavigationWidth, NavigationRowHeight + 4 * NavigationStep);
            if (group.anchoredPosition == position && group.sizeDelta == size)
                return;

            group.anchoredPosition = position;
            group.sizeDelta = size;
            PositionNavigationRow(createButton, 0);
            PositionNavigationRow(continueButton, 1);
            PositionNavigationRow(loadButton, 2);
            PositionNavigationRow(settingsButton, 3);
            PositionNavigationRow(exitButton, 4);

            if (continueTip && continueTip.transform.parent is RectTransform hint)
                hint.anchoredPosition = new Vector2(left + NavigationWidth + 16,
                    -(NavigationTop + NavigationStep + (NavigationRowHeight - hint.rect.height) * .5f));
        }

        static void PositionNavigationRow(MenuButtonMotion row, int index)
        {
            var rect = (RectTransform)row.transform;
            rect.anchoredPosition = new Vector2(0, -index * NavigationStep);
            rect.sizeDelta = new Vector2(NavigationWidth, NavigationRowHeight);
        }

        public void Localize(bool english)
        {
            foreach (var label in labels)
                label.target.text = MenuLanguage.Get(label.key, english);
        }
    }
}
