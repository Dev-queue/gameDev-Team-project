using UnityEngine;

namespace Levels.Level4
{
    public sealed class MiraAnimatorBridge : MonoBehaviour
    {
        [SerializeField] private MiraController controller;
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer visual;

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

        private void Apply(MiraState state, float horizontal)
        {
            if (animator)
            {
                animator.SetFloat("Speed", Mathf.Abs(horizontal));
                animator.SetBool("Airborne", state.Airborne);
                animator.SetBool("Pushing", state.Pushing);
            }

            if (visual && Mathf.Abs(horizontal) > .1f)
                visual.flipX = horizontal < 0;
        }
    }
}
