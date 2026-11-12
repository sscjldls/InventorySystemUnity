using System;
using System.Collections.Generic;
using UnityEngine;

namespace InventorySystem
{
    public class EquipmentManager : MonoBehaviour
    {
        [Serializable]
        private struct SlotSocket
        {
            public EquipmentSlotDefinition slot;
            [Tooltip("A child object of the character where the equipped model is attached.")]
            public Transform socket;
        }

        [SerializeField] private InventoryManager inventory;
        [SerializeField] private List<SlotSocket> sockets = new();

        private readonly Dictionary<EquipmentSlotDefinition, InventoryEntry> equipped = new();
        private readonly Dictionary<EquipmentSlotDefinition, GameObject> visuals = new();
        private readonly List<EquipmentSlotDefinition> slotsToClear = new();

        public event Action OnEquipmentChanged;

        private void Awake()
        {
            if (inventory ==  null) inventory = GetComponent<InventoryManager>();
        }

        private void OnEnable()
        {
            if (inventory != null)
            {
                inventory.OnInventoryChanged += HandleInventoryChanged;
                inventory.AddDropBlocker(IsEquipped);
            }
        }

        private void OnDisable()
        {
            if (inventory != null)
            {
                inventory.OnInventoryChanged -= HandleInventoryChanged;
                inventory.RemoveDropBlocker(IsEquipped);
            }
        }



        public bool IsEquipped(InventoryEntry entry)
        {
            return entry != null && equipped.ContainsValue(entry);
        }

        public InventoryEntry GetEquipped(EquipmentSlotDefinition slot)
        {
            return slot != null && equipped.TryGetValue(slot, out InventoryEntry entry) ? entry : null;
        }

        public bool CanEquip(InventoryEntry entry)
        {
            if (entry == null)
                return false;

            EquippableFragment fragment = entry.Item.FindFragment<EquippableFragment>();
            return fragment != null && fragment.Slot != null;
        }

        

        public bool ToggleEquip(InventoryEntry entry)
        {
            if (!CanEquip(entry)) return false;

            if (IsEquipped(entry))
                Unequip(entry.Item.FindFragment<EquippableFragment>().Slot);
            else
                Equip(entry);

            return true;
        }

        public bool Equip(InventoryEntry entry)
        {
            if (!CanEquip(entry) || inventory == null || !inventory.Contains(entry)) return false;

            EquippableFragment fragment = entry.Item.FindFragment<EquippableFragment>();
            EquipmentSlotDefinition slot = fragment.Slot;

            if (equipped.TryGetValue(slot, out InventoryEntry current))
            {
                if (current == entry)
                    return true;

                ClearSlot(slot);
            }

            equipped[slot] = entry;
            SpawnVisual(slot, fragment);

            OnEquipmentChanged?.Invoke();
            return true;
        }

        public bool Unequip(EquipmentSlotDefinition slot)
        {
            if (slot == null || !equipped.ContainsKey(slot)) return false;

            ClearSlot(slot);
            OnEquipmentChanged?.Invoke();
            return true;
        }

        private void ClearSlot(EquipmentSlotDefinition slot)
        {
            equipped.Remove(slot);

            if (visuals.TryGetValue(slot, out GameObject visual))
            {
                if (visual != null) Destroy(visual);

                visuals.Remove(slot);
            }
        }

        private void SpawnVisual(EquipmentSlotDefinition slot, EquippableFragment fragment)
        {
            if (fragment.EquippedPrefab == null) return;

            Transform socket = FindSocket(slot);

            if (socket == null)
            {
                Debug.LogWarning($"EquipmentManager: no socket set up for slot '{slot.DisplayName}'.", this);
                return;
            }

            GameObject visual = Instantiate(fragment.EquippedPrefab, socket);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visuals[slot] = visual;
        }

        private Transform FindSocket(EquipmentSlotDefinition slot)
        {
            for (int i = 0; i < sockets.Count; i++)
            {
                if (sockets[i].slot == slot) return sockets[i].socket;
            }

            return null;
        }



        private void HandleInventoryChanged()
        {
            slotsToClear.Clear();

            foreach (KeyValuePair<EquipmentSlotDefinition, InventoryEntry> pair in equipped)
            {
                if (!inventory.Contains(pair.Value)) slotsToClear.Add(pair.Key);
            }

            if (slotsToClear.Count == 0) return;

            for (int i = 0; i < slotsToClear.Count; i++)
                ClearSlot(slotsToClear[i]);

            OnEquipmentChanged?.Invoke();
        }

        [ContextMenu("Debug Print Equipment")]
        private void DebugPrintEquipment()
        {
            if (equipped.Count == 0)
            {
                Debug.Log("Nothing equipped.");
                return;
            }

            foreach (KeyValuePair<EquipmentSlotDefinition, InventoryEntry> pair in equipped)
                Debug.Log($"{pair.Key.DisplayName}: {pair.Value.Definition.ItemName}");
        }
    }
}
