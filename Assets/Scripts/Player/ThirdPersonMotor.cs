using UnityEngine;

namespace SheruBhai.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonMotor : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float walkSpeed = 3.5f;
        [SerializeField] private float runSpeed = 5.5f;
        [SerializeField] private float sprintSpeed = 7.5f;
        [SerializeField] private float rotationSmoothTime = 0.12f;
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;

        private CharacterController controller;
        private float verticalVelocity;
        private float turnSmoothVelocity;

        private void Awake() => controller = GetComponent<CharacterController>();

        private void Update()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            Vector3 input = new Vector3(horizontal, 0f, vertical).normalized;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (input.sqrMagnitude > 0.01f && cameraTransform != null)
            {
                float targetAngle = Mathf.Atan2(input.x, input.z) * Mathf.Rad2Deg
                                    + cameraTransform.eulerAngles.y;
                float angle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y, targetAngle,
                    ref turnSmoothVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed :
                              Input.GetKey(KeyCode.LeftAlt) ? runSpeed : walkSpeed;
                Vector3 move = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                controller.Move(move.normalized * speed * Time.deltaTime);
            }

            if (controller.isGrounded && Input.GetButtonDown("Jump"))
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            verticalVelocity += gravity * Time.deltaTime;
            controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
        }
    }
}
