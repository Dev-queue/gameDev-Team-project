using UnityEngine;

namespace Levels.Level2
{
    // Mira: movement, jumping, sprite animation, hearts, checkpoints and the paper-airplane speed boost.
    [RequireComponent(typeof(Rigidbody2D))]
    public class Level2PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float boostSpeed = 8f;
        public float jumpForce = 10f;

        [Header("Health")]
        public int maxHearts = 3;
        public int Hearts { get; private set; }

        [Header("Animation (sprite frames)")]
        public SpriteRenderer body;
        public Sprite[] idleFrames;
        public Sprite[] walkFrames;
        public Sprite[] runFrames;
        public Sprite[] jumpFrames;      // going up
        public Sprite[] fallFrames;      // coming down
        public float framesPerSecond = 12f;

        public float BoostLeft { get; private set; }
        public bool InLight { get { return lightCount > 0; } }
        [HideInInspector] public int lightCount;
        [HideInInspector] public bool frozen;

        Rigidbody2D rb;
        Collider2D col;
        Vector3 checkpoint;
        float invulnerable;
        float animTime;
        float knockTimer;
        float coyote, jumpBuffer, squash, lastVy, breathing;
        bool wasGrounded;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            Hearts = maxHearts;
            checkpoint = transform.position;
        }

        void Update()
        {
            if (invulnerable > 0f)
            {
                invulnerable -= Time.deltaTime;
                body.enabled = invulnerable <= 0f || Mathf.Repeat(invulnerable, 0.2f) > 0.1f;
            }
            if (BoostLeft > 0f) BoostLeft -= Time.deltaTime;

            bool grounded = IsGrounded();
            float x = frozen ? 0f : Input.GetAxisRaw("Horizontal");

            if (knockTimer > 0f) knockTimer -= Time.deltaTime;
            else rb.velocity = new Vector2(x * (BoostLeft > 0f ? boostSpeed : moveSpeed), rb.velocity.y);

            bool jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

            // landing: dust + squash
            if (grounded && !wasGrounded && lastVy < -4f)
            {
                if (Level2FX.Instance != null) Level2FX.Instance.Dust(transform.position);
                squash = Mathf.Clamp01(-lastVy / 20f);
            }
            wasGrounded = grounded;
            lastVy = rb.velocity.y;

            // forgiving jumps: small grace time after leaving a ledge, and early presses are remembered
            coyote = grounded ? 0.1f : coyote - Time.deltaTime;
            jumpBuffer = jumpPressed ? 0.12f : jumpBuffer - Time.deltaTime;
            if (!frozen && jumpBuffer > 0f && coyote > 0f)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpBuffer = 0f;
                coyote = 0f;
                squash = -0.6f;   // stretch
                if (Level2FX.Instance != null) Level2FX.Instance.Dust(transform.position);
            }
            squash = Mathf.MoveTowards(squash, 0f, Time.deltaTime * 4f);
            body.transform.localScale = new Vector3(1f + squash * 0.25f - breathing * 0.5f, 1f - squash * 0.25f + breathing, 1f);

            if (x != 0f) body.flipX = x < 0f;
            Animate(x, grounded);
        }

        void Animate(float x, bool grounded)
        {
            animTime += Time.deltaTime * framesPerSecond;
            Sprite[] set;
            bool idle = false;
            if (!grounded) set = (rb.velocity.y > 0f || fallFrames == null || fallFrames.Length == 0) ? jumpFrames : fallFrames;
            else if (Mathf.Abs(x) > 0.01f) set = BoostLeft > 0f ? runFrames : walkFrames;
            else { set = idleFrames; idle = true; }
            if (set != null && set.Length > 0) body.sprite = set[(int)animTime % set.Length];
            breathing = idle ? Mathf.Sin(Time.time * 2.4f) * 0.015f : 0f;
        }

        public bool IsGrounded()
        {
            if (rb.velocity.y > 0.1f) return false;
            Bounds b = col.bounds;
            var hits = Physics2D.OverlapBoxAll(new Vector2(b.center.x, b.min.y - 0.05f), new Vector2(b.size.x * 0.9f, 0.1f), 0f);
            foreach (var h in hits)
                if (h != col && !h.isTrigger) return true;
            return false;
        }

        public void SetCheckpoint(Vector3 position) { checkpoint = position; }

        // Loses one heart. Returns true if Mira still has hearts left.
        public bool LoseHeart()
        {
            if (invulnerable > 0f) return true;
            Hearts--;
            invulnerable = 1.5f;
            return Hearts > 0;
        }

        public void RespawnAtCheckpoint()
        {
            transform.position = checkpoint;
            rb.velocity = Vector2.zero;
            knockTimer = 0f;
        }

        public void ResetForNewAttempt(Vector3 start)
        {
            Hearts = maxHearts;
            BoostLeft = 0f;
            invulnerable = 0f;
            body.enabled = true;
            checkpoint = start;
            RespawnAtCheckpoint();
        }

        public void Knockback(Vector2 from, float force)
        {
            float dir = Mathf.Sign(transform.position.x - from.x);
            if (dir == 0f) dir = -1f;
            rb.velocity = new Vector2(dir * force, 5f);
            knockTimer = 0.35f;
        }

        public void Heal(int amount) { Hearts = Mathf.Min(maxHearts, Hearts + amount); }
        public void StartBoost(float seconds) { BoostLeft = seconds; }
    }
}
