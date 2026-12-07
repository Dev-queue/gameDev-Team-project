using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Levels.Level5
{
    public class PlayerControl : MonoBehaviour
    {
        public float moveSpeed = 4f;
        public float runSpeed = 7f;
        public float jumpHeight = 7f;

        public KeyCode Spacebar;
        public KeyCode L;
        public KeyCode R;

        public Transform groundCheck;
        public float groundCheckRadius = 0.15f;
        public LayerMask groundLayer;

        public ReceptionManager reception;
        public WardMapInteraction wardMap;
        public WardEnding wardEnding;
        public bool labAnimator;
        public SpriteRenderer alignedVisual;
        [Min(0f)] public float shoePadding;
        private float feetY;
        [SerializeField] private Distorted.SystemUI.GameplayHudPanels sharedHud;

        public bool LevelModalOpen => (reception != null && !reception.CanInteract) ||
                                   (wardMap != null && wardMap.PopupIsOpen) ||
                                   (wardEnding != null && wardEnding.IsOpen);
        public bool InputLocked => LevelModalOpen || Time.timeScale <= 0f ||
                                   (sharedHud != null && sharedHud.BlocksGameplay);

        private Rigidbody2D rb;
        private readonly Collider2D[] groundContacts = new Collider2D[1];
        private ContactFilter2D groundFilter;
        private Animator anim;
        private SpriteRenderer spriteRenderer;

        private bool grounded;
        private bool chaseActive;

        [SerializeField, Range(0.15f, 1f)] private float slowSpeedMultiplier = 0.7f;
        public bool IsMovementSlowed => slowSources.Count > 0;
        private readonly HashSet<UnityEngine.Object> slowSources =
            new HashSet<UnityEngine.Object>();

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            groundFilter.SetLayerMask(groundLayer);
            groundFilter.useTriggers = false;
            anim = GetComponent<Animator>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (alignedVisual != null)
            {
                var bodyCollider = GetComponent<BoxCollider2D>();
                feetY = bodyCollider.offset.y - bodyCollider.size.y * 0.5f;
                spriteRenderer.forceRenderingOff = true;
                AlignSprite();
            }
        }

        void Update()
        {
            bool locked = InputLocked;
            float direction = 0f;
            if (!locked)
            {
                if (Input.GetKey(L)) direction = -1f;
                else if (Input.GetKey(R)) direction = 1f;
            }

            ApplyMovement(direction, !locked && Input.GetKeyDown(Spacebar));
        }

        private void ApplyMovement(float direction, bool jumpPressed)
        {
            grounded = rb.velocity.y <= 0.05f &&
                       Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundFilter, groundContacts) > 0;

            float speed = chaseActive ? runSpeed : moveSpeed;
            if (IsMovementSlowed) speed *= slowSpeedMultiplier;

            rb.velocity = new Vector2(direction * speed, rb.velocity.y);
            if (direction != 0f) spriteRenderer.flipX = direction < 0f;

            if (jumpPressed && grounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
                grounded = false;
            }

            anim.SetFloat(labAnimator ? "speed" : "Speed", Mathf.Abs(rb.velocity.x));
            anim.SetFloat(labAnimator ? "yVelocity" : "Height", rb.velocity.y);
            anim.SetBool(labAnimator ? "isGrounded" : "Grounded", grounded);
            anim.SetBool(labAnimator ? "chaseActive" : "ChaseActive", chaseActive);
        }

        private void LateUpdate()
        {
            if (alignedVisual != null) AlignSprite();
        }

        private void AlignSprite()
        {
            alignedVisual.sprite = spriteRenderer.sprite;
            alignedVisual.flipX = spriteRenderer.flipX;
            if (alignedVisual.sprite == null) return;
            alignedVisual.transform.localPosition = new Vector3(0f, feetY - alignedVisual.sprite.bounds.min.y - shoePadding, 0f);
        }

        public void StartChase()
        {
            chaseActive = true;
        }

        public void EndChase()
        {
            chaseActive = false;
        }

        public void SetEnemySlow(EnemyChase enemy, bool active) => SetMovementSlow(enemy, active);

        public void SetMovementSlow(UnityEngine.Object source, bool active)
        {
            bool wasSlowed = IsMovementSlowed;
            if (active) slowSources.Add(source);
            else slowSources.Remove(source);

            if (rb == null || wasSlowed == IsMovementSlowed) return;
            float multiplier = IsMovementSlowed ? slowSpeedMultiplier : 1f / slowSpeedMultiplier;
            rb.velocity = new Vector2(rb.velocity.x * multiplier, rb.velocity.y);
        }

        public void SetChaseActive(bool active)
    {
        chaseActive = active;
    }
    }
}
