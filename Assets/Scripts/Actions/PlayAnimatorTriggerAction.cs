using System;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class PlayAnimatorTriggerAction : ItemAction
    {
        [SerializeField] private string triggerName = "UseItem";

        public override bool Execute(GameObject owner, ItemInstance item)
        {
            if (string.IsNullOrEmpty(triggerName))
                return false;

            Animator animator = owner.GetComponentInChildren<Animator>();
            if (animator == null)
                return false;

            animator.SetTrigger(triggerName);
            return true;
        }
    }
}