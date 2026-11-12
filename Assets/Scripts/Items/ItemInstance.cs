using System;
using System.Collections.Generic;
using Unity.VisualScripting;

namespace InventorySystem
{
    public class ItemInstance
    {
        private readonly Dictionary<StatDefinition, float> stats = new();
        public ItemDefinition Definition { get; }
        public IReadOnlyDictionary<StatDefinition, float> Stats => stats;

        public ItemInstance(ItemDefinition definition, IReadOnlyList<StatValue> initialStats = null)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));

            Definition = definition;

            IReadOnlyList<ItemFragment> fragments = definition.Fragments;
            for (int i = 0; i < fragments.Count; i++)
                fragments[i]?.OnInstanceCreated(this);

            if (initialStats != null && initialStats.Count > 0)
            {
                stats.Clear();

                for (int i = 0; i < initialStats.Count; i++)
                    SetStat(initialStats[i].stat, initialStats[i].value);
            }
        }

        public float GetStat(StatDefinition stat, float defaultValue = 0f)
        {
            return stat != null && stats.TryGetValue(stat, out float value) ? value : defaultValue;
        }

        public void SetStat(StatDefinition stat, float value)
        {
            if (stat != null)
                stats[stat] = value;
        }

        public bool HasStat(StatDefinition stat)
        {
            return stat != null && stats.ContainsKey(stat);
        }

        public List<StatValue> ExportStats()
        {
            List<StatValue> list = new(stats.Count);

            foreach (KeyValuePair<StatDefinition, float> pair in stats)
            {
                list.Add(new StatValue { stat = pair.Key, value = pair.Value });
            }

            return list;
        }

        public T FindFragment<T>() where T : ItemFragment
        {
            return Definition.FindFragment<T>();
        }
    }
}
