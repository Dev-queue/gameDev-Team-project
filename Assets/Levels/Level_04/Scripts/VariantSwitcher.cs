using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class VariantSwitcher : MonoBehaviour
    {
        [SerializeField] private GameObject first, second;
        [SerializeField] private CameraFollow cameraFollow;
        [SerializeField] private RoomBounds bounds;
        private bool requested;
        public bool Applied { get; private set; }
        public event Action Swapped;
        public void QueueSecondVariant() => requested = true;

        private void LateUpdate()
        {
            if (!requested || Applied || (cameraFollow && cameraFollow.Shows(bounds))) return;
            if (second) second.SetActive(true);
            if (first) first.SetActive(false);
            Applied = true;
            Swapped?.Invoke();
        }
    }
}
