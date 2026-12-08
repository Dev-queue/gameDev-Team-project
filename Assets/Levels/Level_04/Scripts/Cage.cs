using UnityEngine;

namespace Levels.Level4
{
    public sealed class Cage : MonoBehaviour
    {
        public PressurePlate plate;
        public Animator animator;
        public float liftSeconds = .32f;

        private float readyAt;
        private bool isLifted;

        public bool Accessible => plate && plate.StatueHolding && Time.time >= readyAt;

        private void OnEnable()
        {
            if (!plate) return;

            plate.Changed += SetLifted;
            isLifted = plate.Held;
            SetLifted(isLifted);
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

            if (lifted && !isLifted)
            {
                var audio = AudioManager.Instance;
                if (audio) audio.PlayMusicSFX(audio.cageOpen);
            }
            isLifted = lifted;
        }
    }
}
