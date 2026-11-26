using System;
using UnityEngine;

namespace SheruBhai.Core
{
    /// <summary>
    /// Enforces landscape orientation, handles Android pause/backgrounding and low-memory cleanup.
    /// </summary>
    public class AppLifecycleController : MonoBehaviour
    {
        public static AppLifecycleController Instance { get; private set; }

        public bool IsMenuPaused { get; private set; }
        public bool IsAppBackgrounded { get; private set; }
        public bool IsSimulationPaused => IsMenuPaused || IsAppBackgrounded;

        public event Action InputResetRequested;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            ConfigureOrientationAndScreen();
            UserPreferencesService.Load();
            UserPreferencesService.ApplyRuntimeSettings();
        }

        private void OnEnable()
        {
            Application.lowMemory += HandleLowMemory;
        }

        private void OnDisable()
        {
            Application.lowMemory -= HandleLowMemory;
            if (Instance == this)
                Time.timeScale = 1f;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void SetMenuPaused(bool paused)
        {
            if (IsMenuPaused == paused) return;
            IsMenuPaused = paused;
            ApplyPauseState();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            IsAppBackgrounded = pauseStatus;
            if (pauseStatus)
                UserPreferencesService.Save(UserPreferencesService.Current);
            ApplyPauseState();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                InputResetRequested?.Invoke();
        }

        private void ApplyPauseState()
        {
            bool paused = IsSimulationPaused;
            Time.timeScale = paused ? 0f : 1f;
            if (paused)
                InputResetRequested?.Invoke();
            GameEvents.RaisePauseStateChanged(paused);
        }

        private void HandleLowMemory()
        {
            Resources.UnloadUnusedAssets();
            GameEvents.RaiseLowMemoryWarning();
            Debug.LogWarning("Low memory warning received; unloaded unused assets.");
        }

        private static void ConfigureOrientationAndScreen()
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
