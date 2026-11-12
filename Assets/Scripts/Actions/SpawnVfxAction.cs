using System;
using UnityEngine;

namespace InventorySystem
{
    [Serializable]
    public class SpawnVfxAction : ItemAction
    {
        [SerializeField] private GameObject vfxPrefab;
        [Tooltip("Position relative to the owner (x = right, y = up, z = forward).")]
        [SerializeField] private Vector3 positionOffset = new Vector3(0f, 1f, 0f);
        [Tooltip("Rotation relative to the owner, in degrees. A default Particle System needs (-90, 0, 0) to shoot upward.")]
        [SerializeField] private Vector3 rotationEuler = new Vector3(-90f, 0f, 0f);
        [SerializeField] private bool attachToOwner;
        [Tooltip("The spawned effect is destroyed after this many seconds.")]
        [SerializeField, Min(0.1f)] private float lifetime = 3f;

        public override bool Execute(GameObject owner, ItemInstance item)
        {
            if (vfxPrefab == null)
                return false;

            Transform ownerTransform = owner.transform;
            Vector3 position = ownerTransform.TransformPoint(positionOffset);
            Quaternion rotation = ownerTransform.rotation * Quaternion.Euler(rotationEuler);

            GameObject instance = UnityEngine.Object.Instantiate(vfxPrefab, position, rotation);

            if (attachToOwner)
                instance.transform.SetParent(ownerTransform, true);

            UnityEngine.Object.Destroy(instance, lifetime);
            return true;
        }
    }
}
