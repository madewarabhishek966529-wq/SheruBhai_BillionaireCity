using UnityEngine;

namespace SheruBhai.UI
{
    /// <summary>
    /// Fits a RectTransform inside the device Safe Area across notches and landscape orientation changes.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Rect lastSafeArea = Rect.zero;
        private int lastScreenWidth = -1;
        private int lastScreenHeight = -1;
        private ScreenOrientation lastOrientation = (ScreenOrientation)(-1);

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            ApplySafeArea(true);
        }

        private void Update()
        {
            ApplySafeArea(false);
        }

        public void ApplySafeArea(bool force)
        {
            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();

            Rect safe = Screen.safeArea;
            int width = Screen.width;
            int height = Screen.height;
            ScreenOrientation orientation = Screen.orientation;

            if (!force &&
                safe == lastSafeArea &&
                width == lastScreenWidth &&
                height == lastScreenHeight &&
                orientation == lastOrientation)
            {
                return;
            }

            lastSafeArea = safe;
            lastScreenWidth = width;
            lastScreenHeight = height;
            lastOrientation = orientation;

            SafeAreaCalculator.ComputeNormalizedAnchors(safe, width, height, out Vector2 min, out Vector2 max);
            rectTransform.anchorMin = min;
            rectTransform.anchorMax = max;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }
}
