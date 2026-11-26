using NUnit.Framework;
using UnityEngine;
using SheruBhai.UI;

namespace SheruBhai.Tests.EditMode
{
    public class SafeAreaCalculatorTests
    {
        [Test]
        public void ComputeNormalizedAnchors_16By9Fullscreen_ReturnsFullBounds()
        {
            SafeAreaCalculator.ComputeNormalizedAnchors(new Rect(0, 0, 1920, 1080), 1920, 1080, out Vector2 min, out Vector2 max);
            Assert.That(min.x, Is.EqualTo(0f).Within(0.0001f));
            Assert.That(min.y, Is.EqualTo(0f).Within(0.0001f));
            Assert.That(max.x, Is.EqualTo(1f).Within(0.0001f));
            Assert.That(max.y, Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void ComputeNormalizedAnchors_20By9NotchedLandscape_ClampsInsetsAccurately()
        {
            SafeAreaCalculator.ComputeNormalizedAnchors(new Rect(120, 42, 2160, 1038), 2400, 1080, out Vector2 min, out Vector2 max);
            Assert.That(min.x, Is.EqualTo(0.05f).Within(0.0001f));
            Assert.That(min.y, Is.EqualTo(42f / 1080f).Within(0.0001f));
            Assert.That(max.x, Is.EqualTo(0.95f).Within(0.0001f));
            Assert.That(max.y, Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void ComputeNormalizedAnchors_InvalidDimensions_ReturnsFullFallback()
        {
            SafeAreaCalculator.ComputeNormalizedAnchors(new Rect(10, 10, 100, 100), 0, 0, out Vector2 min, out Vector2 max);
            Assert.AreEqual(Vector2.zero, min);
            Assert.AreEqual(Vector2.one, max);
        }
    }
}
