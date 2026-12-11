using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    internal sealed class SaveBrowser
    {
        readonly MenuSceneView view;
        readonly SaveGameService service;
        readonly List<IndexRow> rows = new();
        readonly Action<Selectable> selectionChanged;
        Texture2D selectedTexture;
        IndexRow selected;
        IReadOnlyList<SaveSlot> slots = Array.Empty<SaveSlot>();
        bool english, readFailed;

        public SaveSlot Latest { get; private set; }
        public Button SelectedButton => selected?.Button;

        public SaveBrowser(MenuSceneView view, SaveGameService service, Action<string> load, Action<SaveSlot> delete,
            Action<Selectable> selectionChanged)
        {
            this.view = view;
            this.service = service;
            this.selectionChanged = selectionChanged;
            view.savePage.play.button.onClick.AddListener(() =>
            {
                if (selected?.Slot.Status == SaveStatus.Ready)
                    load(selected.Slot.Id);
            });
            view.savePage.remove.button.onClick.AddListener(() =>
            {
                if (selected != null)
                    delete(selected.Slot);
            });
            RedrawPage();
        }

        public void Refresh(bool english)
        {
            readFailed = false;
            try { slots = service.Scan(); }
            catch (Exception error) when (SaveGameService.IsStorageError(error))
            {
                slots = Array.Empty<SaveSlot>();
                readFailed = true;
            }

            Latest = null;
            foreach (var slot in slots)
            {
                if (slot.Status != SaveStatus.Ready)
                    continue;
                Latest = slot;
                break;
            }
            view.continueButton.SetInteractable(Latest != null);
            SetLanguage(english);
        }

        public void SetLanguage(bool english)
        {
            this.english = english;
            view.continueTip.text = Latest != null ? "" : Local(MenuText.NoSave);
        }

        public void DrawList()
        {
            string previous = selected?.Slot.Id;
            ClearList();
            view.emptySaves.gameObject.SetActive(slots.Count == 0);
            view.emptySaves.text = Local(readFailed ? MenuText.SaveScanError : MenuText.NoSaves);

            const float rowHeight = 80;
            view.saves.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                Mathf.Max(view.saves.viewport.rect.height, rowHeight * slots.Count));
            for (int i = 0; i < slots.Count; i++)
                DrawEntry(slots[i], rowHeight * i);
            Canvas.ForceUpdateCanvases();
            view.saves.verticalNormalizedPosition = 1;
            var first = rows.Find(row => row.Slot.Id == previous)
                ?? rows.Find(row => row.Slot.Status == SaveStatus.Ready)
                ?? (rows.Count > 0 ? rows[0] : null);
            if (!Select(first))
                RedrawPage();
        }

        void DrawEntry(SaveSlot slot, float y)
        {
            var row = UnityEngine.Object.Instantiate(view.savePage.entryTemplate, view.saves.content, false);
            row.gameObject.name = "Save " + slot.Id;
            ((RectTransform)row.transform).anchoredPosition = new Vector2(0, -y - 2);
            row.world.text = DisplayName(slot);
            row.subtitle.text = slot.Status == SaveStatus.Ready ?
                FormatDate(slot) : Local(StatusLabel(slot.Status));
            var entry = new IndexRow(slot, row.button, row.paper, row.bookmark);
            rows.Add(entry);
            row.button.onClick.AddListener(() =>
            {
                MenuAudio.Current?.Play(MenuCue.Click);
                if (Select(entry))
                    selectionChanged(row.button);
            });
            row.gameObject.SetActive(true);
        }

        public bool SelectFocused(GameObject focus)
        {
            var entry = rows.Find(row => row.Button.gameObject == focus);
            return entry != null && Select(entry);
        }

        bool Select(IndexRow next)
        {
            if (selected == next)
                return false;
            selected?.Mark(false);
            selected = next;
            selected?.Mark(true);
            RedrawPage();
            return true;
        }

        void RedrawPage()
        {
            var page = view.savePage;
            var slot = selected?.Slot;
            bool ready = slot?.Status == SaveStatus.Ready;
            if (selectedTexture)
                UnityEngine.Object.Destroy(selectedTexture);
            selectedTexture = service.ReadPreview(slot);
            MenuWidgets.SetPhoto(page.preview, selectedTexture ? selectedTexture : view.theme.vignette.texture);
            page.preview.color = slot == null || ready ? Color.white : new Color(.68f, .61f, .52f);
            page.play.gameObject.SetActive(slot != null);
            page.remove.gameObject.SetActive(slot != null);
            page.play.SetInteractable(ready);
            page.metadata.SetActive(ready);
            page.status.gameObject.SetActive(!ready);
            page.world.text = slot != null ? DisplayName(slot) : "";
            if (!ready)
            {
                page.status.text = Local(slot != null ? StatusLabel(slot.Status) :
                    readFailed ? MenuText.SaveScanError : MenuText.StartNewHint);
                return;
            }
            var record = slot.Record;
            page.character.text = record.characterName;
            page.activity.text = Playtime(record);
            page.timestamp.text = $"{Local(MenuText.SavedAt)}  {FormatDate(slot)}";
            page.progress.text = Progress(record);
            page.progress.gameObject.SetActive(page.progress.text.Length > 0);
        }

        public void LinkPages()
        {
            if (selected == null)
                return;
            var play = view.savePage.play.button;
            var remove = view.savePage.remove.button;
            var action = play.IsInteractable() ? play : remove;
            foreach (var row in rows)
            {
                var nav = row.Button.navigation;
                nav.selectOnRight = action;
                row.Button.navigation = nav;
            }
            var playNav = play.navigation;
            playNav.selectOnLeft = selected.Button;
            playNav.selectOnRight = remove;
            play.navigation = playNav;
            var removeNav = remove.navigation;
            removeNav.selectOnLeft = play.IsInteractable() ? play : selected.Button;
            remove.navigation = removeNav;
        }

        static MenuText StatusLabel(SaveStatus status) => status switch
        {
            SaveStatus.Damaged => MenuText.Damaged,
            SaveStatus.Unsupported => MenuText.Unsupported,
            _ => MenuText.Unavailable
        };

        public string DisplayName(SaveSlot slot) =>
            SaveGameService.TryName(slot.Record?.worldName, SaveGameService.WorldLimit, out var name) ? name :
                string.Format(Local(MenuText.MissingName), slot.Id.Substring(0, 8));

        string Playtime(SaveRecord record)
        {
            var time = TimeSpan.FromSeconds(Math.Min(record.playtimeSeconds, 31536000000L));
            return $"{Local(MenuText.Played)} {(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
        }

        string Progress(SaveRecord record)
        {
            string day = record.inGameDay > 0 ? $"{Local(MenuText.Day)} {record.inGameDay}" : "";
            if (string.IsNullOrWhiteSpace(record.currentArea))
                return day;
            string area = $"{Local(MenuText.Area)} {record.currentArea}";
            return day.Length > 0 ? $"{day}  •  {area}" : area;
        }

        string FormatDate(SaveSlot slot) =>
            slot.LastPlayed.ToLocalTime().ToString("g", MenuLanguage.Culture(english));

        string Local(MenuText key) => MenuLanguage.Get(key, english);

        public void ClearList()
        {
            foreach (var row in rows)
            {
                if (!row.Button)
                    continue;
                row.Button.gameObject.SetActive(false);
                row.Button.gameObject.name += " (retired)";
                UnityEngine.Object.Destroy(row.Button.gameObject);
            }
            rows.Clear();
            selected = null;
            if (selectedTexture)
                UnityEngine.Object.Destroy(selectedTexture);
            selectedTexture = null;
        }

        sealed class IndexRow
        {
            public readonly SaveSlot Slot;
            public readonly Button Button;
            readonly Image paper, bookmark;

            public IndexRow(SaveSlot slot, Button button, Image paper, Image bookmark)
            {
                Slot = slot;
                Button = button;
                this.paper = paper;
                this.bookmark = bookmark;
            }

            public void Mark(bool value)
            {
                paper.color = new Color(1, 1, 1, value ? .91f : .27f);
                bookmark.gameObject.SetActive(value);
            }
        }
    }
}
