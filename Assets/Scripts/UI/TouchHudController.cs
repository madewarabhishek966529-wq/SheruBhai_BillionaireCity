using UnityEngine;
using UnityEngine.UI;
using SheruBhai.Core;
using SheruBhai.Input;
using SheruBhai.Interaction;

namespace SheruBhai.UI
{
    /// <summary>
    /// Coordinates touch HUD scale/opacity, context action visibility, notifications and pause menu transitions.
    /// </summary>
    public class TouchHudController : MonoBehaviour
    {
        [SerializeField] private GameInputRouter inputRouter;
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private PauseSettingsPanel pauseSettingsPanel;
        [SerializeField] private CanvasGroup controlsCanvasGroup;
        [SerializeField] private RectTransform leftControlsRoot;
        [SerializeField] private RectTransform rightControlsRoot;
        [SerializeField] private GameObject contextButtonRoot;
        [SerializeField] private Text contextButtonLabel;
        [SerializeField] private GameObject notificationBanner;
        [SerializeField] private Text notificationLabel;
        [SerializeField] private Button pauseButton;
        [SerializeField, Min(1f)] private float notificationDuration = 3f;

        private float notificationTimer;

        public void Configure(
            GameInputRouter router,
            PlayerInteractor interactor,
            PauseSettingsPanel settingsPanel,
            CanvasGroup hudCanvasGroup,
            RectTransform leftRoot,
            RectTransform rightRoot,
            GameObject contextRoot,
            Text contextText,
            GameObject bannerObj,
            Text bannerText,
            Button pauseBtn)
        {
            inputRouter = router;
            playerInteractor = interactor;
            pauseSettingsPanel = settingsPanel;
            controlsCanvasGroup = hudCanvasGroup;
            leftControlsRoot = leftRoot;
            rightControlsRoot = rightRoot;
            contextButtonRoot = contextRoot;
            contextButtonLabel = contextText;
            notificationBanner = bannerObj;
            notificationLabel = bannerText;
            pauseButton = pauseBtn;
        }

        private void OnEnable()
        {
            if (playerInteractor != null)
                playerInteractor.CurrentTargetChanged += HandleTargetChanged;

            if (inputRouter != null)
                inputRouter.PauseTogglePressed += TogglePauseMenu;

            if (pauseButton != null)
                pauseButton.onClick.AddListener(OpenPauseMenu);

            GameEvents.NotificationRequested += HandleNotification;
            UserPreferencesService.PreferencesChanged += HandlePreferencesChanged;

            ApplyPreferences(UserPreferencesService.Current);
            HandleTargetChanged(playerInteractor != null ? playerInteractor.CurrentTarget : null);

            if (notificationBanner != null)
                notificationBanner.SetActive(false);
        }

        private void OnDisable()
        {
            if (playerInteractor != null)
                playerInteractor.CurrentTargetChanged -= HandleTargetChanged;

            if (inputRouter != null)
                inputRouter.PauseTogglePressed -= TogglePauseMenu;

            if (pauseButton != null)
                pauseButton.onClick.RemoveListener(OpenPauseMenu);

            GameEvents.NotificationRequested -= HandleNotification;
            UserPreferencesService.PreferencesChanged -= HandlePreferencesChanged;
        }

        private void Update()
        {
            if (notificationTimer > 0f)
            {
                notificationTimer -= Time.unscaledDeltaTime;
                if (notificationTimer <= 0f && notificationBanner != null)
                    notificationBanner.SetActive(false);
            }
        }

        public void OpenPauseMenu()
        {
            SetPauseMenuOpen(true);
        }

        public void ClosePauseMenu()
        {
            SetPauseMenuOpen(false);
        }

        public void TogglePauseMenu()
        {
            bool currentlyOpen = pauseSettingsPanel != null && pauseSettingsPanel.IsOpen;
            SetPauseMenuOpen(!currentlyOpen);
        }

        private void SetPauseMenuOpen(bool open)
        {
            if (pauseSettingsPanel != null)
                pauseSettingsPanel.SetOpen(open);

            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.SetMenuPaused(open);

            if (inputRouter != null)
                inputRouter.SetMode(open ? InputMode.Menu : InputMode.OnFoot);
        }

        private void HandleTargetChanged(IInteractable target)
        {
            bool hasTarget = target != null;
            if (contextButtonRoot != null)
                contextButtonRoot.SetActive(hasTarget);

            if (hasTarget && contextButtonLabel != null)
                contextButtonLabel.text = target.InteractionPrompt;
        }

        private void HandleNotification(string message)
        {
            if (notificationBanner == null || notificationLabel == null) return;
            notificationLabel.text = message;
            notificationBanner.SetActive(true);
            notificationTimer = notificationDuration;
        }

        private void HandlePreferencesChanged(UserPreferencesData prefs)
        {
            ApplyPreferences(prefs);
        }

        private void ApplyPreferences(UserPreferencesData prefs)
        {
            if (prefs == null) return;

            if (controlsCanvasGroup != null)
                controlsCanvasGroup.alpha = prefs.controlOpacity;

            Vector3 scale = Vector3.one * prefs.controlScale;
            if (leftControlsRoot != null)
                leftControlsRoot.localScale = scale;
            if (rightControlsRoot != null)
                rightControlsRoot.localScale = scale;
        }
    }
}
