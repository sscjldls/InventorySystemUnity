using System;
using System.Collections.Generic;
using UnityEngine;

namespace InventorySystem
{
    [CreateAssetMenu(fileName="RarityPalette", menuName="Inventory/Rarity Palette")]
    public class RarityPalette : ScriptableObject
    {
        [Serializable]
        private struct RarityColor
        {
            public ItemRarity rarity;
            public Color color;
        }

        [SerializeField] private List<RarityColor> colors = new();
        [SerializeField] private Color fallbackColor = Color.white;

        public Color GetColor(ItemRarity rarity)
        {
            for (int i = 0; i < colors.Count; i++)
            {
                if (colors[i].rarity == rarity)
                    return colors[i].color;
            }

            return fallbackColor;
        }

        private void Reset()
        {
            colors = new List<RarityColor>
            {
                new RarityColor { rarity = ItemRarity.Common, color = new Color(.75f, .75f, .75f) },
                new RarityColor { rarity = ItemRarity.Uncommon, color = new Color(.30f, .80f, .35f) },
                new RarityColor { rarity = ItemRarity.Rare, color = new Color(.25f, .55f, 1.00f) },
                new RarityColor { rarity = ItemRarity.Epic, color = new Color(.65f, .35f, .95f) },
                new RarityColor { rarity = ItemRarity.Legendary, color = new Color(1.00f, .65f, .15f) },
            };
        }
    }
}