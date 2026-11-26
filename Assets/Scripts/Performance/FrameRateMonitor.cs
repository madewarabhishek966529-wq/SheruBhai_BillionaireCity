using System.Text;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.UI;
using SheruBhai.Core;

namespace SheruBhai.Performance
{
    /// <summary>
    /// Lightweight, low-allocation FPS, frame-time, quality-tier and memory readout for Android profiling.
    /// </summary>
    public class FrameRateMonitor : MonoBehaviour
    {
        [SerializeField] private Text readoutText;
        [SerializeField] private GameObject containerRoot;
        [SerializeField, Min(0.1f)] private float updateIntervalSeconds = 0.5f;

        private readonly StringBuilder builder = new StringBuilder(128);
        private float elapsed;
        private int frames;
        private bool isVisible = true;

        public void SetTargets(Text text, GameObject root)
        {
            readoutText = text;
            containerRoot = root;
            ApplyVisibility();
        }

        private void OnEnable()
        {
            UserPreferencesService.PreferencesChanged += HandlePreferencesChanged;
            ApplyVisibility();
        }

        private void OnDisable()
        {
            UserPreferencesService.PreferencesChanged -= HandlePreferencesChanged;
        }

        private void Update()
        {
            if (!isVisible || readoutText == null) return;

            elapsed += Time.unscaledDeltaTime;
            frames++;

            if (elapsed < updateIntervalSeconds) return;

            float fps = frames / Mathf.Max(0.0001f, elapsed);
            float frameMs = (elapsed / Mathf.Max(1, frames)) * 1000f;
            float allocMb = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);
            string[] names = QualitySettings.names;
            int qIndex = QualitySettings.GetQualityLevel();
            string qualityName = (names != null && qIndex >= 0 && qIndex < names.Length) ? names[qIndex] : qIndex.ToString();

            builder.Clear();
            builder.Append(fps.ToString("F0")).Append(" FPS | ")
                   .Append(frameMs.ToString("F1")).Append(" ms | ")
                   .Append(qualityName).Append(" | ")
                   .Append(allocMb.ToString("F0")).Append(" MB");

            readoutText.text = builder.ToString();
            elapsed = 0f;
            frames = 0;
        }

        private void HandlePreferencesChanged(UserPreferencesData data)
        {
            ApplyVisibility();
        }

        private void ApplyVisibility()
        {
            isVisible = UserPreferencesService.Current.showDiagnostics;
            if (containerRoot != null)
                containerRoot.SetActive(isVisible);
            else if (readoutText != null)
                readoutText.gameObject.SetActive(isVisible);
        }
    }
}
