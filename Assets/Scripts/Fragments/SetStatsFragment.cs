using System;
using System.Collections.Generic;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class SetStatsFragment : ItemFragment
    {
        [SerializeField] private List<StatRange> stats = new();

        public override bool AddsState => true;
        public override void OnInstanceCreated(ItemInstance instance)
        {
            for (int i = 0; i < stats.Count; i++)
            {
                StatRange range = stats[i];

                if (range.stat == null) continue;

                float low = Mathf.Min(range.min, range.max);
                float high = Mathf.Max(range.min, range.max);

                float value;

                if (range.wholeNumbers)
                {
                    value = UnityEngine.Random.Range(Mathf.CeilToInt(low), Mathf.FloorToInt(high) + 1);
                }
                else
                {
                    value = UnityEngine.Random.Range(low, high);
                }

                instance.SetStat(range.stat, value);
            }
        }
    }
}