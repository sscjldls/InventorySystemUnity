using System;
using System.Collections.Generic;
using UnityEngine;

namespace InventorySystem
{
    public class InventoryManager : MonoBehaviour
    {
        [Header("Dropping")]
        [Tooltip("The PickupItem prefab spawned when an item is dropped.")]
        [SerializeField] private PickupItem pickupPrefab;

        [Tooltip("Keep this larger than the pickup's trigger radius, or it is picked up again instantly.")]
        [SerializeField, Min(0f)] private float dropDistance = 2f;
        [SerializeField] private float dropHeight = 1f;

        private readonly List<InventoryEntry> entries = new();
        private readonly List<Func<InventoryEntry, bool>> dropBlockers = new();

        public IReadOnlyList<InventoryEntry> Entries => entries;
        public event Action OnInventoryChanged;

        public bool AddItem(ItemDefinition definition, int count = 1, IReadOnlyList<StatValue> initialStats = null)
        {
            if (definition == null || count <= 0)
                return false;

            int maxStack = definition.MaxStackCount;

            int remaining = FillExistingStacks(definition, count, maxStack);

            while (remaining > 0)
            {
                int stackSize = Mathf.Min(maxStack, remaining);
                entries.Add(new InventoryEntry(new ItemInstance(definition, initialStats), stackSize));
                remaining -= stackSize;
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        private int FillExistingStacks(ItemDefinition definition, int amount, int maxStack)
        {
            int remaining = amount;

            for (int i = 0; i < entries.Count && remaining > 0; i++)
            {
                InventoryEntry entry = entries[i];

                if (entry.Definition != definition || entry.Count >= maxStack)
                    continue;

                int space = maxStack - entry.Count;
                int toAdd = Mathf.Min(space, remaining);

                entry.Count += toAdd;
                remaining -= toAdd;
            }

            return remaining;
        }

        public bool CanDropItem(int index)
        {
            if (!IsValidIndex(index))
                return false;

            InventoryEntry entry = entries[index];

            WorldRepresentationFragment worldRep = entry.Item.FindFragment<WorldRepresentationFragment>();

            if (worldRep == null || !worldRep.CanBeDropped)
                return false;

            for (int i = 0; i < dropBlockers.Count; i++)
            {
                if (dropBlockers[i](entry))
                    return false;
            }

            return true;
        }

        public bool DropItem(int index)
        {
            if (!CanDropItem(index))
                return false;

            if (pickupPrefab == null)
            {
                Debug.LogWarning("InventoryManager: no Pickup Prefab assigned, cannot drop.", this);
                return false;
            }

            InventoryEntry entry = entries[index];

            PickupItem pickup = Instantiate(pickupPrefab, GetDropPosition(), Quaternion.identity);
            pickup.Initialize(entry.Definition, entry.Count, entry.Item.ExportStats());

            entries.RemoveAt(index);
            OnInventoryChanged?.Invoke();
            return true;
        }

        private Vector3 GetDropPosition()
        {
            return transform.position + transform.forward * dropDistance + Vector3.up * dropHeight;
        }

        private bool IsValidIndex(int index)
        {
            return index >= 0 && index < entries.Count;
        }

        public bool UseItem(int index)
        {
            if (!IsValidIndex(index))
                return false;

            InventoryEntry entry = entries[index];

            UsableFragment usable = entry.Item.FindFragment<UsableFragment>();
            if (usable == null)
                return false;

            bool success = usable.Use(gameObject, entry.Item);

            if (success && usable.ConsumeOnUse)
                ConsumeItem(entry);

            return success;
        }

        private void ConsumeItem(InventoryEntry entry)
        {
            int index = entries.IndexOf(entry);
            if (index < 0)
                return;

            if (entry.Count <= 1)
                entries.RemoveAt(index);
            else
                entry.Count -= 1;

            OnInventoryChanged?.Invoke();
        }

        public List<InventoryEntry> FindAllEntries(ItemDefinition definition)
        {
            List<InventoryEntry> matches = new();

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Definition == definition)
                    matches.Add(entries[i]);
            }

            return matches;
        }

        public bool RemoveEntry(InventoryEntry entry)
        {
            int index = entries.IndexOf(entry);

            if (index < 0)
                return false;

            entries.RemoveAt(index);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public void NotifyInventoryChanged()
        {
            OnInventoryChanged?.Invoke();
        }

        public bool Contains(InventoryEntry entry)
        {
            return entry != null && entries.Contains(entry);
        }

        public void AddDropBlocker(Func<InventoryEntry, bool> blocker)
        {
            if (blocker != null && !dropBlockers.Contains(blocker))
                dropBlockers.Add(blocker);
        }

        public void RemoveDropBlocker(Func<InventoryEntry, bool> blocker)
        {
            dropBlockers.Remove(blocker);
        }




        [Header("Debug (temporary)")]
        [SerializeField] private ItemDefinition debugItem;
        [SerializeField] private int debugCount = 1;

        [ContextMenu("Debug Add Item")]
        private void DebugAddItem()
        {
            bool added = AddItem(debugItem, debugCount);
            Debug.Log(added ? "Added item." : "AddItem failed (no debug item set, or count <= 0).");
            DebugPrintInventory();
        }

        [ContextMenu("Debug Print Inventory")]
        private void DebugPrintInventory()
        {
            Debug.Log($"Inventory has {entries.Count} entries:");
            for (int i = 0; i < entries.Count; i++)
            {
                InventoryEntry e = entries[i];

                string statText = string.Empty;
                foreach (KeyValuePair<StatDefinition, float> pair in e.Item.Stats)
                    statText += $"  {pair.Key.DisplayName}={pair.Value}";

                Debug.Log($"  [{i}] {e.Definition.ItemName} x{e.Count}{statText}");
            }
        }
    }
}
