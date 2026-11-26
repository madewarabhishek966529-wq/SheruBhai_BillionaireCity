using UnityEngine;
using UnityEngine.UI;
using SheruBhai.Core;

namespace SheruBhai.UI
{
    /// <summary>
    /// Landscape safe-area pause and settings screen for touch sensitivity, control layout and Android quality presets.
    /// </summary>
    public class PauseSettingsPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TouchHudController hudController;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Text sensitivityValueText;
        [SerializeField] private Slider controlScaleSlider;
        [SerializeField] private Text controlScaleValueText;
        [SerializeField] private Slider controlOpacitySlider;
        [SerializeField] private Text controlOpacityValueText;
        [SerializeField] private Toggle invertYToggle;
        [SerializeField] private Toggle diagnosticsToggle;
        [SerializeField] private Button lowQualityButton;
        [SerializeField] private Button mediumQualityButton;
        [SerializeField] private Button highQualityButton;
        [SerializeField] private Button fps30Button;
        [SerializeField] private Button fps60Button;
        [SerializeField] private Text qualityStatusText;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button resetButton;

        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        public void Configure(
            GameObject root,
            TouchHudController hud,
            Slider sensSlider,
            Text sensText,
            Slider scaleSlider,
            Text scaleText,
            Slider opacitySlider,
            Text opacityText,
            Toggle invYToggle,
            Toggle diagToggle,
            Button lowBtn,
            Button medBtn,
            Button highBtn,
            Button btn30,
            Button btn60,
            Text qStatusText,
            Button resumeBtn,
            Button resetBtn)
        {
            panelRoot = root;
            hudController = hud;
            sensitivitySlider = sensSlider;
            sensitivityValueText = sensText;
            controlScaleSlider = scaleSlider;
            controlScaleValueText = scaleText;
            controlOpacitySlider = opacitySlider;
            controlOpacityValueText = opacityText;
            invertYToggle = invYToggle;
            diagnosticsToggle = diagToggle;
            lowQualityButton = lowBtn;
            mediumQualityButton = medBtn;
            highQualityButton = highBtn;
            fps30Button = btn30;
            fps60Button = btn60;
            qualityStatusText = qStatusText;
            resumeButton = resumeBtn;
            resetButton = resetBtn;
        }

        private void Awake()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        private void OnEnable()
        {
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
            if (controlScaleSlider != null) controlScaleSlider.onValueChanged.AddListener(OnControlScaleChanged);
            if (controlOpacitySlider != null) controlOpacitySlider.onValueChanged.AddListener(OnControlOpacityChanged);
            if (invertYToggle != null) invertYToggle.onValueChanged.AddListener(OnInvertYChanged);
            if (diagnosticsToggle != null) diagnosticsToggle.onValueChanged.AddListener(OnDiagnosticsChanged);
            if (lowQualityButton != null) lowQualityButton.onClick.AddListener(() => SetQuality(0));
            if (mediumQualityButton != null) mediumQualityButton.onClick.AddListener(() => SetQuality(1));
            if (highQualityButton != null) highQualityButton.onClick.AddListener(() => SetQuality(2));
            if (fps30Button != null) fps30Button.onClick.AddListener(() => SetTargetFps(30));
            if (fps60Button != null) fps60Button.onClick.AddListener(() => SetTargetFps(60));
            if (resumeButton != null) resumeButton.onClick.AddListener(HandleResumeClicked);
            if (resetButton != null) resetButton.onClick.AddListener(HandleResetClicked);

            RefreshUiFromPreferences();
        }

        private void OnDisable()
        {
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.RemoveListener(OnSensitivityChanged);
            if (controlScaleSlider != null) controlScaleSlider.onValueChanged.RemoveListener(OnControlScaleChanged);
            if (controlOpacitySlider != null) controlOpacitySlider.onValueChanged.RemoveListener(OnControlOpacityChanged);
            if (invertYToggle != null) invertYToggle.onValueChanged.RemoveListener(OnInvertYChanged);
            if (diagnosticsToggle != null) diagnosticsToggle.onValueChanged.RemoveListener(OnDiagnosticsChanged);
            if (lowQualityButton != null) lowQualityButton.onClick.RemoveAllListeners();
            if (mediumQualityButton != null) mediumQualityButton.onClick.RemoveAllListeners();
            if (highQualityButton != null) highQualityButton.onClick.RemoveAllListeners();
            if (fps30Button != null) fps30Button.onClick.RemoveAllListeners();
            if (fps60Button != null) fps60Button.onClick.RemoveAllListeners();
            if (resumeButton != null) resumeButton.onClick.RemoveListener(HandleResumeClicked);
            if (resetButton != null) resetButton.onClick.RemoveListener(HandleResetClicked);
        }

        public void SetOpen(bool open)
        {
            if (panelRoot != null)
                panelRoot.SetActive(open);

            if (open)
                RefreshUiFromPreferences();
        }

        private void RefreshUiFromPreferences()
        {
            UserPreferencesData prefs = UserPreferencesService.Current;

            if (sensitivitySlider != null) sensitivitySlider.SetValueWithoutNotify(prefs.lookSensitivity);
            if (controlScaleSlider != null) controlScaleSlider.SetValueWithoutNotify(prefs.controlScale);
            if (controlOpacitySlider != null) controlOpacitySlider.SetValueWithoutNotify(prefs.controlOpacity);
            if (invertYToggle != null) invertYToggle.SetIsOnWithoutNotify(prefs.invertY);
            if (diagnosticsToggle != null) diagnosticsToggle.SetIsOnWithoutNotify(prefs.showDiagnostics);

            UpdateValueLabels(prefs);
        }

        private void UpdateValueLabels(UserPreferencesData prefs)
        {
            if (sensitivityValueText != null) sensitivityValueText.text = $"{prefs.lookSensitivity:F2}x";
            if (controlScaleValueText != null) controlScaleValueText.text = $"{prefs.controlScale:F2}x";
            if (controlOpacityValueText != null) controlOpacityValueText.text = $"{Mathf.RoundToInt(prefs.controlOpacity * 100f)}%";

            if (qualityStatusText != null)
            {
                string tier = ((GraphicsQualityTier)prefs.qualityLevel).ToString();
                qualityStatusText.text = $"Quality: {tier} | Target: {prefs.targetFrameRate} FPS";
            }
        }

        private void OnSensitivityChanged(float value)
        {
            UserPreferencesData prefs = UserPreferencesService.Current;
            prefs.lookSensitivity = value;
            UserPreferencesService.Save(prefs);
            UpdateValueLabels(prefs);
        }

        private void OnControlScaleChanged(float value)
        {
            UserPreferencesData prefs = UserPreferencesService.Current;
            prefs.controlScale = value;
            UserPreferencesService.Save(prefs);
            UpdateValueLabels(prefs);
        }

        private void OnControlOpacityChanged(float value)
        {
            UserPreferencesData prefs = UserPreferencesService.Current;
            prefs.controlOpacity = value;
            UserPreferencesService.Save(prefs);
            UpdateValueLabels(prefs);
        }

        private void OnInvertYChanged(bool value)
        {
            UserPreferencesData prefs = UserPreferencesService.Current;
            prefs.invertY = value;
            UserPreferencesService.Save(prefs);
        }

        private void OnDiagnosticsChanged(bool value)
        {
            UserPreferencesData prefs = UserPreferencesService.Current;
            prefs.showDiagnostics = value;
            UserPreferencesService.Save(prefs);
        }

        private void SetQuality(int level)
        {
            UserPreferencesData prefs = UserPreferencesService.Current;
            prefs.qualityLevel = level;
            UserPreferencesService.Save(prefs);
            UserPreferencesService.ApplyRuntimeSettings();
            UpdateValueLabels(prefs);
        }

        private void SetTargetFps(int fps)
        {
            UserPreferencesData prefs = UserPreferencesService.Current;
            prefs.targetFrameRate = fps;
            UserPreferencesService.Save(prefs);
            UserPreferencesService.ApplyRuntimeSettings();
            UpdateValueLabels(prefs);
        }

        private void HandleResumeClicked()
        {
            if (hudController != null)
                hudController.ClosePauseMenu();
            else
                SetOpen(false);
        }

        private void HandleResetClicked()
        {
            UserPreferencesService.ResetDefaults();
            RefreshUiFromPreferences();
        }
    }
}
