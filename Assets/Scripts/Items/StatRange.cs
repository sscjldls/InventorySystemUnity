using System;

namespace InventorySystem
{
    [Serializable]
    public struct StatRange
    {
        public StatDefinition stat;
        public float min;
        public float max;
        [UnityEngine.Tooltip("Roll only whole numbers (5, 6, 7...) instead of decimals.")]
        public bool wholeNumbers;
    }
}