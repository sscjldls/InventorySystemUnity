using System;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public abstract class ItemAction
    {
        public abstract bool Execute(GameObject owner, ItemInstance item);
    }
}
