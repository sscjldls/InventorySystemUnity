using System.Collections;
using UnityEngine;

namespace InventorySystem
{
    public class LockedDoor : MonoBehaviour, IInteractable
    {
        [Header("Lock")]
        [Tooltip("The item needed to open this door, for example the Lockpick.")]
        [SerializeField] private ItemDefinition requiredItem;

        [Header("Door")]
        [Tooltip("The part that moves. If empty, this object moves.")]
        [SerializeField] private Transform doorPanel;
        [SerializeField] private Vector3 openOffset = new Vector3(3f, 0f, 0f);
        [SerializeField, Min(0.1f)] private float openDuration = 1f;
        [SerializeField] private float promptHeight = 1.5f;

        [Header("Sounds")]
        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip deniedClip;

        private bool isOpen;



        public string GetPrompt()
        {
            return requiredItem != null ? $"open the door (needs {requiredItem.ItemName})" : "open the door";
        }

        public Vector3 GetPromptPosition()
        {
            return transform.position + Vector3.up * promptHeight;
        }

        public bool CanInteract(GameObject interactor)
        {
            return !isOpen;
        }

        public void Interact(GameObject interactor)
        {
            if (isOpen) return;

            InventoryManager inventory = interactor.GetComponentInParent<InventoryManager>();

            if (inventory == null || requiredItem == null || !TryUseKey(inventory))
            {
                PlaySound(deniedClip);
                return;
            }

            Open();
        }

        private bool TryUseKey(InventoryManager inventory)
        {
            foreach (InventoryEntry entry in inventory.FindAllEntries(requiredItem))
            {
                LimitedUseFragment limited = entry.Item.FindFragment<LimitedUseFragment>();

                if (limited == null) return true;

                if (limited.HasUsesLeft(entry.Item))
                {
                    limited.DecrementUsesLeft(entry.Item);

                    if (limited.DestroyWhenDepleted && !limited.HasUsesLeft(entry.Item))
                        inventory.RemoveEntry(entry);
                    else
                        inventory.NotifyInventoryChanged();

                    return true;
                }
            }

            return false;
        }

        private void Open()
        {
            isOpen = true;
            PlaySound(openClip);
            StartCoroutine(SlideOpen());
        }

        private IEnumerator SlideOpen()
        {
            Transform panel = doorPanel != null ? doorPanel : transform;

            Vector3 start = panel.localPosition;
            Vector3 end = start + openOffset;
            float elapsed = 0f;

            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / openDuration);
                panel.localPosition = Vector3.Lerp(start, end, t);
                yield return null;
            }

            panel.localPosition = end;
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip != null)
                AudioSource.PlayClipAtPoint(clip, transform.position);
        }
    }
}
