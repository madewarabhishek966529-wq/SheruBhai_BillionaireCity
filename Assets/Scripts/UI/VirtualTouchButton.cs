using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;
using SheruBhai.Core;
using SheruBhai.Input;

namespace SheruBhai.UI
{
    /// <summary>
    /// Touch UI button that drives an Input System button binding via OnScreenControl.
    /// </summary>
    public class VirtualTouchButton : OnScreenControl, IPointerDownHandler, IPointerUpHandler
    {
        [InputControl(layout = "Button")]
        [SerializeField] private string controlPathValue = "<SheruVirtualTouch>/interact";

        private int activePointerId = int.MinValue;

        protected override string controlPathInternal
        {
            get => controlPathValue;
            set => controlPathValue = value;
        }

        public void SetControlPath(string path)
        {
            controlPath = path;
        }

        protected override void OnEnable()
        {
            SheruVirtualTouchDevice.EnsureLayoutRegistered();
            base.OnEnable();
            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.InputResetRequested += ReleaseButton;
        }

        protected override void OnDisable()
        {
            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.InputResetRequested -= ReleaseButton;

            ReleaseButton();
            base.OnDisable();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                ReleaseButton();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue) return;
            activePointerId = eventData.pointerId;
            SendValueToControl(1.0f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            ReleaseButton();
        }

        public void ReleaseButton()
        {
            activePointerId = int.MinValue;
            SendValueToControl(0.0f);
        }
    }
}
