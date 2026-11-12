using System;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class EquippableFragment : ItemFragment
    {
        [Tooltip("Which slot this item goes into.")]
        [SerializeField] private EquipmentSlotDefinition slot;

        [Tooltip("Optional model shown on the character while equipped.")]
        [SerializeField] private GameObject equippedPrefab;

        public EquipmentSlotDefinition Slot => slot;
        public GameObject EquippedPrefab => equippedPrefab;

        public override bool AddsState => true;
    }
}
