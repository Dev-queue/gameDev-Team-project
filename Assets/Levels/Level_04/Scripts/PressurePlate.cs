using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class PressurePlate : MonoBehaviour
    {
        [SerializeField] private MiraController mira;
        [SerializeField] private HeavyStatue statue;
        [SerializeField] private float horizontalRange = .8f, verticalRange = 1.25f;
        [SerializeField, Min(0f)] private float centerTolerance = .15f;
        public const float OriginalRoomX = -5f;
        public event Action<bool> Changed;
        public bool StatueHolding => statue && statue.LockedPlate == this && statue.Body && statue.Body.gameObject.activeInHierarchy;

        private void Awake()
        {
            if (!transform.parent) return;
            Vector3 local = transform.localPosition;
            local.x = OriginalRoomX;
            transform.localPosition = local;
            var label = transform.parent.Find("Label - PRESSURE PLATE");
            if (label)
            {
                var labelPosition = label.localPosition;
                labelPosition.x = local.x;
                label.localPosition = labelPosition;
            }
        }
        public bool Held { get; private set; }

        private void FixedUpdate()
        {
            if (!StatueHolding && statue && mira && OnPlate(statue.Body, centerTolerance))
                statue.TryLock(this, mira.Body);
            bool held = StatueHolding || (mira && OnPlate(mira.Body, horizontalRange));
            if (held == Held) return;
            Held = held;
            Changed?.Invoke(held);
        }

        private void OnDisable()
        {
            if (!Held) return;
            Held = false;
            Changed?.Invoke(false);
        }

        private bool OnPlate(Rigidbody2D body, float range)
        {
            if (!body || !body.simulated || !body.gameObject.activeInHierarchy) return false;
            Vector2 offset = body.worldCenterOfMass - (Vector2)transform.position;
            return Mathf.Abs(offset.x) <= range && offset.y >= -.1f && offset.y <= verticalRange;
        }
    }
}
