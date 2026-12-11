using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using static Willowhaven.MainMenu.MenuWidgets;

namespace Willowhaven.MainMenu.Editor
{
    internal sealed class MenuLayoutAuthoring
    {
        readonly MenuSceneView view;
        readonly MenuTheme theme;
        readonly MenuButtonMotion navPrefab;
        readonly List<MenuLabel> labels = new();

        internal MenuLayoutAuthoring(MenuSceneView view, MenuTheme theme, MenuButtonMotion navPrefab)
        {
            this.view = view;
            this.theme = theme;
            this.navPrefab = navPrefab;
        }

        internal void Build(Transform stage)
        {
            BuildMain(stage);
            MenuPanelAuthoring.Build(view, stage);
            view.prologue = MenuPrologueAuthoring.Instantiate(stage, theme);
            view.startup = MenuStartupAuthoring.Instantiate(stage, theme);
        }

        internal void BuildMain(Transform stage)
        {
            view.theme = theme;
            view.main = Rect("MainMenuPanel", stage, 0, 0, StageWidth, StageHeight).gameObject.AddComponent<CanvasGroup>();
            var contents = Rect("Contents", view.main.transform, 0, 0, 1920, 1080);
            var logo = Image("Logo", contents, theme.logo, 510, 12, 900, 284);
            logo.preserveAspect = true;
            view.logo = logo.rectTransform;
            view.logoGlow = Image("Logo lantern glow", contents, theme.glow, 883, 26, 154, 121);
            view.logoGlow.color = new Color(1f, .63f, .24f, .22f);
            var buttons = Rect("NavigationButtons", contents, 0, 0, MenuSceneView.NavigationWidth,
                MenuSceneView.NavigationRowHeight);
            view.createButton = LocalButton("New Game", buttons, MenuText.New, 0, 0,
                MenuSceneView.NavigationWidth, MenuSceneView.NavigationRowHeight, style: MenuButtonStyle.PlayPrimary);
            view.createButton.SetNavigationLayout();
            view.continueButton = Nav("Continue", buttons, MenuText.Continue);
            view.loadButton = Nav("Load Game", buttons, MenuText.Load);
            view.settingsButton = Nav("Settings", buttons, MenuText.Settings);
            view.exitButton = Nav("Quit", buttons, MenuText.Exit);
            view.continueButton.SetInteractable(false);
            view.continueTip = AddHint(contents, view.continueButton, 0, 0, 245, true);
            view.continueTip.text = MenuLanguage.Get(MenuText.NoSave, false);
            view.ArrangeNavigation();

            view.version = Text("VersionText", contents, theme, $"v{Application.version}", 102, 1010, 140, 37, 18,
                theme.cream);
            Outline(view.version, new Color32(36,25,31,240));
            view.copyright = Text("Copyright", contents, theme, "", 230, 1010, 650, 37, 17, theme.muted);
            view.mute = Button("Quick Mute", contents, theme, "", 1708, 969, 108, 88, theme.sound, fontSize:18);
            var soundIcon = view.mute.icon.rectTransform;
            soundIcon.anchorMin = soundIcon.anchorMax = soundIcon.pivot = new Vector2(.5f, .5f);
            soundIcon.anchoredPosition = new Vector2(0, 4);
            soundIcon.sizeDelta = new Vector2(66, 60);
            view.muteTip = AddHint(contents, view.mute, 1464, 992, 232, false);
            view.muteTip.fontSize = 20;
            view.labels = labels.ToArray();
        }

        MenuButtonMotion Nav(string name, Transform parent, MenuText key)
        {
            if (!navPrefab)
            {
                var fallback = LocalButton(name, parent, key, 0, 0, MenuSceneView.NavigationWidth,
                    MenuSceneView.NavigationRowHeight, style: MenuButtonStyle.Navigation);
                fallback.SetNavigationLayout();
                return fallback;
            }
            var control = (GameObject)PrefabUtility.InstantiatePrefab(navPrefab.gameObject, parent);
            control.name = name;
            var button = control.GetComponent<MenuButtonMotion>();
            button.style = MenuButtonStyle.Navigation;
            button.caption.text = MenuLanguage.Get(key, false);
            button.SetNavigationLayout();
            labels.Add(new MenuLabel { key = key, target = button.caption });
            return button;
        }

        TMP_Text AddHint(Transform parent, MenuButtonMotion target, float x, float y, float width, bool onlyDisabled)
        {
            var tip = Image("Tooltip", parent, theme.field, x, y, width, 42, true);
            var caption = Text("Text", tip.transform, theme, "", 8, 0, width-16, 42, 17.5f, theme.cream,
                TextAlignmentOptions.Center);
            var hint = target.gameObject.AddComponent<MenuHint>();
            hint.caption = caption;
            hint.button = target.button;
            hint.onlyWhenDisabled = onlyDisabled;
            tip.gameObject.SetActive(false);
            return caption;
        }

        MenuButtonMotion LocalButton(string name, Transform parent, MenuText key, float x, float y, float w,
            float h, Sprite icon = null, MenuButtonStyle style = MenuButtonStyle.Wood, float fontSize = 24)
        {
            var control = Button(name, parent, theme, "", x, y, w, h, icon, style, fontSize);
            Localize(key, control.caption);
            return control;
        }

        void Localize(MenuText key, TMP_Text target)
        {
            target.text = MenuLanguage.Get(key, false);
            labels.Add(new MenuLabel { key = key, target = target });
        }
    }
}
