using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InventorySystem
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ItemDetailsUI : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text rarityText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private RarityPalette palette;
        [SerializeField] private Vector2 cursorOffset = new Vector2(24f, -24f);

        private readonly Vector3[] corners = new Vector3[4];
        private readonly StringBuilder builder = new();

        private CanvasGroup canvasGroup;
        private bool visible;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
            Hide();
        }

        public void Show(InventoryEntry entry)
        {
            if (entry == null)
            {
                Hide();
                return;
            }

            ItemDefinition definition = entry.Definition;
            Color rarityColor = palette != null ? palette.GetColor(definition.Rarity) : Color.white;

            icon.sprite = definition.Icon;
            icon.enabled = definition.Icon != null;

            nameText.text = definition.ItemName;
            nameText.color = rarityColor;

            bool hasRarity = definition.Rarity != ItemRarity.None;
            rarityText.gameObject.SetActive(hasRarity);
            rarityText.text = definition.Rarity.ToString();
            rarityText.color = rarityColor;

            descriptionText.text = definition.Description;

            string stats = BuildStatsText(entry.Item);
            statsText.gameObject.SetActive(stats.Length > 0);
            statsText.text = stats;

            visible = true;
            canvasGroup.alpha = 1f;

            LayoutRebuilder.ForceRebuildLayoutImmediate(root);
            FollowMouse();

        }

        public void Hide()
        {
            visible = false;

            if (canvasGroup != null)
                canvasGroup.alpha = 0f;
        }

        private void LateUpdate()
        {
            if (visible)
                FollowMouse();
        }
        public string BuildStatsText(ItemInstance item)
        {
            builder.Clear();

            foreach (var pair in item.Stats)
            {
                if (pair.Key == null || !pair.Key.ShowInDetails)
                    continue;

                if (builder.Length > 0)
                    builder.Append('\n');

                builder.Append(pair.Key.DisplayName).Append(": ").Append(pair.Value.ToString("0.##"));
            }

            return builder.ToString();
        }

        private void FollowMouse()
        {
            if (Mouse.current == null) return;

            Vector2 position = Mouse.current.position.ReadValue() + cursorOffset;
            root.position = position;

            root.GetWorldCorners(corners);

            if (corners[2].x > Screen.width)
                position.x -= corners[2].x - Screen.width;

            float shiftY = 0f;

            if (corners[0].y < 0f)
                shiftY -= corners[0].y;

            float top = corners[1].y + shiftY;
            if (top > Screen.height)
                shiftY -= top - Screen.height;

            position.y += shiftY;

            root.position = position;
        }
    }
}
