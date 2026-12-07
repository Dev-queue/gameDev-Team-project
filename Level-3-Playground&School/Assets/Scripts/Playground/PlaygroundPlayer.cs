using UnityEngine;

namespace Levels.Level3
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class PlaygroundPlayer : MonoBehaviour
    {
        [SerializeField] private float speed = 6f;
        [SerializeField] private float jumpSpeed = 10f;
        [SerializeField] private LayerMask groundLayers = 1;
        private Rigidbody2D body;
        private BoxCollider2D feet;
        private Animator animator;
        private SpriteRenderer sprite;
        private Vector2 spawn;
        private float horizontal;
        private bool jumpRequested;
        private string animationState;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            feet = GetComponent<BoxCollider2D>();
            animator = GetComponent<Animator>();
            sprite = GetComponent<SpriteRenderer>();
            spawn = body.position;
        }

        private void Update()
        {
            horizontal = Input.GetAxisRaw("Horizontal");
            jumpRequested |= Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.UpArrow);
            if (horizontal != 0 && sprite != null)
                sprite.flipX = horizontal < 0;

        }

        private void FixedUpdate()
        {
            body.velocity = new Vector2(horizontal * speed, body.velocity.y);
            if (jumpRequested)
                TryJump();
            jumpRequested = false;
            UpdateAnimation();
        }

        private void UpdateAnimation()
        {
            if (animator == null)
                return;

            var next = !IsGrounded() || body.velocity.y > 0.05f ? "Mira_Jump"
                : Mathf.Abs(horizontal) > 0 ? "Mira_walk" : "Mira_Idle";
            if (animationState == next)
                return;
            animationState = next;
            animator.Play(next, 0, 0f);
        }

        public bool TryJump()
        {
            if (body.velocity.y > 0.05f || !IsGrounded())
                return false;

            body.velocity = new Vector2(body.velocity.x, jumpSpeed);
            return true;
        }

        private bool IsGrounded()
        {
            var bounds = feet.bounds;
            var center = new Vector2(bounds.center.x, bounds.min.y - 0.04f);
            var size = new Vector2(bounds.size.x * 0.85f, 0.09f);
            var contact = new ContactFilter2D { useTriggers = false };
            contact.SetLayerMask(groundLayers);
            return Physics2D.OverlapBox(center, size, 0f, contact, groundHits) > 0;
        }

        private readonly Collider2D[] groundHits = new Collider2D[1];

        public void Respawn()
        {
            body.position = spawn;
            transform.position = spawn;
            body.velocity = Vector2.zero;
            jumpRequested = false;
        }
    }
}

