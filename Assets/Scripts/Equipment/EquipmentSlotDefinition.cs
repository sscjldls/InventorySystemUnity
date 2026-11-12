using UnityEngine;

namespace InventorySystem
{
    [CreateAssetMenu(fileName = "Slot_New", menuName = "Inventory/Equipment Slot")]

    public class EquipmentSlotDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;

        public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    }
}
