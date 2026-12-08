using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class PressurePlate : MonoBehaviour
    {
        public MiraController mira;
        public HeavyStatue statue;
        public float horizontalRange = .8f, verticalRange = 1.25f;
        [Min(0f)] public float centerTolerance = .15f;
        public const float OriginalRoomX = -5f;
        public event Action<bool> Changed;
        public event Action ReleasedByMira;
        private bool miraWasOnPlate;
        private Animator plateAnimator;
        public bool StatueHolding => statue && statue.LockedPlate == this && statue.Body && statue.Body.gameObject.activeInHierarchy;

        private void Awake()
        {
            plateAnimator = GetComponent<Animator>();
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
            bool miraOnPlate = mira && OnPlate(mira.Body, horizontalRange);
            bool releasedByMira = miraWasOnPlate && !miraOnPlate;
            miraWasOnPlate = miraOnPlate;
            bool held = StatueHolding || miraOnPlate;
            if (held == Held) return;
            Held = held;
            if (plateAnimator) plateAnimator.SetBool("Held", Held);
            Changed?.Invoke(held);
            if (!held && releasedByMira) ReleasedByMira?.Invoke();
        }

        private void OnDisable()
        {
            miraWasOnPlate = false;
            if (!Held) return;
            Held = false;
            if (plateAnimator) plateAnimator.SetBool("Held", Held);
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
