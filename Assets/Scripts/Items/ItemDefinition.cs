using System.Collections.Generic;
using UnityEngine;

namespace InventorySystem
{
    [CreateAssetMenu(fileName = "Item_New", menuName =  "Inventory/Item Definition")]
    public class ItemDefinition : ScriptableObject
    {
        [Header("Display")]
        [SerializeField] private string itemName;
        [SerializeField, TextArea(2, 6)] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private ItemRarity rarity = ItemRarity.Common;

        [Header("Fragments")]
        [SerializeReference] private List<ItemFragment> fragments = new();

        public string ItemName => itemName;
        public string Description => description;
        public Sprite Icon => icon;
        public ItemRarity Rarity => rarity;
        public IReadOnlyList<ItemFragment> Fragments => fragments;

        public T FindFragment<T>() where T : ItemFragment
        {
            for (int i = 0; i < fragments.Count; i++)
            {
                if (fragments[i] is T match)
                {
                    return match;
                }
            }

            return null;
        }

        public bool HasFragment<T>() where T : ItemFragment
        {
            return FindFragment<T>() != null;
        }

        public bool IsStateful
        {
            get
            {
                for (int i = 0; i < fragments.Count; i++)
                {
                    if (fragments[i] != null && fragments[i].AddsState)
                        return true;
                }

                return false;
            }
        }

        public int MaxStackCount
        {
            get
            {
                if (IsStateful) return 1;

                StackableFragment stackable = FindFragment<StackableFragment>();
                return stackable != null ? Mathf.Max(1, stackable.MaxStackCount) : 1;
            }
        }
    }
}