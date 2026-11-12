using System;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class HealAction : ItemAction
    {
        [SerializeField, Min(0f)] private float healAmount = 20f;

        public override bool Execute(GameObject owner, ItemInstance item)
        {
            if (owner.TryGetComponent(out IHealable healable))
            {
                healable.Heal(healAmount);
                return true;
            }

            Debug.Log($"[HealAction] Healed {owner.name} for {healAmount}.");
            return true;
        }
    }
}