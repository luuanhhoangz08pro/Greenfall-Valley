using System;
using TMPro;
using UnityEngine;

namespace Willowhaven.MainMenu
{
    [Serializable]
    public struct MenuButtonArtwork
    {
        public Sprite normal;
        public Sprite hover;
        public Sprite pressed;
        public Sprite selected;
    }

    [CreateAssetMenu(menuName = "Willowhaven/Menu Theme")]
    public sealed class MenuTheme : ScriptableObject
    {
        public TMP_FontAsset textFont;
        public TMP_FontAsset titleFont;
        public Sprite logo;
        public Sprite parchment;
        public Sprite frame;
        public Sprite card;
        public Sprite field;
        public Sprite track;
        public Sprite knob;
        public Sprite wood;
        public Sprite woodHover;
        public Sprite woodDown;
        public Sprite woodFocus;
        public Sprite disabled;
        public Sprite gold;
        public Sprite goldHover;
        public Sprite goldDown;
        public Sprite goldFocus;
        public Sprite danger;
        public Sprite dangerHover;
        public Sprite dangerDown;
        public Sprite dangerFocus;
        public MenuButtonArtwork navigation;
        public MenuButtonArtwork playPrimary;
        public Sprite navigationDisabled;
        public Material navigationText;
        public Sprite sprout;
        public Sprite play;
        public Sprite load;
        public Sprite settings;
        public Sprite exit;
        public Sprite delete;
        public Sprite calendar;
        public Sprite location;
        public Sprite clock;
        public Sprite mute;
        public Sprite sound;
        public Sprite check;
        public Sprite arrow;
        public Sprite star;
        public Sprite vignette;
        public Sprite glow;
        public Sprite traveler;
        public Sprite openBook;
        public Sprite bookField;
        public Sprite bookPhotoMount;
        public Sprite bookBookmark;
        public Sprite journalPhotoMount;
        public Sprite journalIndexSlip;
        public Sprite journalScrollTrack;
        public Sprite journalScrollThumb;
        public Sprite journeyLetter;
        public Sprite settingsBoard;
        public Sprite paperNotice;

        public Color cream = new(1f, .94f, .83f);
        public Color goldInk = new(.98f, .77f, .43f);
        public Color muted = new(.85f, .74f, .63f);
        public Color ink = new(.24f, .125f, .087f);
        public Color dangerInk = new(1f, .64f, .55f);
    }
}
