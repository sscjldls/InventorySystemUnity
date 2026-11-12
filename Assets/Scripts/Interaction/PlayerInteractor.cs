using UnityEngine;
using UnityEngine.InputSystem;

namespace InventorySystem
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField, Min(0.1f)] private float interactRadius = 2.5f;
        [Tooltip("Height above the player's feet where the detection sphere is centered.")]
        [SerializeField] private float centerHeight = 1f;
        [SerializeField] private LayerMask interactLayers = ~0;

        [Header("UI")]
        [SerializeField] private InteractionPromptUI promptUI;

        private readonly Collider[] hitBuffer = new Collider[32];
        private InputAction interactAction;
        private IInteractable current;

        private Vector3 Origin => transform.position + Vector3.up * centerHeight;

        private void Awake()
        {
            interactAction = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");
            interactAction.performed += OnInteractPerformed;
        }

        private void OnEnable()
        {
            interactAction.Enable();
        }

        private void OnDisable()
        {
            interactAction.Disable();
            current = null;

            if (promptUI != null)
                promptUI.Hide();
        }

        private void OnDestroy()
        {
            interactAction.performed -= OnInteractPerformed;
            interactAction.Dispose();
        }

        private void Update()
        {
            IInteractable best = FindBestInteractable();

            if (best == current)
                return;

            current = best;

            if (promptUI == null)
                return;

            if (current == null)
                promptUI.Hide();
            else
                promptUI.Show($"Press {interactAction.GetBindingDisplayString()} to {current.GetPrompt()}");
        }

        private void LateUpdate()
        {
            if (promptUI != null && IsAlive(current))
                promptUI.SetWorldPosition(current.GetPromptPosition());
        }

        private IInteractable FindBestInteractable()
        {
            Vector3 origin = Origin;
            int hitCount = Physics.OverlapSphereNonAlloc(
                origin, interactRadius, hitBuffer, interactLayers, QueryTriggerInteraction.Ignore);

            IInteractable best = null;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < hitCount; i++)
            {
                IInteractable candidate = hitBuffer[i].GetComponentInParent<IInteractable>();

                if (candidate == null || !candidate.CanInteract(gameObject))
                    continue;

                float distance = (hitBuffer[i].bounds.ClosestPoint(origin) - origin).sqrMagnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            return best;
        }

        private void OnInteractPerformed(InputAction.CallbackContext context)
        {
            if (!IsAlive(current))
                return;

            IInteractable target = current;

            current = null;

            if (promptUI != null)
                promptUI.Hide();

            target.Interact(gameObject);
        }

        private static bool IsAlive(IInteractable interactable)
        {
            if (interactable == null)
                return false;

            if (interactable is UnityEngine.Object unityObject)
                return unityObject != null;

            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(Origin, interactRadius);
        }
    }
}