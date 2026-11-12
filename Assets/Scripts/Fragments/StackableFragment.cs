using System;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class StackableFragment : ItemFragment
    {
        [SerializeField, Min(1)] private int maxStackCount = 1;

        public int MaxStackCount => maxStackCount;
    }
}