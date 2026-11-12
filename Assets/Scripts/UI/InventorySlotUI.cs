using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InventorySystem
{
    public class InventorySlotUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text countText;

        [Header("Rarity")]
        [Tooltip("An Image behind the icon that gets tinted with the rarity color.")]
        [SerializeField] private Image rarityOverlay;
        [SerializeField] private RarityPalette palette;
        [SerializeField, Range(0f, 1f)] private float rarityAlpha = .45f;

        [Header("Equipped")]
        [Tooltip("A child object shown while the item in this slot is equipped.")]
        [SerializeField] private GameObject equippedOverlay;

        public event Action<InventorySlotUI, PointerEventData.InputButton> Clicked;
        public event Action<InventorySlotUI> HoverEntered;
        public event Action<InventorySlotUI> HoverExited;

        public int Index { get; private set; }
        public InventoryEntry Entry {  get; private set; }
        public bool IsEmpty => Entry == null;

        public void SetIndex(int index)
        {
            Index = index;
        }

        public void SetEntry(InventoryEntry entry)
        {
            Entry = entry;

            if (entry == null)
            {
                icon.enabled = false;
                countText.text = string.Empty;

                if (rarityOverlay != null)
                    rarityOverlay.enabled = false;

                return;
            }

            Sprite sprite = entry.Definition.Icon;
            icon.sprite = sprite;
            icon.enabled = icon.sprite != null;

            countText.text = entry.Count > 1 ? entry.Count.ToString() : string.Empty;
            countText.enabled = true;

            if (rarityOverlay != null)
            {
                Color color = palette != null ? palette.GetColor(entry.Definition.Rarity) : Color.white;
                color.a = rarityAlpha;
                rarityOverlay.color = color;
                rarityOverlay.enabled = true;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsEmpty)
                return;

            Clicked?.Invoke(this, eventData.button);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            HoverEntered?.Invoke(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            HoverExited?.Invoke(this);
        }

        public void SetEquipped(bool equipped)
        {
            if (equippedOverlay != null)
                equippedOverlay.SetActive(equipped && !IsEmpty);
        }
    }
}