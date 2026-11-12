using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

namespace InventorySystem
{
    public class InventoryWindow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InventoryManager inventory;
        [SerializeField] private EquipmentManager equipment;
        [SerializeField] private GameObject windowRoot;
        [SerializeField] private RectTransform slotContainer;
        [SerializeField] private InventorySlotUI slotPrefab;
        [SerializeField] private ItemDetailsUI detailsUI;

        [Header("Layout")]
        [Tooltip("Slots shown even when the inventory is mostly empty.")]
        [SerializeField, Min(0)] private int minimumSlotCount = 36;

        [Header("Events")]
        [SerializeField] private UnityEvent onOpened;
        [SerializeField] private UnityEvent onClosed;

        private readonly List<InventorySlotUI> slots = new();
        private InputAction toggleAction;
        private CursorLockMode previousLockState;
        private bool previousCursorVisible;
        private InventorySlotUI hoveredSlot;

        public bool IsOpen => windowRoot != null && windowRoot.activeSelf;

        private void Awake()
        {
            toggleAction = new InputAction("ToggleInventory", InputActionType.Button, "<Keyboard>/i");
            toggleAction.performed += OnTogglePerformed;
        }

        private void OnEnable()
        {
            toggleAction.Enable();

            if (inventory != null)
                inventory.OnInventoryChanged += Refresh;

            if (equipment != null)
                equipment.OnEquipmentChanged += Refresh;
        }

        private void OnDisable()
        {
            toggleAction.Disable();

            if (inventory != null)
                inventory.OnInventoryChanged -= Refresh;

            if (equipment != null)
                equipment.OnEquipmentChanged -= Refresh;
        }

        private void OnDestroy()
        {
            toggleAction.performed -= OnTogglePerformed;
            toggleAction.Dispose();
        }

        private void Start()
        {
            if (inventory == null)
            {
                Debug.LogError("InventoryWindow: no InventoryManager assigned.", this);
                return;
            }

            Refresh();
            windowRoot.SetActive(false);
        }

        private void OnTogglePerformed(InputAction.CallbackContext context)
        {
            Toggle();
        }

        public void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            if (IsOpen)
                return;

            previousLockState = Cursor.lockState;
            previousCursorVisible = Cursor.visible;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            windowRoot.SetActive(true);
            onOpened.Invoke();
        }

        public void Close()
        {
            if (!IsOpen)
                return;

            windowRoot.SetActive(false);

            Cursor.lockState = previousLockState;
            Cursor.visible = previousCursorVisible;

            onClosed.Invoke();

            hoveredSlot = null;

            if (detailsUI != null)
                detailsUI.Hide();
        }

        private void Refresh()
        {
            if (inventory == null)
                return;

            IReadOnlyList<InventoryEntry> entries = inventory.Entries;
            int slotsNeeded = Mathf.Max(minimumSlotCount, entries.Count);

            while (slots.Count < slotsNeeded)
            {
                InventorySlotUI slot = Instantiate(slotPrefab, slotContainer);
                slot.SetIndex(slots.Count);
                slot.Clicked += HandleSlotClicked;
                slot.HoverEntered += HandleSlotHoverEntered;
                slot.HoverExited += HandleSlotHoverExited;
                slots.Add(slot);
            }

            for (int i = 0; i < slots.Count; i++)
            {
                bool inUse = i < slotsNeeded;
                slots[i].gameObject.SetActive(inUse);

                if (inUse)
                {
                    InventoryEntry entry = i < entries.Count ? entries[i] : null;

                    slots[i].SetEntry(entry);
                    slots[i].SetEquipped(entry != null && equipment != null && equipment.IsEquipped(entry));
                }
            }

            UpdateDetails();
        }

        private void HandleSlotClicked(InventorySlotUI slot, PointerEventData.InputButton button)
        {
            if (button == PointerEventData.InputButton.Right)
                inventory.DropItem(slot.Index);
            else if (button == PointerEventData.InputButton.Left)
            {
                if (equipment != null && equipment.ToggleEquip(slot.Entry)) return;
                inventory.UseItem(slot.Index);
            }
        }

        private void HandleSlotHoverEntered(InventorySlotUI slot)
        {
            hoveredSlot = slot;
            UpdateDetails();
        }

        private void HandleSlotHoverExited(InventorySlotUI slot)
        {
            if (hoveredSlot != slot)
                return;

            hoveredSlot = null;
            UpdateDetails();
        }

        private void UpdateDetails()
        {
            if (detailsUI == null)
                return;

            bool showing = hoveredSlot != null && hoveredSlot.gameObject.activeInHierarchy && !hoveredSlot.IsEmpty;

            if (showing)
                detailsUI.Show(hoveredSlot.Entry);
            else
                detailsUI.Hide();
        }
    }
}
