using UnityEngine;

namespace Levels.Level4
{
    public sealed class Cage : MonoBehaviour
    {
        [SerializeField] private PressurePlate plate;
        [SerializeField] private Animator animator;
        [SerializeField] private float liftSeconds = .32f;

        private float readyAt;

        public bool Accessible => plate && plate.StatueHolding && Time.time >= readyAt;

        private void OnEnable()
        {
            if (!plate) return;

            plate.Changed += SetLifted;
            SetLifted(plate.Held);
        }

        private void OnDisable()
        {
            if (plate)
                plate.Changed -= SetLifted;
        }

        private void SetLifted(bool lifted)
        {
            readyAt = Time.time + liftSeconds;

            if (animator)
                animator.SetBool("Lifted", lifted);
        }
    }
}
