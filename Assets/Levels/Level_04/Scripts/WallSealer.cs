using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class WallSealer : MonoBehaviour
    {
        public Animator miraAnimator;
        public MiraController mira;
        public Transform checkpoint;
        private Vector2 saved;
        private bool started;
        public event Action Sealed;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (started || !mira || other.attachedRigidbody != mira.Body) return;
            started = true;
            if (checkpoint) saved = checkpoint.position;
            else saved = mira.Body.position;
            ResetAttempt();
            mira.enabled = false;
            mira.Body.constraints = RigidbodyConstraints2D.FreezeAll;
            if (miraAnimator)
            {
                miraAnimator.SetFloat("Speed", 0f);
                miraAnimator.SetBool("Pushing", false);
                miraAnimator.SetBool("Airborne", false);
            }
            Sealed?.Invoke();
        }

        public void ResetAttempt() { if (mira) mira.Respawn(saved); }

        public void Open()
        {
            if (!mira) return;
            mira.Body.constraints = RigidbodyConstraints2D.FreezeRotation;
            mira.enabled = true;
        }
    }
}
