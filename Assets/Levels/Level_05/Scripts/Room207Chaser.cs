using UnityEngine;

namespace Levels.Level5
{
    public class Room207Chaser : MonoBehaviour
    {
        public Room207Manager roomManager;
        public Rigidbody2D body;
        public Animator animator;
        public SpriteRenderer spriteRenderer;
        public float chaseSpeed = 4.5f;

        private Rigidbody2D target;
        private bool chasing;

        // Place the Chaser at the left entrance before each attempt.
        public void PlaceAt(Vector2 position)
        {
            StopChase();
            body.position = position;
            spriteRenderer.flipX = false;
        }

        // Follow Mira and play the run animation.
        public void BeginChase(Rigidbody2D mira)
        {
            target = mira;
            chasing = true;
            animator.SetBool("isChasing", true);
        }

        public void StopChase()
        {
            chasing = false;
            body.velocity = Vector2.zero;
            animator.SetBool("isChasing", false);
        }

        private void FixedUpdate()
        {
            if (!chasing || target == null)
            {
                return;
            }

            Vector2 nextPosition = body.position;
            float distanceX = target.position.x - nextPosition.x;

            if (Mathf.Abs(distanceX) > 0.01f)
            {
                spriteRenderer.flipX = distanceX < 0f;
            }

            nextPosition.x = Mathf.MoveTowards(
                nextPosition.x,
                target.position.x,
                chaseSpeed * Time.fixedDeltaTime
            );

            body.MovePosition(nextPosition);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryCapture(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryCapture(other);
        }

        // Only contact with Mira counts as a capture.
        private void TryCapture(Collider2D other)
        {
            if (chasing && target != null && other.attachedRigidbody == target)
            {
                roomManager.CaptureMira();
            }
        }
    }
}
