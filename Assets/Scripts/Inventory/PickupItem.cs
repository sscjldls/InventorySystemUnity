using UnityEngine;
using System.Collections.Generic;

namespace InventorySystem
{
    [RequireComponent(typeof(Rigidbody))]
    public class PickupItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemDefinition definition;
        [SerializeField] private List<StatValue> initialStats = new();
        [SerializeField, Min(1)] private int count = 1;
        [SerializeField] private float promptHeight = 0.6f;

        private GameObject visualInstance;
        private bool visualReady;
        private bool pickedUp;

        public ItemDefinition Definition => definition;
        public int Count => count;

        private void Start()
        {
            if (!visualReady)
                RefreshVisual();
        }

        public void Initialize(ItemDefinition newDefinition, int newCount, IReadOnlyList<StatValue> newStats = null)
        {
            definition = newDefinition;
            count = Mathf.Max(1, newCount);
            initialStats = newStats != null ? new List<StatValue>(newStats) : new List<StatValue>();
            RefreshVisual();
        }

        private void RefreshVisual()
        {
            visualReady = true;

            if (visualInstance != null)
            {
                Destroy(visualInstance);
                visualInstance = null;
            }

            if (definition == null)
            {
                Debug.LogWarning($"{name}: PickupItem has no ItemDefinition.", this);
                return;
            }

            WorldRepresentationFragment worldRep = definition.FindFragment<WorldRepresentationFragment>();
            if (worldRep == null || worldRep.WorldPrefab == null)
            {
                Debug.LogWarning($"{name}: '{definition.ItemName}' has no World Representation fragment with a prefab.", this);
                return;
            }

            visualInstance = Instantiate(worldRep.WorldPrefab, transform);
            visualInstance.transform.localPosition = Vector3.zero;
            visualInstance.transform.localRotation = Quaternion.identity;
        }

        public string GetPrompt()
        {
            if (definition == null)
                return string.Empty;

            return count > 1 ? $"pick up {definition.ItemName} x{count}" : $"pick up {definition.ItemName}";
        }

        public Vector3 GetPromptPosition()
        {
            return transform.position + Vector3.up * promptHeight;
        }

        public bool CanInteract(GameObject interactor)
        {
            return !pickedUp && definition != null;
        }

        public void Interact(GameObject interactor)
        {
            if (pickedUp)
                return;

            InventoryManager inventory = interactor.GetComponentInParent<InventoryManager>();
            if (inventory == null)
                return;

            if (inventory.AddItem(definition, count, initialStats))
            {
                pickedUp = true;
                Destroy(gameObject);
            }
        }
    }
}