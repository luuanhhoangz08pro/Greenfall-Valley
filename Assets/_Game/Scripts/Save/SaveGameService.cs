using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Willowhaven.MainMenu
{
    [Serializable]
    public sealed class SaveRecord
    {
        public string saveId;
        public int saveVersion;
        public string worldName;
        public string characterName;
        public string createdAtUtc;
        public string lastPlayedAtUtc;
        public long playtimeSeconds;
        public string currentScene;
        public int inGameDay;
        public string currentArea;
        public string previewImagePath;
    }

    public enum SaveStatus { Ready, Damaged, Unsupported, Unavailable }

    public sealed class SaveSlot
    {
        public string Id { get; }
        public SaveStatus Status { get; }
        public SaveRecord Record { get; }
        public DateTimeOffset LastPlayed { get; }

        internal SaveSlot(string id, SaveStatus status, SaveRecord record, DateTimeOffset lastPlayed)
        {
            Id = id;
            Status = status;
            Record = record;
            LastPlayed = lastPlayed;
        }
    }

    public static class MenuPaths
    {
        public const string MainMenu = "Assets/_Game/Scenes/MainMenu.unity";
        public const string JourneyPreview = "Assets/_Game/Scenes/MenuJourneyPreview.unity";
#if UNITY_EDITOR
        internal static string VerificationDataRoot { get; set; }
        public static string DataRoot => VerificationDataRoot ?? Path.Combine(Application.persistentDataPath, "Willowhaven");
#else
        public static string DataRoot => Path.Combine(Application.persistentDataPath, "Willowhaven");
#endif
    }

    public sealed class SaveGameService
    {
        public const int CurrentVersion = 1;
        public const int CharacterLimit = 24;
        public const int WorldLimit = 32;
        const string Metadata = "save.json";
        const string Preview = "preview.png";
        const long RecordSizeLimit = 64 * 1024;
        const long PreviewSizeLimit = 4 * 1024 * 1024;

        readonly string root;
        readonly Func<string, bool> supportsScene;

        public SaveGameService(string root, Func<string, bool> supportsScene = null)
        {
            this.root = Path.GetFullPath(root);
            this.supportsScene = supportsScene ?? (scene => scene == MenuPaths.JourneyPreview);
        }

        public static bool TryName(string value, int limit, out string name)
        {
            name = (value ?? string.Empty).Trim();
            if (name.Length == 0 || name.Length > limit * 16)
                return false;

            try
            {
                name = name.Normalize(NormalizationForm.FormC);
                int characters = new StringInfo(name).LengthInTextElements;
                if (characters == 0 || characters > limit)
                    return false;
                foreach (char letter in name)
                    if (char.IsControl(letter) || char.GetUnicodeCategory(letter) == UnicodeCategory.Format)
                        return false;
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        public SaveRecord Prepare(string character, string world, string scene)
        {
            if (!TryName(character, CharacterLimit, out var player) || !TryName(world, WorldLimit, out var name))
                throw new ArgumentException("Invalid character or world name.");
            if (!supportsScene(scene))
                throw new ArgumentException("The requested scene is unsupported.", nameof(scene));

            var now = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
            return new SaveRecord
            {
                saveId = Guid.NewGuid().ToString("N"), saveVersion = CurrentVersion,
                characterName = player, worldName = name, currentScene = scene,
                createdAtUtc = now, lastPlayedAtUtc = now
            };
        }

        public void CommitNew(SaveRecord record)
        {
            if (!IsValid(record, record?.saveId, out _, out _))
                throw new InvalidDataException("Invalid save metadata.");

            var folder = SlotPath(record.saveId);
            Directory.CreateDirectory(root);
            if (Directory.Exists(folder) || File.Exists(folder))
                throw new IOException("This save ID is already in use.");

            AtomicFile.WriteText(Path.Combine(folder, Metadata), JsonUtility.ToJson(record, true), false);
        }

        public IReadOnlyList<SaveSlot> Scan()
        {
            var slots = new List<SaveSlot>();
            if (!Directory.Exists(root))
                return slots;

            foreach (var folder in Directory.EnumerateDirectories(root))
            {
                var id = Path.GetFileName(folder);
                if (IsCanonicalId(id))
                    slots.Add(Read(id));
            }

            slots.Sort((a, b) =>
            {
                int result = b.LastPlayed.CompareTo(a.LastPlayed);
                return result == 0 ? string.CompareOrdinal(a.Id, b.Id) : result;
            });
            return slots;
        }

        public SaveSlot Read(string id)
        {
            if (!IsCanonicalId(id))
                return new SaveSlot(id, SaveStatus.Damaged, null, DateTimeOffset.MinValue);

            var folder = SlotPath(id);
            DateTimeOffset modified = DateTimeOffset.MinValue;
            try
            {
                var directory = new DirectoryInfo(folder);
                if (!directory.Exists || IsLink(directory))
                    return new SaveSlot(id, SaveStatus.Unavailable, null, modified);

                modified = directory.LastWriteTimeUtc;
                var metadata = new FileInfo(Path.Combine(folder, Metadata));
                if (!metadata.Exists || IsLink(metadata) || metadata.Length == 0 || metadata.Length > RecordSizeLimit)
                    return new SaveSlot(id, SaveStatus.Damaged, null, modified);

                var record = JsonUtility.FromJson<SaveRecord>(File.ReadAllText(metadata.FullName,
                    new UTF8Encoding(false, true)));
                if (record == null || record.saveId != id || record.saveVersion <= 0)
                    return new SaveSlot(id, SaveStatus.Damaged, null, modified);

                if (record.saveVersion != CurrentVersion)
                    return new SaveSlot(id, SaveStatus.Unsupported, record,
                        ParseTime(record.lastPlayedAtUtc, out var played) ? played : modified);

                if (!IsValid(record, id, out _, out var lastPlayed))
                    return new SaveSlot(id, SaveStatus.Damaged, record, modified);

                return new SaveSlot(id, supportsScene(record.currentScene) ? SaveStatus.Ready : SaveStatus.Unsupported,
                    record, lastPlayed);
            }
            catch (ArgumentException)
            {
                return new SaveSlot(id, SaveStatus.Damaged, null, modified);
            }
            catch (Exception error) when (IsStorageError(error))
            {
                return new SaveSlot(id, SaveStatus.Unavailable, null, modified);
            }
        }

        public void RecordVisit(string id, long elapsedSeconds)
        {
            var slot = Read(id);
            if (slot.Status != SaveStatus.Ready)
                throw new IOException("The selected save is unavailable.");

            var record = slot.Record;
            long seconds = Math.Max(0, elapsedSeconds);
            record.playtimeSeconds = seconds > long.MaxValue - record.playtimeSeconds
                ? long.MaxValue : record.playtimeSeconds + seconds;
            record.lastPlayedAtUtc = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
            AtomicFile.WriteText(Path.Combine(SlotPath(id), Metadata), JsonUtility.ToJson(record, true), true);
        }

        public void Delete(string id)
        {
            var folder = new DirectoryInfo(SlotPath(id));
            if (!folder.Exists)
                throw new DirectoryNotFoundException();
            if (IsLink(folder))
                throw new IOException("A save slot cannot be a filesystem link.");

            var retired = Path.Combine(root, ".deleted-" + id + "-" + Guid.NewGuid().ToString("N"));
            Directory.Move(folder.FullName, retired);
            try { Directory.Delete(retired, true); }
            catch (Exception error) when (IsStorageError(error))
            {
                // The slot was removed atomically. A locked file may delay reclaiming its disk space.
            }
        }

        public Texture2D ReadPreview(SaveSlot slot)
        {
            if (slot?.Status != SaveStatus.Ready || slot.Record.previewImagePath != Preview)
                return null;

            Texture2D texture = null;
            try
            {
                var folder = new DirectoryInfo(SlotPath(slot.Id));
                var file = new FileInfo(Path.Combine(folder.FullName, Preview));
                if (IsLink(folder) || !file.Exists || IsLink(file) || file.Length is < 24 or > PreviewSizeLimit)
                    return null;
                byte[] bytes = File.ReadAllBytes(file.FullName);
                if (bytes.Length < 24 || bytes[0] != 137 || bytes[1] != 80 || bytes[2] != 78 || bytes[3] != 71
                    || PngDimension(bytes, 16) is < 1 or > 2048 || PngDimension(bytes, 20) is < 1 or > 2048)
                    return null;

                texture = new Texture2D(2, 2) { filterMode = FilterMode.Point };
                if (texture.LoadImage(bytes, true))
                    return texture;
            }
            catch (Exception error) when (IsStorageError(error) || error is ArgumentException) { }
            if (texture)
                UnityEngine.Object.Destroy(texture);
            return null;
        }

        static int PngDimension(byte[] value, int offset) =>
            (value[offset] << 24) | (value[offset + 1] << 16) | (value[offset + 2] << 8) | value[offset + 3];

        string SlotPath(string id)
        {
            if (!IsCanonicalId(id))
                throw new ArgumentException("Invalid save ID.", nameof(id));
            return Path.Combine(root, id);
        }

        static bool IsValid(SaveRecord record, string id, out DateTimeOffset created, out DateTimeOffset played)
        {
            created = played = DateTimeOffset.MinValue;
            return record != null && IsCanonicalId(id) && record.saveId == id
                && record.saveVersion == CurrentVersion && record.playtimeSeconds >= 0 && record.inGameDay >= 0
                && TryName(record.characterName, CharacterLimit, out _) && TryName(record.worldName, WorldLimit, out _)
                && !string.IsNullOrWhiteSpace(record.currentScene)
                && ParseTime(record.createdAtUtc, out created) && ParseTime(record.lastPlayedAtUtc, out played);
        }

        static bool IsCanonicalId(string id) => Guid.TryParseExact(id, "N", out var guid)
            && guid != Guid.Empty && guid.ToString("N") == id;

        static bool ParseTime(string value, out DateTimeOffset timestamp) =>
            DateTimeOffset.TryParseExact(value, "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out timestamp)
            && timestamp.Offset == TimeSpan.Zero;

        static bool IsLink(FileSystemInfo item) => (item.Attributes & FileAttributes.ReparsePoint) != 0;

        public static bool IsStorageError(Exception error) =>
            error is IOException || error is UnauthorizedAccessException || error is System.Security.SecurityException;
    }
}
