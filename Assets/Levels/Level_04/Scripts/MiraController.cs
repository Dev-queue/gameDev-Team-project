using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class MiraController : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private HeavyStatue statue;
        [SerializeField] private float walkSpeed = 5.5f, pushSpeed = 2.4f, jumpSpeed = 7f;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[8];
        private readonly MiraMovement states = new MiraMovement();
        [SerializeField, Range(.8f, 1.5f)] private float playerSize = 1.25f;
        private float axis;
        private bool jump;
        private Transform walkTarget;
        public Rigidbody2D Body => body;
        public MiraState State => states.Current;
        public float Horizontal => body ? body.velocity.x : 0;
        public event Action<MiraState,float> MotionChanged;

        public float PlayerSize => Mathf.Clamp(playerSize, .8f, 1.5f);
        public float GroundClearance => .57f * PlayerSize + .02f;

        private void Awake()
        {
            transform.localScale = new Vector3(PlayerSize, PlayerSize, 1f);
            if (body) body.position = new Vector2(body.position.x, Mathf.Max(body.position.y, GroundClearance));
        }

        private void Update()
        {
            axis = Input.GetAxisRaw("Horizontal");
            jump |= Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.UpArrow);
        }

        public void WalkTo(Transform destination)
        {
            walkTarget = destination;
            axis = 0f;
            jump = false;
        }

        private void FixedUpdate()
        {
            if (!body) return;
            var filter = new ContactFilter2D { useTriggers = false };
            int count = Physics2D.BoxCast(body.position + Vector2.down * (.58f * PlayerSize),new Vector2(.46f * PlayerSize,.1f),
                0,Vector2.down,filter,hits,.1f);
            bool grounded = false;
            for (int i = 0; i < count; i++)
                grounded |= hits[i].rigidbody != body && hits[i].normal.y > .3f;
            float movement = axis;
            float distance = 0f;
            if (walkTarget)
            {
                distance = walkTarget.position.x - body.position.x;
                movement = Mathf.Abs(distance) > .025f ? Mathf.Sign(distance) : 0f;
            }
            bool jumping = !walkTarget && jump && grounded;
            var state = states.Select(grounded && !jumping,Mathf.Abs(movement) > .1f,statue && statue.CanPush(body.position,movement,PlayerSize));
            float speed = state.HorizontalSpeed(walkSpeed,pushSpeed);
            if (walkTarget) speed = Mathf.Min(speed, Mathf.Abs(distance) / Time.fixedDeltaTime);
            body.velocity = new Vector2(movement * speed,jumping ? jumpSpeed : body.velocity.y);
            jump = false;
            MotionChanged?.Invoke(state,body.velocity.x);
        }

        public void Respawn(Vector2 position)
        {
            if (!body) return;
            body.position = position;
            body.velocity = Vector2.zero;
        }
    }
}
