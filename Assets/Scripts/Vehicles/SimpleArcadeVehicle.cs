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

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass += Vector3.down * 0.5f;
        }

        public void SetControlsEnabled(bool enabled) => controlsEnabled = enabled;

        private void FixedUpdate()
        {
            if (!controlsEnabled) return;

            float throttle = Input.GetAxis("Vertical");
            float steering = Input.GetAxis("Horizontal");

            if (throttle > 0f && body.velocity.magnitude < maxSpeed)
                body.AddForce(transform.forward * throttle * acceleration * Time.fixedDeltaTime,
                    ForceMode.Force);
            else if (throttle < 0f)
                body.AddForce(-transform.forward * brakeStrength * Time.fixedDeltaTime,
                    ForceMode.Force);

            float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 4f);
            if (body.velocity.sqrMagnitude > 0.1f)
                body.MoveRotation(body.rotation * Quaternion.Euler(
                    0f, steering * steeringDegreesPerSecond * speedFactor * Time.fixedDeltaTime, 0f));
        }
    }
}
