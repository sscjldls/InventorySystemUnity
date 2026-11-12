using System;
using System.Collections.Generic;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class UsableFragment : ItemFragment
    {
        [SerializeField] private bool consumeOnUse = true;
        [SerializeReference] private List<ItemAction> onUseActions = new();

        public bool ConsumeOnUse => consumeOnUse;

        public bool Use(GameObject owner, ItemInstance item)
        {
            bool anySucceeded = false;

            for (int i = 0; i < onUseActions.Count; i++)
            {
                ItemAction action = onUseActions[i];
                
                if (action != null && action.Execute(owner, item))
                    anySucceeded = true;
            }

            return anySucceeded;
        }
    }
}
