using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.TextCore.LowLevel;

namespace Willowhaven.MainMenu.Editor
{
    internal sealed class MenuTextureImporter : AssetPostprocessor
    {
        internal const string ArtRoot = "Assets/_Game/Art/MainMenu";
        internal const string CursorPath = "Assets/_Game/Resources/Greenfall/WillowCursor.png";
        const string Rope = ArtRoot + "/Prologue/HempRope.png";
        const string RiverFogField = ArtRoot + "/Startup/RiverFogField.png";

        void OnPreprocessTexture()
        {
            if (assetPath == CursorPath)
            {
                var cursor = (TextureImporter)assetImporter;
                cursor.textureType = TextureImporterType.Cursor;
                cursor.textureCompression = TextureImporterCompression.Uncompressed;
                cursor.alphaIsTransparency = true;
                cursor.mipmapEnabled = false;
                cursor.isReadable = true;
                cursor.filterMode = FilterMode.Point;
                cursor.wrapMode = TextureWrapMode.Clamp;
                cursor.npotScale = TextureImporterNPOTScale.None;
                return;
            }
            if (IsMenuArt(assetPath))
                Configure((TextureImporter)assetImporter);
        }

        internal static bool IsMenuArt(string path) =>
            path.StartsWith(ArtRoot + "/", StringComparison.Ordinal) && path.EndsWith(".png", StringComparison.OrdinalIgnoreCase);

        static Vector4 Border(string path)
        {
            if (!path.StartsWith(ArtRoot + "/UI/", StringComparison.Ordinal))
                return Vector4.zero;
            string name = Path.GetFileNameWithoutExtension(path);
            if (name.StartsWith("MenuPlank", StringComparison.Ordinal) ||
                name.StartsWith("MenuPlay", StringComparison.Ordinal))
                return Vector4.zero;
            return name switch
            {
                "Logo" or "NavigationShade" or "OpenBook" or "BookBookmark" or "JourneyLetter"
                    or "SettingsBoard" or "PaperNotice" or "LatestSaveCard" or "LatestSaveEmpty"
                    or "LoadingBoard" or "LoadingFill" => Vector4.zero,
                "BookField" => new Vector4(5, 4, 5, 4),
                "BookPhotoMount" or "JournalPhotoMount" => new Vector4(14, 14, 14, 14),
                "JournalIndexSlip" => new Vector4(8, 6, 8, 6),
                "JournalScrollTrack" or "JournalScrollThumb" => new Vector4(3, 3, 3, 3),
                // Keep each sprig entirely within a fixed corner of the sliced sprite.
                "Parchment" => new Vector4(44, 28, 51, 55),
                _ => new Vector4(13, 11, 13, 11)
            };
        }

        internal static void EnsureImported()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtRoot }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!IsMenuArt(path) || AssetImporter.GetAtPath(path) is not TextureImporter importer)
                    continue;
                if (importer.textureType == TextureImporterType.Sprite && importer.textureShape == TextureImporterShape.Texture2D
                    && importer.filterMode == FilterMode.Point
                    && importer.wrapMode == Wrap(path)
                    && importer.sRGBTexture == IsColorTexture(path)
                    && importer.spriteBorder == Border(path) && importer.textureCompression == TextureImporterCompression.Uncompressed)
                    continue;
                Configure(importer);
                importer.SaveAndReimport();
            }
        }

        static void Configure(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.spriteBorder = Border(importer.assetPath);
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = Wrap(importer.assetPath);
            importer.sRGBTexture = IsColorTexture(importer.assetPath);
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.isReadable = false;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }

        static TextureWrapMode Wrap(string path) => path == Rope ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        static bool IsColorTexture(string path) => path != RiverFogField;
    }

    internal static class MenuAssetsAuthoring
    {
        internal const string Root = "Assets/_Game";
        internal const string Config = Root + "/ScriptableObjects/MainMenu";
        internal const string AudioRoot = Root + "/Audio/MainMenu";
        internal const string Art = MenuTextureImporter.ArtRoot;
        internal const string PrefabPath = Root + "/Prefabs/MainMenu/WoodenMenuButton.prefab";
        internal const string LoadingPrefabPath = Root + "/Prefabs/MainMenu/JourneyLoadingScreen.prefab";
        internal const string MixerPath = AudioRoot + "/WillowhavenMenu.mixer";

        const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        internal static void EnsureFolders()
        {
            foreach (var dir in new[] { Config, Root+"/Scenes", Root+"/Resources", Root+"/Materials/MainMenu",
                         Root+"/Prefabs/MainMenu" })
                Directory.CreateDirectory(dir);
            AssetDatabase.Refresh();
        }

        internal static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing)
                return existing;
            var created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created,path);
            return created;
        }

        internal static T Asset<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (!asset)
                throw new InvalidOperationException("Could not load " + path);
            return asset;
        }

        internal static Sprite Sprite(string key) => Asset<Sprite>(Art + "/" + key + ".png");

        internal static Material Material(string shader, string path)
        {
            var result = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (result)
                return result;
            var found = Shader.Find(shader);
            if (!found)
                throw new InvalidOperationException("Missing shader " + shader);
            result = new Material(found);
            AssetDatabase.CreateAsset(result,path);
            return result;
        }

        internal static MenuTheme Theme()
        {
            var result = LoadOrCreate<MenuTheme>(Config + "/WillowhavenTheme.asset");
            SetupTextMeshPro(null);
            result.textFont = BakeMenuFont();
            result.titleFont = result.textFont;
            SetupTextMeshPro(result.textFont);

            result.logo = Sprite("UI/Logo"); result.parchment = Sprite("UI/Parchment");
            result.frame = Sprite("UI/ModalFrame"); result.card = Sprite("UI/SaveSlotFrame");
            result.field = Sprite("UI/Field"); result.track = Sprite("UI/Track"); result.knob = Sprite("UI/Knob");
            result.wood = Sprite("UI/ButtonNormal"); result.woodHover = Sprite("UI/ButtonHover");
            result.woodDown = Sprite("UI/ButtonPressed"); result.woodFocus = Sprite("UI/ButtonSelected");
            result.disabled = Sprite("UI/ButtonDisabled"); result.gold = Sprite("UI/ButtonGold");
            result.goldHover = Sprite("UI/ButtonGoldHover"); result.goldDown = Sprite("UI/ButtonGoldDown");
            result.goldFocus = Sprite("UI/ButtonGoldSelected");
            result.danger = Sprite("UI/ButtonDanger"); result.dangerHover = Sprite("UI/ButtonDangerHover");
            result.dangerDown = Sprite("UI/ButtonDangerDown"); result.dangerFocus = Sprite("UI/ButtonDangerFocus");

            result.sprout = Sprite("Icons/Sprout"); result.play = Sprite("Icons/Continue");
            result.load = Sprite("Icons/Load"); result.settings = Sprite("Icons/Settings");
            result.exit = Sprite("Icons/Exit"); result.delete = Sprite("Icons/Delete");
            result.calendar = Sprite("Icons/Calendar"); result.location = Sprite("Icons/Location");
            result.clock = Sprite("Icons/Clock"); result.mute = Sprite("Icons/Mute");
            result.sound = Sprite("Icons/Sound"); result.check = Sprite("Icons/Check");
            result.arrow = Sprite("Icons/Arrow"); result.star = Sprite("Icons/Star");
            result.vignette = Sprite("Backgrounds/CottageVignette"); result.glow = Sprite("VFX/Glow");
            result.traveler = Sprite("Icons/Traveler");
            result.openBook = Sprite("UI/OpenBook");
            result.bookField = Sprite("UI/BookField");
            result.bookPhotoMount = Sprite("UI/BookPhotoMount");
            result.bookBookmark = Sprite("UI/BookBookmark");
            result.journalPhotoMount = Sprite("UI/JournalPhotoMount");
            result.journalIndexSlip = Sprite("UI/JournalIndexSlip");
            result.journalScrollTrack = Sprite("UI/JournalScrollTrack");
            result.journalScrollThumb = Sprite("UI/JournalScrollThumb");
            result.journeyLetter = Sprite("UI/JourneyLetter");
            result.settingsBoard = Sprite("UI/SettingsBoard");
            result.paperNotice = Sprite("UI/PaperNotice");
            SetFrontArtwork(result);
            EditorUtility.SetDirty(result);
            return result;
        }

        internal static void SetFrontArtwork(MenuTheme theme)
        {
            theme.navigation = new MenuButtonArtwork
            {
                hover = Sprite("UI/MenuTextHover"),
                pressed = Sprite("UI/MenuTextPressed"),
                selected = Sprite("UI/MenuTextSelected")
            };
            theme.playPrimary = theme.navigation;
            theme.navigationDisabled = null;
            theme.navigationText = Asset<Material>(Root + "/Materials/MainMenu/NavigationText.mat");
        }

        internal static TMP_FontAsset BakeMenuFont()
        {
            const string name = "Bitter SDF";
            string path = Art + "/Fonts/" + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing)
                return existing;

            var font = Asset<Font>(Art + "/Fonts/Bitter-Medium.ttf");
            var result = TMP_FontAsset.CreateFontAsset(font, 58, 8, GlyphRenderMode.SDFAA,
                1024, 1024, AtlasPopulationMode.Dynamic, true);
            if (!result || !result.material)
                throw new InvalidOperationException("TextMeshPro could not bake " + font.name);
            result.name = name;
            result.material.name = name + " Material";
            var glyphs = new StringBuilder(660);
            foreach (MenuText key in Enum.GetValues(typeof(MenuText)))
                glyphs.Append(MenuLanguage.Get(key,false)).Append(MenuLanguage.Get(key,true));
            for (int point = 32; point <= 126; point++)
                glyphs.Append((char)point);
            for (int point = 0x1EA0; point <= 0x1EF9; point++)
                glyphs.Append((char)point);
            glyphs.Append("ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚĂĐĨŨƠƯàáâãèéêìíòóôõùúăđĩũơư×↑↓•–”…");
            glyphs.Append("\u0300\u0301\u0302\u0303\u0306\u0309\u031B\u0323");
            string characters = new(glyphs.ToString().Distinct().ToArray());
            if (!result.TryAddCharacters(characters, out string missing, true))
                throw new InvalidOperationException("Missing Bitter glyphs: " + missing);
            KeepMenuFontFeatures(result);
            AssetDatabase.CreateAsset(result,path);
            AssetDatabase.AddObjectToAsset(result.material, result);
            for (int i = 0; i < result.atlasTextures.Length; i++)
            {
                var atlas = result.atlasTextures[i];
                atlas.name = name + " Atlas " + i;
                AssetDatabase.AddObjectToAsset(atlas, result);
            }
            EditorUtility.SetDirty(result);
            return result;
        }

        internal static void KeepMenuFontFeatures(TMP_FontAsset font)
        {
            var glyphs = new HashSet<uint>(font.glyphTable.Select(glyph => glyph.index));
            var features = font.fontFeatureTable;
            // Menu text uses built-in spacing. Keep the mark anchors for Vietnamese combining accents.
            features.glyphPairAdjustmentRecords.Clear();
            features.MarkToBaseAdjustmentRecords.RemoveAll(record =>
                !glyphs.Contains(record.baseGlyphID) || !glyphs.Contains(record.markGlyphID));
            features.MarkToMarkAdjustmentRecords.RemoveAll(record =>
                !glyphs.Contains(record.baseMarkGlyphID) || !glyphs.Contains(record.combiningMarkGlyphID));
            font.getFontFeatures = false;
            font.ReadFontAssetDefinition();
        }

        static void SetupTextMeshPro(TMP_FontAsset body)
        {
            var settings = LoadOrCreate<TMP_Settings>(Root+"/Resources/TMP Settings.asset");
            var data = new SerializedObject(settings);
            // The standard bundled TMP resource schema in uGUI 2.6.
            data.FindProperty("assetVersion").stringValue = "2";
            data.FindProperty("m_ClearDynamicDataOnBuild").boolValue = false;
            if (body)
                data.FindProperty("m_defaultFontAsset").objectReferenceValue = body;
            data.FindProperty("m_defaultStyleSheet").objectReferenceValue =
                Asset<TMP_StyleSheet>(Art + "/Fonts/Default Style Sheet.asset");
            data.FindProperty("m_leadingCharacters").objectReferenceValue =
                Asset<TextAsset>(Art + "/Fonts/LineBreaking Leading Characters.txt");
            data.FindProperty("m_followingCharacters").objectReferenceValue =
                Asset<TextAsset>(Art + "/Fonts/LineBreaking Following Characters.txt");
            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(settings);
            TMP_Settings.LoadDefaultSettings();
        }

        internal static MenuButtonMotion NavPrefab(MenuTheme theme)
        {
            var previous = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (previous)
                return previous.GetComponent<MenuButtonMotion>();
            var motion = MenuWidgets.Button("Wooden Menu Button", null, theme, "Menu", 0, 0,
                MenuSceneView.NavigationWidth, MenuSceneView.NavigationRowHeight, style: MenuButtonStyle.Navigation);
            motion.SetNavigationLayout();
            var prefab = PrefabUtility.SaveAsPrefabAsset(motion.gameObject, PrefabPath);
            UnityEngine.Object.DestroyImmediate(motion.gameObject);
            return prefab.GetComponent<MenuButtonMotion>();
        }

        internal static AudioMixer Mixer()
        {
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(assembly =>
                assembly.GetType("UnityEditor.Audio.AudioMixerController")).FirstOrDefault(candidate => candidate != null);
            if (type == null)
                throw new InvalidOperationException("The Unity AudioMixer authoring API is unavailable.");

            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath)
                ?? (AudioMixer)type.GetMethod("CreateMixerControllerAtPath", Members).Invoke(null, new object[] { MixerPath });
            var master = type.GetProperty("masterGroup", Members).GetValue(mixer);
            string[] names = { "Master", "Music", "Ambient", "SFX", "UI" };
            var exposed = type.GetProperty("exposedParameters", Members);
            var element = exposed.PropertyType.GetElementType();
            var array = Array.CreateInstance(element, names.Length);
            for (int i = 0; i < names.Length; i++)
            {
                string name = names[i];
                object group = i == 0 ? master : mixer.FindMatchingGroups("Master/" + name).FirstOrDefault();
                if (group == null)
                {
                    group = type.GetMethod("CreateNewGroup", Members).Invoke(mixer, new object[] { name, false });
                    type.GetMethod("AddChildToParent", Members).Invoke(mixer, new[] { group, master });
                }
                var volume = group.GetType().GetMethod("GetGUIDForVolume", Members).Invoke(group, null);
                object parameter = Activator.CreateInstance(element);
                element.GetField("guid", Members).SetValue(parameter, volume);
                element.GetField("name", Members).SetValue(parameter, name + "Volume");
                array.SetValue(parameter,i);
            }

            exposed.SetValue(mixer, array);
            EditorUtility.SetDirty((UnityEngine.Object)master);
            EditorUtility.SetDirty(mixer);
            AssetDatabase.SaveAssetIfDirty(mixer);
            return mixer;
        }
    }
}
