using UnityEngine;

namespace SheruBhai.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public class SimpleArcadeVehicle : MonoBehaviour
    {
        [SerializeField] private float acceleration = 900f;
        [SerializeField] private float steeringDegreesPerSecond = 65f;
        [SerializeField] private float maxSpeed = 32f;
        [SerializeField] private float brakeStrength = 1200f;

        private Rigidbody body;
        private bool controlsEnabled;
        private float pendingThrottle;
        private float pendingSteering;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass += Vector3.down * 0.5f;
        }

        public void SetControlsEnabled(bool enabled)
        {
            controlsEnabled = enabled;
            if (!controlsEnabled)
            {
                pendingThrottle = 0f;
                pendingSteering = 0f;
            }
        }

        /// <summary>
        /// Sets normalized throttle [-1..1] and steering [-1..1] from Input System actions.
        /// </summary>
        public void SetDriveInput(float throttle, float steering)
        {
            pendingThrottle = Mathf.Clamp(throttle, -1f, 1f);
            pendingSteering = Mathf.Clamp(steering, -1f, 1f);
        }

        private void FixedUpdate()
        {
            if (!controlsEnabled) return;

            float speed = body.linearVelocity.magnitude;
            if (pendingThrottle > 0f && speed < maxSpeed)
                body.AddForce(transform.forward * (pendingThrottle * acceleration * Time.fixedDeltaTime),
                    ForceMode.Force);
            else if (pendingThrottle < 0f)
                body.AddForce(-transform.forward * (Mathf.Abs(pendingThrottle) * brakeStrength * Time.fixedDeltaTime),
                    ForceMode.Force);

            float speedFactor = Mathf.Clamp01(speed / 4f);
            if (body.linearVelocity.sqrMagnitude > 0.1f)
                body.MoveRotation(body.rotation * Quaternion.Euler(
                    0f, pendingSteering * steeringDegreesPerSecond * speedFactor * Time.fixedDeltaTime, 0f));
        }
    }
}
