using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;
using SheruBhai.Core;
using SheruBhai.Input;

namespace SheruBhai.UI
{
    /// <summary>
    /// Right-screen touch drag zone that sends per-frame look deltas without conflicting with UI buttons.
    /// </summary>
    public class CameraDragPanel : OnScreenControl, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [InputControl(layout = "Vector2")]
        [SerializeField] private string controlPathValue = "<SheruVirtualTouch>/lookDelta";

        private int activePointerId = int.MinValue;
        private Vector2 accumulatedFrameDelta;
        private bool sentNonZeroLastFrame;

        protected override string controlPathInternal
        {
            get => controlPathValue;
            set => controlPathValue = value;
        }

        protected override void OnEnable()
        {
            SheruVirtualTouchDevice.EnsureLayoutRegistered();
            base.OnEnable();
            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.InputResetRequested += ResetDrag;
        }

        protected override void OnDisable()
        {
            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.InputResetRequested -= ResetDrag;

            ResetDrag();
            base.OnDisable();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                ResetDrag();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue) return;
            activePointerId = eventData.pointerId;
            accumulatedFrameDelta = Vector2.zero;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            accumulatedFrameDelta += eventData.delta;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            ResetDrag();
        }

        private void LateUpdate()
        {
            if (accumulatedFrameDelta.sqrMagnitude > 0.0001f)
            {
                SendValueToControl(accumulatedFrameDelta);
                accumulatedFrameDelta = Vector2.zero;
                sentNonZeroLastFrame = true;
            }
            else if (sentNonZeroLastFrame)
            {
                SentDefaultValueToControl();
                sentNonZeroLastFrame = false;
            }
        }

        public void ResetDrag()
        {
            activePointerId = int.MinValue;
            accumulatedFrameDelta = Vector2.zero;
            if (sentNonZeroLastFrame)
            {
                SentDefaultValueToControl();
                sentNonZeroLastFrame = false;
            }
        }
    }
}
