using TMPro;
using UnityEngine;

namespace InventorySystem
{
    public class InteractionPromptUI : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private TMP_Text label;

        private bool shouldShow;
        private Camera worldCamera;

        private void Awake()
        {
            root.gameObject.SetActive(false);
        }

        public void Show(string text)
        {
            label.text = text;
            shouldShow = true;
        }

        public void Hide()
        {
            shouldShow = false;
            root.gameObject.SetActive(false);
        }

        public void SetWorldPosition(Vector3 worldPosition)
        {
            if (!shouldShow)
                return;

            if (worldCamera == null)
                worldCamera = Camera.main;

            if (worldCamera == null)
                return;

            Vector3 screenPoint = worldCamera.WorldToScreenPoint(worldPosition);

            bool inFront = screenPoint.z > 0f;

            if (root.gameObject.activeSelf != inFront)
                root.gameObject.SetActive(inFront);

            if (inFront)
                root.position = screenPoint;
        }
    }
}