using UnityEngine;

namespace SheruBhai.UI
{
    /// <summary>
    /// Pure helper that converts screen-space safe area rects to normalized UI anchor bounds.
    /// </summary>
    public static class SafeAreaCalculator
    {
        public static void ComputeNormalizedAnchors(
            Rect safeArea,
            int screenWidth,
            int screenHeight,
            out Vector2 anchorMin,
            out Vector2 anchorMax)
        {
            if (screenWidth <= 0 || screenHeight <= 0)
            {
                anchorMin = Vector2.zero;
                anchorMax = Vector2.one;
                return;
            }

            Vector2 min = new Vector2(safeArea.x / screenWidth, safeArea.y / screenHeight);
            Vector2 max = new Vector2((safeArea.x + safeArea.width) / screenWidth, (safeArea.y + safeArea.height) / screenHeight);

            min.x = Mathf.Clamp01(min.x);
            min.y = Mathf.Clamp01(min.y);
            max.x = Mathf.Clamp(max.x, min.x, 1f);
            max.y = Mathf.Clamp(max.y, min.y, 1f);

            anchorMin = min;
            anchorMax = max;
        }
    }
}
