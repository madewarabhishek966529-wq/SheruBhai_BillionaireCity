using UnityEngine;
using SheruBhai.Core;
using SheruBhai.Input;

namespace SheruBhai.Player
{
    /// <summary>
    /// Mobile-friendly third-person orbit camera with touch drag + gamepad look and sphere-cast wall collision.
    /// </summary>
    public class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private GameInputRouter inputRouter;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.45f, 0f);
        [SerializeField] private float distance = 5.2f;
        [SerializeField] private float minDistance = 1.2f;
        [SerializeField] private float collisionRadius = 0.22f;
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField] private float touchDegreesPerPixel = 0.22f;
        [SerializeField] private float stickDegreesPerSecond = 135f;
        [SerializeField] private float minPitch = -20f;
        [SerializeField] private float maxPitch = 60f;
        [SerializeField] private float followLerpSpeed = 16f;
        [SerializeField] private float distanceRecoverySpeed = 10f;

        private float yaw;
        private float pitch = 16f;
        private float currentDistance;
        private Vector3 smoothedPivot;
        private bool pivotInitialized;

        public float Yaw => yaw;
        public float Pitch => pitch;

        public void Configure(Transform followTarget, GameInputRouter router, LayerMask environmentCollisionMask)
        {
            target = followTarget;
            inputRouter = router;
            collisionMask = environmentCollisionMask;
            if (followTarget != null)
            {
                yaw = followTarget.eulerAngles.y;
                smoothedPivot = followTarget.position + targetOffset;
                pivotInitialized = true;
            }
        }

        private void Awake()
        {
            currentDistance = distance;
            if (target != null)
            {
                yaw = target.eulerAngles.y;
                smoothedPivot = target.position + targetOffset;
                pivotInitialized = true;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            float dt = Time.deltaTime;
            if (dt > 0f && inputRouter != null)
            {
                UserPreferencesData prefs = UserPreferencesService.Current;
                float sensitivity = prefs.lookSensitivity;
                float ySign = prefs.invertY ? 1f : -1f;

                Vector2 touchDelta = inputRouter.LookDeltaInput;
                Vector2 stickLook = inputRouter.LookStickInput;

                yaw += touchDelta.x * touchDegreesPerPixel * sensitivity;
                pitch += touchDelta.y * touchDegreesPerPixel * sensitivity * ySign;

                if (stickLook.sqrMagnitude > 0.0025f)
                {
                    yaw += stickLook.x * stickDegreesPerSecond * sensitivity * dt;
                    pitch += stickLook.y * stickDegreesPerSecond * sensitivity * ySign * dt;
                }

                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            Vector3 desiredPivot = target.position + targetOffset;
            if (!pivotInitialized)
            {
                smoothedPivot = desiredPivot;
                pivotInitialized = true;
            }
            else if (dt > 0f)
            {
                float t = 1f - Mathf.Exp(-followLerpSpeed * dt);
                smoothedPivot = Vector3.Lerp(smoothedPivot, desiredPivot, t);
            }

            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredBackDir = orbitRotation * Vector3.back;

            float resolvedDistance = distance;
            if (Physics.SphereCast(
                smoothedPivot,
                collisionRadius,
                desiredBackDir,
                out RaycastHit hit,
                distance,
                collisionMask,
                QueryTriggerInteraction.Ignore))
            {
                resolvedDistance = Mathf.Clamp(hit.distance - 0.08f, minDistance, distance);
            }

            if (resolvedDistance < currentDistance || dt <= 0f)
                currentDistance = resolvedDistance;
            else
                currentDistance = Mathf.Lerp(currentDistance, resolvedDistance, 1f - Mathf.Exp(-distanceRecoverySpeed * dt));

            transform.SetPositionAndRotation(smoothedPivot + desiredBackDir * currentDistance, orbitRotation);
        }
    }
}
