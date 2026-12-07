using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class VariantSwitcher : MonoBehaviour
    {
        public GameObject first, second;
        public CameraFollow cameraFollow;
        public RoomBounds bounds;
        private bool requested;
        public bool Applied { get; private set; }
        public event Action Swapped;
        public void QueueSecondVariant() => requested = true;

        private void LateUpdate()
        {
            if (!requested || (cameraFollow && cameraFollow.Shows(bounds))) return;
            ApplySecondVariant();
        }

        public void ApplySecondVariant()
        {
            if (Applied) return;

            requested = false;
            if (second) second.SetActive(true);
            if (first) first.SetActive(false);
            Applied = true;
            Swapped?.Invoke();
        }
    }
}
