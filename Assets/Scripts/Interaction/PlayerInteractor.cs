using UnityEngine;

namespace SheruBhai.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField, Min(0.5f)] private float interactionDistance = 3f;
        [SerializeField] private LayerMask interactionMask = ~0;

        public IInteractable CurrentTarget { get; private set; }

        private void Update()
        {
            CurrentTarget = FindTarget();

            if (CurrentTarget != null && Input.GetKeyDown(KeyCode.E))
                CurrentTarget.Interact();
        }

        private IInteractable FindTarget()
        {
            if (viewCamera == null) return null;

            Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
                return null;

            return hit.collider.GetComponentInParent<IInteractable>();
        }
    }
}
