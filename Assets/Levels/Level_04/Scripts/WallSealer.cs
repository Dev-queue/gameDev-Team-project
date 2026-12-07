using System;
using UnityEngine;

namespace Levels.Level4
{
    [DefaultExecutionOrder(10)]
    public sealed class WallSealer : MonoBehaviour
    {
        public Animator miraAnimator;
        public MiraController mira;
        public Transform checkpoint;
        private const float CenterTolerance = .005f;
        private bool started;
        public event Action Sealed;

        private void FixedUpdate()
        {
            if (started || !mira || !mira.Body) return;

            var body = mira.Body;
            float centerX = checkpoint ? checkpoint.position.x : transform.position.x;
            float remaining = centerX - body.position.x;
            if (Mathf.Abs(remaining) > CenterTolerance)
            {
                var velocity = body.velocity;
                float step = velocity.x * Time.fixedDeltaTime;
                if (step * remaining > 0f && Mathf.Abs(step) > Mathf.Abs(remaining))
                    body.velocity = new Vector2(remaining / Time.fixedDeltaTime, velocity.y);
                return;
            }

            started = true;
            mira.enabled = false;
            body.velocity = Vector2.zero;
            body.constraints = RigidbodyConstraints2D.FreezeAll;
            if (miraAnimator)
            {
                miraAnimator.SetFloat("Speed", 0f);
                miraAnimator.SetBool("Pushing", false);
                miraAnimator.SetBool("Airborne", false);
            }
            Sealed?.Invoke();
        }


        public void Open()
        {
            if (!mira) return;
            mira.Body.constraints = RigidbodyConstraints2D.FreezeRotation;
            mira.enabled = true;
        }
    }
}
