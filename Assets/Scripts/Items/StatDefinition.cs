using UnityEngine;

namespace InventorySystem
{
    [CreateAssetMenu(fileName = "Stat_New", menuName = "Inventory/Stat Definition")]
    public class StatDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private bool showInDetails = true;

        public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
        public bool ShowInDetails => showInDetails;
    }
}
