using System;
using UnityEngine;

namespace SheruBhai.Core
{
    public enum GraphicsQualityTier
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    /// <summary>
    /// Versioned serializable settings DTO for Android touch UX and quality preferences.
    /// </summary>
    [Serializable]
    public class UserPreferencesData
    {
        public int schemaVersion = 1;
        public float lookSensitivity = 1.0f;
        public bool invertY;
        public float controlScale = 1.0f;
        public float controlOpacity = 0.85f;
        public int qualityLevel = (int)GraphicsQualityTier.Medium;
        public int targetFrameRate = 30;
        public bool vibrationEnabled = true;
        public bool showDiagnostics = true;

        public void Clamp()
        {
            schemaVersion = 1;
            lookSensitivity = Mathf.Clamp(lookSensitivity, 0.2f, 3.0f);
            controlScale = Mathf.Clamp(controlScale, 0.75f, 1.4f);
            controlOpacity = Mathf.Clamp(controlOpacity, 0.3f, 1.0f);
            qualityLevel = Mathf.Clamp(qualityLevel, 0, 2);
            targetFrameRate = targetFrameRate >= 60 ? 60 : 30;
        }
    }
}
