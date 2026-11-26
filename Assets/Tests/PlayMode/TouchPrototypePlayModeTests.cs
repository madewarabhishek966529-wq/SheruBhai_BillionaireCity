using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine.UI;
using SheruBhai.Core;
using SheruBhai.Input;
using SheruBhai.Interaction;
using SheruBhai.Player;
using SheruBhai.UI;

namespace SheruBhai.Tests.PlayMode
{
    public class TouchPrototypePlayModeTests : InputTestFixture
    {
        private GameObject root;
        private SheruVirtualTouchDevice touchDevice;
        private GameInputRouter inputRouter;
        private ThirdPersonMotor motor;
        private ThirdPersonCameraRig cameraRig;
        private PlayerInteractor interactor;
        private GameObject playerGo;
        private GameObject cameraGo;
        private GameObject groundGo;

        public override void Setup()
        {
            base.Setup();
            SheruVirtualTouchDevice.EnsureLayoutRegistered();
            touchDevice = InputSystem.AddDevice<SheruVirtualTouchDevice>();

            root = new GameObject("TestHarness");

            groundGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            groundGo.transform.position = new Vector3(0f, -0.5f, 0f);
            groundGo.transform.localScale = new Vector3(40f, 1f, 40f);

            inputRouter = root.AddComponent<GameInputRouter>();

            cameraGo = new GameObject("TestCamera");
            cameraGo.AddComponent<Camera>();
            cameraRig = cameraGo.AddComponent<ThirdPersonCameraRig>();

            playerGo = new GameObject("TestPlayer");
            playerGo.transform.position = new Vector3(0f, 0.1f, 0f);
            var cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            motor = playerGo.AddComponent<ThirdPersonMotor>();
            motor.Configure(inputRouter, cameraGo.transform);

            interactor = playerGo.AddComponent<PlayerInteractor>();
            interactor.Configure(inputRouter, cameraGo.transform, ~0);

            cameraRig.Configure(playerGo.transform, inputRouter, 0);
        }

        public override void TearDown()
        {
            if (root != null) Object.Destroy(root);
            if (playerGo != null) Object.Destroy(playerGo);
            if (cameraGo != null) Object.Destroy(cameraGo);
            if (groundGo != null) Object.Destroy(groundGo);
            UserPreferencesService.SetStorageDirectoryForTests(null);
            base.TearDown();
        }

        [UnityTest]
        public IEnumerator VirtualStickDiagonalMove_MovesPlayerAndRecentersCleanly()
        {
            yield return null;
            Vector3 startPos = playerGo.transform.position;

            Set(touchDevice.move, new Vector2(0.7f, 0.7f));
            for (int i = 0; i < 10; i++)
                yield return null;

            Vector3 movedPos = playerGo.transform.position;
            Assert.Greater(movedPos.x - startPos.x, 0.1f);
            Assert.Greater(movedPos.z - startPos.z, 0.1f);

            Set(touchDevice.move, Vector2.zero);
            for (int i = 0; i < 15; i++)
                yield return null;

            Assert.That(motor.CurrentHorizontalSpeed, Is.LessThan(0.05f));
        }

        [UnityTest]
        public IEnumerator CameraDragDelta_OrbitsCameraWithoutStickClamping()
        {
            yield return null;
            float startYaw = cameraRig.Yaw;
            float startPitch = cameraRig.Pitch;

            Set(touchDevice.lookDelta, new Vector2(25f, -15f));
            yield return null;
            yield return null;

            Assert.Greater(cameraRig.Yaw, startYaw + 3f);
            Assert.Greater(cameraRig.Pitch, startPitch + 1f);

            Set(touchDevice.lookDelta, Vector2.zero);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ContextInteract_OnlyTriggersWhenTargetInRange()
        {
            GameObject targetGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            targetGo.transform.position = new Vector3(0f, 1f, 20f);
            targetGo.AddComponent<LandmarkInteractable>();

            int notifications = 0;
            void OnNotify(string _) => notifications++;
            GameEvents.NotificationRequested += OnNotify;

            try
            {
                yield return null;
                Assert.IsNull(interactor.CurrentTarget);

                PressAndRelease(touchDevice.interact);
                yield return null;
                Assert.AreEqual(0, notifications);

                targetGo.transform.position = new Vector3(0f, 1f, 1.8f);
                yield return null;
                Assert.IsNotNull(interactor.CurrentTarget);

                PressAndRelease(touchDevice.interact);
                yield return null;
                Assert.AreEqual(1, notifications);
            }
            finally
            {
                GameEvents.NotificationRequested -= OnNotify;
                Object.Destroy(targetGo);
            }
        }

        [UnityTest]
        public IEnumerator VirtualJoystickPanel_DragAndRelease_UpdatesAndRecentersValue()
        {
            var canvasGo = new GameObject("TestCanvas", typeof(Canvas), typeof(CanvasScaler));
            var esGo = new GameObject("TestEventSystem", typeof(EventSystem));
            try
            {
                var bgGo = new GameObject("Bg", typeof(RectTransform), typeof(Image));
                bgGo.transform.SetParent(canvasGo.transform, false);
                var bgRect = (RectTransform)bgGo.transform;
                bgRect.sizeDelta = new Vector2(200f, 200f);

                var handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
                handleGo.transform.SetParent(bgRect, false);
                var handleRect = (RectTransform)handleGo.transform;
                handleRect.sizeDelta = new Vector2(60f, 60f);

                var stick = bgGo.AddComponent<VirtualJoystickPanel>();
                stick.Configure(bgRect, handleRect, 75f);

                yield return null;

                var pointer = new PointerEventData(esGo.GetComponent<EventSystem>())
                {
                    pointerId = 1,
                    position = RectTransformUtility.WorldToScreenPoint(null, bgRect.position) + new Vector2(60f, 60f)
                };

                stick.OnPointerDown(pointer);
                Assert.Greater(stick.CurrentValue.x, 0.3f);
                Assert.Greater(stick.CurrentValue.y, 0.3f);

                stick.OnPointerUp(pointer);
                Assert.AreEqual(Vector2.zero, stick.CurrentValue);
                Assert.AreEqual(Vector2.zero, handleRect.anchoredPosition);
            }
            finally
            {
                Object.Destroy(canvasGo);
                Object.Destroy(esGo);
            }
        }
    }
}
