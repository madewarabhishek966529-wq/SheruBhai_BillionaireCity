using System;
using System.IO;
using UnityEngine;

namespace SheruBhai.Core
{
    /// <summary>
    /// Atomic local persistence and runtime application of quality and touch preferences.
    /// </summary>
    public static class UserPreferencesService
    {
        private const string FileName = "sheru-prefs.json";
        private static UserPreferencesData cached;
        private static string customBaseDirectory;

        public static event Action<UserPreferencesData> PreferencesChanged;

        public static UserPreferencesData Current
        {
            get
            {
                if (cached == null)
                    Load();
                return cached;
            }
        }

        private static string BaseDirectory =>
            string.IsNullOrEmpty(customBaseDirectory) ? Application.persistentDataPath : customBaseDirectory;

        private static string PrefsPath => Path.Combine(BaseDirectory, FileName);
        private static string BackupPath => PrefsPath + ".bak";

        /// <summary>
        /// Overrides storage directory for isolated unit testing.
        /// </summary>
        public static void SetStorageDirectoryForTests(string directoryPath)
        {
            customBaseDirectory = directoryPath;
            cached = null;
        }

        public static UserPreferencesData Load()
        {
            UserPreferencesData loaded = TryRead(PrefsPath) ?? TryRead(BackupPath) ?? new UserPreferencesData();
            loaded.Clamp();
            cached = loaded;
            return cached;
        }

        public static bool Save(UserPreferencesData data)
        {
            if (data == null) return false;
            data.Clamp();
            cached = data;

            try
            {
                string dir = BaseDirectory;
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonUtility.ToJson(data, true);
                string tempPath = PrefsPath + ".tmp";
                File.WriteAllText(tempPath, json);

                if (File.Exists(PrefsPath))
                    File.Copy(PrefsPath, BackupPath, true);

                if (File.Exists(PrefsPath))
                    File.Delete(PrefsPath);

                File.Move(tempPath, PrefsPath);
                PreferencesChanged?.Invoke(cached);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save user preferences: {ex.Message}");
                return false;
            }
        }

        public static void ApplyRuntimeSettings()
        {
            UserPreferencesData prefs = Current;
            if (QualitySettings.names != null && QualitySettings.names.Length > 0)
            {
                int targetQuality = Mathf.Clamp(prefs.qualityLevel, 0, QualitySettings.names.Length - 1);
                if (QualitySettings.GetQualityLevel() != targetQuality)
                    QualitySettings.SetQualityLevel(targetQuality, true);
                GameEvents.RaiseQualityLevelChanged(targetQuality);
            }

            Application.targetFrameRate = prefs.targetFrameRate;
            PreferencesChanged?.Invoke(prefs);
        }

        public static void ResetDefaults()
        {
            Save(new UserPreferencesData());
            ApplyRuntimeSettings();
        }

        private static UserPreferencesData TryRead(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string raw = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(raw)) return null;
                return JsonUtility.FromJson<UserPreferencesData>(raw);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to parse preferences at {path}: {ex.Message}");
                return null;
            }
        }
    }
}
