using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;
using SheruBhai.Core;
using SheruBhai.Input;

namespace SheruBhai.UI
{
    /// <summary>
    /// Multi-touch safe virtual thumbstick that feeds Input System via OnScreenControl.
    /// </summary>
    public class VirtualJoystickPanel : OnScreenControl, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [InputControl(layout = "Stick")]
        [SerializeField] private string controlPathValue = "<SheruVirtualTouch>/move";
        [SerializeField] private RectTransform stickBackground;
        [SerializeField] private RectTransform stickHandle;
        [SerializeField, Min(20f)] private float handleRange = 75f;
        [SerializeField, Range(0f, 0.4f)] private float deadZone = 0.12f;

        private int activePointerId = int.MinValue;
        private Vector2 currentValue;

        public Vector2 CurrentValue => currentValue;

        protected override string controlPathInternal
        {
            get => controlPathValue;
            set => controlPathValue = value;
        }

        public void Configure(RectTransform background, RectTransform handle, float range = 75f)
        {
            stickBackground = background;
            stickHandle = handle;
            handleRange = Mathf.Max(20f, range);
        }

        protected override void OnEnable()
        {
            SheruVirtualTouchDevice.EnsureLayoutRegistered();
            base.OnEnable();
            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.InputResetRequested += ResetStick;
        }

        protected override void OnDisable()
        {
            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.InputResetRequested -= ResetStick;

            ResetStick();
            base.OnDisable();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                ResetStick();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue) return;
            activePointerId = eventData.pointerId;
            UpdateStick(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            UpdateStick(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            ResetStick();
        }

        public void ResetStick()
        {
            activePointerId = int.MinValue;
            currentValue = Vector2.zero;
            if (stickHandle != null)
                stickHandle.anchoredPosition = Vector2.zero;
            SendValueToControl(Vector2.zero);
        }

        private void UpdateStick(PointerEventData eventData)
        {
            if (stickBackground == null) return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                stickBackground,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPos))
            {
                return;
            }

            Vector2 clamped = Vector2.ClampMagnitude(localPos, handleRange);
            if (stickHandle != null)
                stickHandle.anchoredPosition = clamped;

            Vector2 raw = clamped / handleRange;
            float mag = raw.magnitude;
            if (mag <= deadZone)
            {
                currentValue = Vector2.zero;
            }
            else
            {
                float scaledMag = Mathf.Clamp01((mag - deadZone) / (1f - deadZone));
                currentValue = (raw / mag) * scaledMag;
            }

            SendValueToControl(currentValue);
        }
    }
}
