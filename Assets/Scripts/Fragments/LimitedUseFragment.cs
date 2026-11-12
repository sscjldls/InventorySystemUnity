using System;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class LimitedUseFragment : ItemFragment
    {
        [SerializeField, Min(1)] private int maxUses = 3;
        [Tooltip("The stat used to store the remaining uses on each item.")]
        [SerializeField] private StatDefinition usesLeftStat;
        [Tooltip("Remove the item from the inventory when its last use is spent.")]
        [SerializeField] private bool destroyWhenDepleted = true;

        public int MaxUses => maxUses;
        public override bool AddsState => true;
        public bool DestroyWhenDepleted => destroyWhenDepleted;

        public override void OnInstanceCreated(ItemInstance instance)
        {
            if (usesLeftStat == null)
            {
                UnityEngine.Debug.LogWarning("LimitedUseFragment: no 'Uses Left Stat' assigned on the item.");
                return;
            }

            instance.SetStat(usesLeftStat, maxUses);
        }

        public int GetUsesLeft(ItemInstance instance)
        {
            return usesLeftStat == null ? 0 : Mathf.RoundToInt(instance.GetStat(usesLeftStat));
        }

        public bool HasUsesLeft(ItemInstance instance)
        {
            return GetUsesLeft(instance) > 0;
        }

        public void DecrementUsesLeft(ItemInstance instance)
        {
            if (usesLeftStat == null) return;

            float newValue = Mathf.Max(0f, instance.GetStat(usesLeftStat) - 1f);
            instance.SetStat(usesLeftStat, newValue);
        }
    }
}
