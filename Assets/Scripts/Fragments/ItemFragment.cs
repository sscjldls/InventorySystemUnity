using System;
using UnityEngine.Rendering;

namespace InventorySystem
{
    /// <summary>
    /// Base class for every fragment. A fragment attaches one piece of data
    /// or behaviour to an item (world representation, stackable, usable, ...).
    /// </summary>

    [Serializable]
    public abstract class ItemFragment
    { 
        public virtual bool AddsState => false;
        public virtual void OnInstanceCreated(ItemInstance item)
        {
        }
    }
}