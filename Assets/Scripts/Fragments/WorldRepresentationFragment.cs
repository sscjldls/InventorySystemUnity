using System;
using UnityEngine;

namespace InventorySystem
{
    /// <summary>
    /// Marks an item as something that can exist in the world.
    /// Without this fragment an item cannot be picked up or dropped.
    /// </summary>

    [Serializable]
    public class WorldRepresentationFragment : ItemFragment
    {
        [SerializeField] private GameObject worldPrefab;
        [SerializeField] private bool canBeDropped = true;

        public GameObject WorldPrefab => worldPrefab;
        public bool CanBeDropped => canBeDropped;
    }
}