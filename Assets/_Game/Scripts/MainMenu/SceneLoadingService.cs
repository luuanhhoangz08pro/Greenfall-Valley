using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Willowhaven.MainMenu
{
    public sealed class SceneLoadingService : MonoBehaviour
    {
        internal const float MinDataLoadSeconds = 5f;
        internal const float MaxDataLoadSeconds = 20f;
        const float DataProgressWeight = .82f;

        public Camera menuCamera;
        public EventSystem menuEvents;
        public GameObject artwork;
        public GameObject menuCanvas;

        bool busy;

        public bool Begin(SaveRecord record, bool isNew, bool english, SaveGameService saves,
            JourneyLoadingPresentation presentation, Action<float, MenuText> report, Action failure)
        {
            if (busy)
                return false;
            busy = true;
            StartCoroutine(Load(record, isNew, english, saves, presentation, report, failure));
            return true;
        }

        IEnumerator Load(SaveRecord record, bool isNew, bool english, SaveGameService saves,
            JourneyLoadingPresentation presentation, Action<float, MenuText> report, Action failure)
        {
            Scene menu = gameObject.scene;
            report(0, MenuText.LoadingData);
            yield return null;

            if (!Application.CanStreamedLevelBeLoaded(record.currentScene))
            {
                Failure(failure);
                yield break;
            }

            var data = Resources.LoadAsync<TextAsset>("JourneyWorldData");
            float seconds = UnityEngine.Random.Range(MinDataLoadSeconds, MaxDataLoadSeconds);
            double dataStart = Time.realtimeSinceStartupAsDouble;
            // Keep the world-data stage visible for the simulated duration while reading the packaged asset.
            while (!data.isDone || Time.realtimeSinceStartupAsDouble - dataStart < seconds)
            {
                if (data.isDone && !data.asset)
                    break;
                float simulated = Mathf.Clamp01((float)((Time.realtimeSinceStartupAsDouble - dataStart) / seconds));
                float loaded = data.isDone ? 1 : data.progress;
                report(Mathf.Min(simulated, loaded) * DataProgressWeight, MenuText.LoadingData);
                yield return null;
            }

            if (data.asset is not TextAsset worldData)
            {
                Failure(failure);
                yield break;
            }

            report(DataProgressWeight, MenuText.LoadingScene);
            AsyncOperation request;
            try
            {
                request = SceneManager.LoadSceneAsync(record.currentScene, LoadSceneMode.Additive);
            }
            catch (ArgumentException) { request = null; }

            if (request == null)
            {
                Failure(failure);
                yield break;
            }

            while (!request.isDone)
            {
                report(Mathf.Lerp(DataProgressWeight, .99f, request.progress / .9f), MenuText.LoadingScene);
                yield return null;
            }
            Scene scene = SceneManager.GetSceneByPath(record.currentScene);
            JourneyPreviewArrival arrival = null;
            if (scene.IsValid() && scene.isLoaded)
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    arrival = root.GetComponentInChildren<JourneyPreviewArrival>(true);
                    if (arrival)
                        break;
                }

            bool ready = false;
            if (arrival)
            {
                try
                {
                    arrival.Initialize(record, english, saves, worldData);
                    if (SceneManager.SetActiveScene(scene))
                    {
                        if (isNew)
                            saves.CommitNew(record);
                        ready = true;
                    }
                }
                catch (Exception error) when (SaveGameService.IsStorageError(error) || error is InvalidOperationException)
                {
                    SceneManager.SetActiveScene(menu);
                }
            }

            if (!ready)
            {
                if (scene.IsValid() && scene.isLoaded)
                    yield return SceneManager.UnloadSceneAsync(scene);
                Failure(failure);
                yield break;
            }

            report(1, MenuText.LoadingReady);
            yield return presentation.PlayArrival();

            menuCamera.gameObject.SetActive(false);
            menuEvents.gameObject.SetActive(false);
            artwork.SetActive(false);
            arrival.ShowScene();
            yield return presentation.RevealWorld();
            menuCanvas.SetActive(false);
            arrival.Arrive();
            SceneManager.UnloadSceneAsync(menu);
        }

        void Failure(Action failure)
        {
            busy = false;
            failure();
        }
    }
}
