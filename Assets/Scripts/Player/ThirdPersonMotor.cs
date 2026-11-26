using UnityEngine;
using SheruBhai.Input;

namespace SheruBhai.Player
{
    /// <summary>
    /// Touch-first CharacterController movement driven exclusively by GameInputRouter actions.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonMotor : MonoBehaviour
    {
        [SerializeField] private GameInputRouter inputRouter;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float runSpeed = 5.4f;
        [SerializeField] private float sprintSpeed = 7.4f;
        [SerializeField, Range(0.1f, 0.9f)] private float runStickThreshold = 0.55f;
        [SerializeField] private float acceleration = 14f;
        [SerializeField] private float deceleration = 18f;
        [SerializeField] private float rotationSmoothTime = 0.12f;
        [SerializeField] private float gravity = -20f;

        private CharacterController controller;
        private Vector3 currentHorizontalVelocity;
        private float verticalVelocity;
        private float turnSmoothVelocity;

        public float CurrentHorizontalSpeed => new Vector2(currentHorizontalVelocity.x, currentHorizontalVelocity.z).magnitude;

        public void Configure(GameInputRouter router, Transform camTransform)
        {
            inputRouter = router;
            cameraTransform = camTransform;
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Vector2 moveInput = inputRouter != null ? inputRouter.MoveInput : Vector2.zero;
            bool sprint = inputRouter != null && inputRouter.SprintHeld;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            float inputMag = Mathf.Clamp01(moveInput.magnitude);
            Vector3 targetVelocity = Vector3.zero;

            if (inputMag > 0.05f)
            {
                float cameraYaw = cameraTransform != null ? cameraTransform.eulerAngles.y : transform.eulerAngles.y;
                Vector3 normalizedInput = moveInput / Mathf.Max(0.0001f, moveInput.magnitude);
                float targetAngle = Mathf.Atan2(normalizedInput.x, normalizedInput.y) * Mathf.Rad2Deg + cameraYaw;

                float smoothedAngle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);

                float targetSpeed = sprint ? sprintSpeed : (inputMag >= runStickThreshold ? runSpeed : walkSpeed);
                Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                targetVelocity = moveDir * targetSpeed;
            }

            float rate = targetVelocity.sqrMagnitude > 0.001f ? acceleration : deceleration;
            currentHorizontalVelocity = Vector3.MoveTowards(currentHorizontalVelocity, targetVelocity, rate * dt);

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * dt;

            Vector3 motion = currentHorizontalVelocity;
            motion.y = verticalVelocity;
            controller.Move(motion * dt);
        }
    }
}
