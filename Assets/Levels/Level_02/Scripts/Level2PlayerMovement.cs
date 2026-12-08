using UnityEngine;

namespace Levels.Level2   // our team rule, every level has its own namespace so names dont clash
{
    // mira: walking, jumping, hearts, checkpoints and the paper airplane boost
    public class Level2PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;     // normal walking speed
        public float boostSpeed = 8f;    // speed while the paper airplane boost is on
        public float jumpForce = 10f;    // how high she jumps

        [Header("Health")]
        public int maxHearts = 3;
        public int hearts;               // hearts she has right now

        [Header("Animation")]
        public SpriteRenderer body;      // the child object "Sprite" that shows mira's picture
        public Animator anim;


        //they are public so other scripts can see them but hidden in inspector
        [HideInInspector] public float boostTimer;   // seconds of boost left
        [HideInInspector] public bool frozen;        // true = mira cant move (cutscenes, respawn)

        Rigidbody2D rb;          // mira's rigid body
        Collider2D col;          // mira's capsule collider
        Vector3 checkpoint;      // where she respawns
        float hurtTimer;         // after getting hurt she blinks and cant get hurt again for a bit
        float knockTimer;        // while above 0 the car push moves her, not the keyboard
        float groundTimer;       // lets her still jump a tiny moment after walking off an edge
        bool wasGrounded;        // was she on the ground last frame
        float lastYSpeed;        // her up/down speed last frame (to know if she landed hard)

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();   // hold her rigid body
            col = GetComponent<Collider2D>();   // hold her collider
            hearts = maxHearts;                 // start with full hearts
            checkpoint = transform.position;    // first checkpoint = where she starts
        }

        void Update()
        {
            // ---------- blinking after getting hurt ----------
            if (hurtTimer > 0f)
            {
                hurtTimer -= Time.deltaTime;                       // count down
                body.enabled = (int)(hurtTimer * 10f) % 2 == 0;    // picture on/off every 0.1 sec = blinking
                if (hurtTimer <= 0f) body.enabled = true;          // done, show her normally
            }

            if (boostTimer > 0f) boostTimer -= Time.deltaTime;     // boost time counting down

            // ---------- walking ----------
            float x = Input.GetAxisRaw("Horizontal");   // -1 left, 0 nothing, 1 right (A/D or arrows)
            if (frozen) x = 0f;                         // frozen = ignore the keys

            float speed = moveSpeed;
            if (boostTimer > 0f) speed = boostSpeed;    // faster while boosting

            if (knockTimer > 0f) knockTimer -= Time.deltaTime;          // being pushed by a car, wait
            else rb.velocity = new Vector2(x * speed, rb.velocity.y);   // move left/right, keep the y speed as it is

            // face the way she walks
            if (x > 0f) body.flipX = false;
            if (x < 0f) body.flipX = true;

            // ---------- jumping ----------
            bool grounded = IsGrounded();
            if (grounded) groundTimer = 0.1f;          // on ground = she can jump
            else groundTimer -= Time.deltaTime;        // in the air = small extra time to still jump

            bool jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
            if (jumpPressed && groundTimer > 0f && !frozen)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);   // jump = set the up speed
                groundTimer = 0f;                                      // so she cant jump twice
                Level2FX.Instance.Dust(transform.position);            // dust puff at her feet
                Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.jump, 0.7f);
            }

            // ---------- landing (dust + sound) ----------
            // she just touched the ground and she was falling fast = landing
            if (grounded && !wasGrounded && lastYSpeed < -4f)
            {
                Level2FX.Instance.Dust(transform.position);
                Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.land, 0.6f);
            }
            wasGrounded = grounded;          // remember for next frame
            lastYSpeed = rb.velocity.y;      // remember for next frame

            // ---------- animation ----------
            // the script just sends values, the animator window picks which animation plays
            anim.SetFloat("Speed", Mathf.Abs(x));             // walking or not (abs so left is positive too)
            anim.SetFloat("yVelocity", rb.velocity.y);        // going up = jump, going down = fall
            anim.SetBool("isGrounded", grounded);             // on ground or in the air
            anim.SetBool("isRunning", boostTimer > 0f);       // boost = run animation
        }

        // checks if theres anything solid right under her feet
        public bool IsGrounded()
        {
            if (rb.velocity.y > 0.1f) return false;   // going up = not on the ground

            Vector2 feet = new Vector2(col.bounds.center.x, col.bounds.min.y - 0.05f);   // a point just under her feet
            Vector2 size = new Vector2(col.bounds.size.x * 0.9f, 0.1f);                // a thin box as wide as her
            Collider2D[] hits = Physics2D.OverlapBoxAll(feet, size, 0f);              // everything touching that box

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] != col && !hits[i].isTrigger) return true;   // something solid that isnt her = ground
            }
            return false;
        }

        // a checkpoint trigger calls this
        public void SetCheckpoint(Vector3 position)
        {
            checkpoint = position;
        }

        // takes one heart. gives back true if she still has hearts left
        public bool LoseHeart()
        {
            if (hurtTimer > 0f) return true;   // still blinking = cant get hurt
            hearts--;
            hurtTimer = 1.5f;                  // blink for 1.5 sec
            return hearts > 0;
        }

        // back to the last checkpoint
        public void RespawnAtCheckpoint()
        {
            transform.position = checkpoint;
            rb.velocity = Vector2.zero;    // no leftover speed
            knockTimer = 0f;
        }

        // full reset when the level starts again
        public void ResetForNewAttempt(Vector3 start)
        {
            hearts = maxHearts;
            boostTimer = 0f;
            hurtTimer = 0f;
            body.enabled = true;
            checkpoint = start;
            RespawnAtCheckpoint();
        }

        // pushes her away from something (the cars use this)
        public void Knockback(Vector2 from, float force)
        {
            float dir = -1f;
            if (transform.position.x > from.x) dir = 1f;     // push her away from the car side
            rb.velocity = new Vector2(dir * force, 5f);      // sideways push + a small hop
            knockTimer = 0.35f;                              // keyboard waits a bit
        }

        // bracelet calls this
        public void Heal(int amount)
        {
            hearts = Mathf.Min(maxHearts, hearts + amount);   // never more than max hearts
        }

        // paper airplane calls this
        public void StartBoost(float seconds)
        {
            boostTimer = seconds;
        }
    }
}
