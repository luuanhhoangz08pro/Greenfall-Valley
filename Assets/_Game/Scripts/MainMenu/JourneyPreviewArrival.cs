using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Willowhaven.MainMenu
{
    public sealed class JourneyPreviewArrival : MonoBehaviour
    {
        public Camera previewCamera;
        public EventSystem previewEvents;
        public GameObject previewCanvas;
        public TMP_Text world;
        public TMP_Text character;
        public TMP_Text status;
        public MenuLabel[] labels;
        public MenuButtonMotion back;

        SaveGameService saves;
        SaveRecord record;
        double startedAt;
        bool ready, returning, english;

        public TextAsset WorldData { get; private set; }

        public void Initialize(SaveRecord data, bool english, SaveGameService saveService, TextAsset worldData)
        {
            if (!previewCamera || !previewEvents || !previewCanvas || !world || !character || !status || !back || !worldData)
                throw new InvalidOperationException("The journey preview is missing scene references.");

            record = data;
            WorldData = worldData;
            saves = saveService;
            this.english = english;
            world.text = data.worldName;
            character.text = data.characterName;
            foreach (var label in labels)
                label.target.text = MenuLanguage.Get(label.key, english);
        }

        internal void ShowScene()
        {
            previewCamera.gameObject.SetActive(true);
            previewCanvas.SetActive(true);
        }

        public void Arrive()
        {
            ShowScene();
            previewEvents.gameObject.SetActive(true);
            back.button.onClick.AddListener(Return);
            previewEvents.SetSelectedGameObject(back.gameObject);
            ready = true;
            startedAt = Time.realtimeSinceStartupAsDouble;
        }

        void Update()
        {
            if (ready && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                Return();
        }

        void Return()
        {
            if (!ready || returning)
                return;

            returning = true;
            back.SetInteractable(false);
            try
            {
                SaveVisit();
                if (Application.CanStreamedLevelBeLoaded(MenuPaths.MainMenu))
                {
                    var load = SceneManager.LoadSceneAsync(MenuPaths.MainMenu, LoadSceneMode.Single);
                    if (load != null)
                        return;
                }
                status.text = MenuLanguage.Get(MenuText.SaveLoadError, english);
            }
            catch (Exception error) when (SaveGameService.IsStorageError(error))
            {
                status.text = MenuLanguage.Get(MenuText.PreviewWriteError, english);
            }
            returning = false;
            back.SetInteractable(true);
            previewEvents.SetSelectedGameObject(back.gameObject);
        }

        void SaveVisit()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            saves.RecordVisit(record.saveId, (long)(now - startedAt));
            startedAt = now;
        }

        void OnApplicationQuit()
        {
            if (!ready || returning)
                return;
            try { SaveVisit(); }
            catch (Exception error) when (SaveGameService.IsStorageError(error)) { }
        }
    }
}
