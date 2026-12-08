using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    public sealed class PlayerController2D : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 5.5f;
        public float runSpeed = 7.5f;
        public float jumpSpeed = 12f;
        public float gravityScale = 3.2f;
        public float groundCheckRadius = 0.16f;
        public LayerMask groundMask;

        [Header("Visuals")]
        public SpriteRenderer spriteRenderer;
        public Animator animator;
        public Sprite idleSprite;
        public GameObject dustPuffPrefab;

        private Rigidbody2D body;
        private CapsuleCollider2D capsule;
        private bool isGrounded;
        private bool controlLocked;
        private bool captured;
        private bool jumpRequested;
        private bool facingRight = true;
        private bool animatorHasParameters;
        private float stunTimer;
        private float footstepTimer;
        private float lastVerticalSpeed;
        private int lightZoneCount;

        private const string WalkState = "Mira-walking";
        private const string RunState = "Mira-runing";
        private const string JumpState = "Mira-jump";
        private string currentAnimation;

        public bool IsCaptured { get { return captured; } }
        public bool IsGrounded { get { return isGrounded; } }
        public bool IsInLightZone { get { return lightZoneCount > 0; } }
        public bool IsControlLocked { get { return controlLocked; } }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            capsule = GetComponent<CapsuleCollider2D>();

            body.gravityScale = gravityScale;
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            animatorHasParameters = HasAnimatorParameter("isGrounded") &&
                                    HasAnimatorParameter("isRunning") &&
                                    HasAnimatorParameter("speed");

            if (!animatorHasParameters)
                ShowIdleFallback();
        }

        private bool HasAnimatorParameter(string parameterName)
        {
            if (animator == null || animator.runtimeAnimatorController == null)
                return false;

            AnimatorControllerParameter[] parameters = animator.parameters;
            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].name == parameterName)
                    return true;
            }

            return false;
        }

        private void Update()
        {
            CheckGround();

            if (transform.position.y < -9f && LevelHud.Instance != null)
            {
                SetFootstepAudio(false, false);
                if (LevelOneAudio.Instance != null)
                    LevelOneAudio.Instance.PlayHazardImpact();
                LevelHud.Instance.Retry();
                return;
            }

            if (captured)
            {
                SetFootstepAudio(false, false);
                UpdateAnimation(0f, false);
                return;
            }

            if (stunTimer > 0f)
            {
                stunTimer -= Time.deltaTime;
                if (stunTimer <= 0f)
                    controlLocked = false;
            }

            bool blocked = LevelHud.Instance != null && LevelHud.Instance.BlocksGameplay;
            float horizontal = 0f;
            bool running = false;

            if (!controlLocked && !blocked)
            {
                horizontal = Input.GetAxisRaw("Horizontal");
                running = Input.GetKey(KeyCode.LeftShift);

                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                    jumpRequested = true;

                if (horizontal > 0.01f)
                    facingRight = true;
                else if (horizontal < -0.01f)
                    facingRight = false;
            }

            Move(horizontal, blocked);
            UpdateAnimation(horizontal, running);
            UpdateDust(horizontal);

            bool moving = isGrounded &&
                          Mathf.Abs(body.velocity.x) > 0.1f &&
                          !controlLocked &&
                          !blocked;
            SetFootstepAudio(moving, running && moving);

            lastVerticalSpeed = body.velocity.y;
        }

        private void Move(float horizontal, bool blocked)
        {
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            float targetX = blocked || controlLocked ? 0f : horizontal * speed;

            body.velocity = new Vector2(targetX, body.velocity.y);

            if (jumpRequested && isGrounded && !controlLocked && !blocked)
            {
                body.velocity = new Vector2(body.velocity.x, jumpSpeed);
                SpawnDust(8);
                if (LevelOneAudio.Instance != null)
                    LevelOneAudio.Instance.PlayJump();
            }

            jumpRequested = false;
        }

        private void CheckGround()
        {
            Vector2 feet = transform.position + Vector3.down * 0.06f;
            bool groundedNow = Physics2D.OverlapCircle(feet, groundCheckRadius, groundMask) != null;

            if (groundedNow && !isGrounded && lastVerticalSpeed < -1f)
            {
                SpawnDust(10);
                if (LevelOneAudio.Instance != null)
                    LevelOneAudio.Instance.PlayLanding();
            }

            isGrounded = groundedNow;
        }

        private void UpdateAnimation(float horizontal, bool running)
        {
            if (spriteRenderer != null)
                spriteRenderer.flipX = !facingRight; 

            if (animator == null)
                return;

            if (!animator.enabled)
                animator.enabled = true;

            if (animatorHasParameters)
            {
                
                float speed01 = captured ? 0f : Mathf.Abs(body.velocity.x) / Mathf.Max(0.01f, walkSpeed);
                animator.SetBool("isGrounded", isGrounded);
                animator.SetBool("isRunning", running && speed01 > 0.05f);
                animator.SetFloat("speed", captured ? 0f : speed01);
                animator.speed = 1f;
                return;
            }

            UpdateAnimationFallback(horizontal);
        }

        private void UpdateAnimationFallback(float horizontal)
        {
            if (captured)
            {
                ShowIdleFallback();
                return;
            }

            if (!isGrounded)
            {
                PlayStateFallback(JumpState);
                return;
            }

            if (Mathf.Abs(horizontal) > 0.01f && !controlLocked)
                PlayStateFallback(Input.GetKey(KeyCode.LeftShift) ? RunState : WalkState);
            else
                ShowIdleFallback();
        }

        private void PlayStateFallback(string stateName)
        {
            if (animator == null)
                return;

            if (!animator.enabled)
                animator.enabled = true;

            if (currentAnimation == stateName)
                return;

            currentAnimation = stateName;
            animator.Play(stateName, 0, 0f);
        }

        private void ShowIdleFallback()
        {
            if (currentAnimation == "Idle")
                return;

            currentAnimation = "Idle";

            if (animator != null)
                animator.enabled = false;
            if (spriteRenderer != null && idleSprite != null)
                spriteRenderer.sprite = idleSprite;
        }

        private void SetFootstepAudio(bool moving, bool running)
        {
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.SetFootsteps(moving, running);
        }

        private void UpdateDust(float horizontal)
        {
            if (!isGrounded || Mathf.Abs(horizontal) < 0.01f || controlLocked)
                return;

            footstepTimer -= Time.deltaTime;
            if (footstepTimer > 0f)
                return;

            footstepTimer = Input.GetKey(KeyCode.LeftShift) ? 0.22f : 0.32f;
            SpawnDust(3);

            if (lastVerticalSpeed < -7f)
                SpawnDust(10);
        }

        public void SpawnDust(int amount)
        {
            if (dustPuffPrefab == null)
                return;

            GameObject puff = Instantiate(dustPuffPrefab, transform.position + Vector3.up * 0.12f, Quaternion.identity);
            ParticleSystem particles = puff.GetComponent<ParticleSystem>();
            if (particles != null)
            {
                ParticleSystem.EmissionModule emission = particles.emission;
                emission.SetBursts(new ParticleSystem.Burst[]
                {
                    new ParticleSystem.Burst(0f, (short)Mathf.Max(1, amount))
                });
                particles.Play();
            }

            Destroy(puff, 1.5f);
        }

        public void Stun(float seconds, Vector2 knockback)
        {
            if (captured)
                return;

            controlLocked = true;
            stunTimer = seconds;
            body.velocity = knockback;
            SetFootstepAudio(false, false);
            SpawnDust(12);
        }

        public void SetControlLocked(bool locked)
        {
            controlLocked = locked;
            if (locked)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                SetFootstepAudio(false, false);
            }
        }

        public void Launch(Vector2 velocity)
        {
            body.velocity = velocity;
        }

        public void Capture(Transform shadow)
        {
            if (captured)
                return;

            captured = true;
            controlLocked = true;
            body.velocity = Vector2.zero;
            body.bodyType = RigidbodyType2D.Kinematic;
            SetFootstepAudio(false, false);

            if (shadow != null)
                facingRight = shadow.position.x > transform.position.x;

            if (!animatorHasParameters)
                ShowIdleFallback();

            if (LevelHud.Instance != null)
                LevelHud.Instance.ShowCapture();
        }

        public void AddLightZone()
        {
            lightZoneCount++;
        }

        public void RemoveLightZone()
        {
            lightZoneCount = Mathf.Max(0, lightZoneCount - 1);
        }

        private void OnDisable()
        {
            SetFootstepAudio(false, false);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + Vector3.down * 0.06f, groundCheckRadius);
        }
    }
}
