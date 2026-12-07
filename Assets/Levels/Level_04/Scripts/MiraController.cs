using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class MiraController : MonoBehaviour
    {
        public Rigidbody2D body;
        public HeavyStatue statue;
        public float walkSpeed = 5.5f, pushSpeed = 4.4f, jumpSpeed = 7f;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[8];
        private readonly MiraMovement states = new MiraMovement();
        [Range(.8f, 1.5f)] public float playerSize = 1.25f;
        private float axis;
        private bool jump;
        private bool statuePushPlaying;
        private Transform walkTarget;
        public Rigidbody2D Body => body;
        public MiraState State => states.Current;
        public float Horizontal
        {
            get
            {
                if (body) return body.velocity.x;
                return 0f;
            }
        }
        public event Action<MiraState,float> MotionChanged;

        public float PlayerSize => Mathf.Clamp(playerSize, .8f, 1.5f);
        public float GroundClearance => .57f * PlayerSize + .02f;

        private void Awake()
        {
            transform.localScale = new Vector3(PlayerSize, PlayerSize, 1f);
            if (body) body.position = new Vector2(body.position.x, Mathf.Max(body.position.y, GroundClearance));
        }

        private void OnDisable() => SetStatuePushAudio(false);

        private void SetStatuePushAudio(bool pushing)
        {
            if (pushing == statuePushPlaying) return;
            var audio = AudioManager.Instance;
            if (!audio) return;
            audio.SetStatuePushing(pushing);
            statuePushPlaying = pushing;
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
                movement = 0f;
                if (Mathf.Abs(distance) > .025f) movement = Mathf.Sign(distance);
            }
            bool jumping = !walkTarget && jump && grounded;
            var state = states.Select(grounded && !jumping,Mathf.Abs(movement) > .1f,statue && statue.CanPush(body.position,movement,PlayerSize));
            float speed = state.HorizontalSpeed(walkSpeed,pushSpeed);
            if (walkTarget) speed = Mathf.Min(speed, Mathf.Abs(distance) / Time.fixedDeltaTime);
            float verticalSpeed;
            if (jumping) verticalSpeed = jumpSpeed;
            else verticalSpeed = body.velocity.y;
            body.velocity = new Vector2(movement * speed, verticalSpeed);
            jump = false;
            SetStatuePushAudio(state.Pushing);
            MotionChanged?.Invoke(state,body.velocity.x);
        }

        public void Respawn(Vector2 position)
        {
            if (!body) return;
            SetStatuePushAudio(false);
            body.position = position;
            body.velocity = Vector2.zero;
        }
    }
}
