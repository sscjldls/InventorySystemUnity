using System;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class PlaySoundAction : ItemAction
    {
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0f, 1f)] private float volume = 1f;

        public override bool Execute(GameObject owner, ItemInstance item)
        {
            if (clip == null)
                return false;

            AudioSource.PlayClipAtPoint(clip, owner.transform.position, volume);
            return true;
        }
    }
}
