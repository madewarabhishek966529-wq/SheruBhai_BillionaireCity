using System;
using UnityEngine;
using SheruBhai.Input;

namespace SheruBhai.Interaction
{
    /// <summary>
    /// Detects nearby interactables without frame GC allocations and invokes them via Input System InteractPressed.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private GameInputRouter inputRouter;
        [SerializeField] private Transform viewTransform;
        [SerializeField, Min(0.5f)] private float interactionRadius = 3.2f;
        [SerializeField] private LayerMask interactionMask = ~0;

        private readonly Collider[] overlapBuffer = new Collider[16];
        private IInteractable currentTarget;

        public IInteractable CurrentTarget => currentTarget;
        public event Action<IInteractable> CurrentTargetChanged;

        public void Configure(GameInputRouter router, Transform view, LayerMask mask)
        {
            if (inputRouter != null && isActiveAndEnabled)
                inputRouter.InteractPressed -= HandleInteractPressed;

            inputRouter = router;
            viewTransform = view;
            interactionMask = mask;

            if (inputRouter != null && isActiveAndEnabled)
                inputRouter.InteractPressed += HandleInteractPressed;
        }

        private void OnEnable()
        {
            if (inputRouter != null)
                inputRouter.InteractPressed += HandleInteractPressed;
        }

        private void OnDisable()
        {
            if (inputRouter != null)
                inputRouter.InteractPressed -= HandleInteractPressed;

            SetCurrentTarget(null);
        }

        private void HandleInteractPressed() => TryInteractCurrentTarget();

        private void Update()
        {
            SetCurrentTarget(FindBestTarget());
        }

        public bool TryInteractCurrentTarget()
        {
            IInteractable target = FindBestTarget();
            SetCurrentTarget(target);
            if (target == null) return false;

            target.Interact();
            return true;
        }

        private IInteractable FindBestTarget()
        {
            int count = Physics.OverlapSphereNonAlloc(
                transform.position + Vector3.up * 0.9f,
                interactionRadius,
                overlapBuffer,
                interactionMask,
                QueryTriggerInteraction.Collide);

            if (count <= 0) return null;

            Vector3 forward = viewTransform != null ? viewTransform.forward : transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = transform.forward;
            forward.Normalize();

            IInteractable best = null;
            float bestScore = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider col = overlapBuffer[i];
                if (col == null) continue;

                IInteractable candidate = col.GetComponentInParent<IInteractable>();
                if (candidate == null) continue;

                Vector3 toTarget = col.bounds.center - transform.position;
                float dist = toTarget.magnitude;
                Vector3 dirFlat = new Vector3(toTarget.x, 0f, toTarget.z).normalized;
                float alignment = Vector3.Dot(forward, dirFlat);
                float score = dist - alignment * 0.75f;

                if (score < bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            return best;
        }

        private void SetCurrentTarget(IInteractable target)
        {
            if (ReferenceEquals(currentTarget, target)) return;
            currentTarget = target;
            CurrentTargetChanged?.Invoke(currentTarget);
        }
    }
}
