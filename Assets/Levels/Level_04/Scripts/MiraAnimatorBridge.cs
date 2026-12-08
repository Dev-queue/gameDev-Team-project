using UnityEngine;

namespace Levels.Level4
{
    public sealed class MiraAnimatorBridge : MonoBehaviour
    {
        public MiraController controller;
        public Animator animator;
        public SpriteRenderer visual;

        private void OnEnable()
        {
            if (controller)
                controller.MotionChanged += Apply;
        }

        private void OnDisable()
        {
            if (controller)
                controller.MotionChanged -= Apply;
        }

        private void Apply(bool airborne, bool pushing, float horizontal)
        {
            if (animator)
            {
                animator.SetFloat("Speed", Mathf.Abs(horizontal));
                animator.SetBool("Airborne", airborne);
                animator.SetBool("Pushing", pushing);
            }
            if (Mathf.Abs(horizontal) > .1f) Face(horizontal);
        }

        public void Face(float horizontal)
        {
            if (visual) visual.flipX = horizontal < 0f;
        }
    }
}
