using UnityEngine;

namespace Levels.Level3
{
    // Plays the shared Mira animations and footstep sounds from her movement.
    // The shared controller has no parameters, so states are chosen here.
    [RequireComponent(typeof(Rigidbody2D))]
    public class MiraMotion : MonoBehaviour
    {
        public PlayerControl control;
        public AudioSource footsteps, running, landing;
        public float runSpeed = 4.5f;
        [System.NonSerialized] public bool scripted; // a cutscene is moving Mira
        Animator anim;
        Rigidbody2D body;
        string current;
        bool wasGrounded = true;

        void Start()
        {
            anim = GetComponent<Animator>();
            body = GetComponent<Rigidbody2D>();
        }

        void Update()
        {
            bool grounded = control && control.IsGrounded;
            float speed = Mathf.Abs(body.velocity.x);
            bool moving = speed > 0.25f && (scripted || !(control && control.inputLocked)) && Time.timeScale > 0f;
            string state = !grounded ? "Mira_Jump" : !moving ? "Mira_Idle" : speed > runSpeed ? "Mira_Run" : "Mira_walk";
            if (anim && anim.runtimeAnimatorController && state != current)
            {
                anim.Play(state);
                current = state;
            }
            Loop(footsteps, grounded && moving && speed <= runSpeed);
            Loop(running, grounded && moving && speed > runSpeed);
            if (grounded && !wasGrounded && landing && Time.timeScale > 0f) landing.Play();
            wasGrounded = grounded;
        }

        static void Loop(AudioSource source, bool on)
        {
            if (!source) return;
            if (on && !source.isPlaying) source.Play();
            else if (!on && source.isPlaying) source.Stop();
        }

        void OnDisable()
        {
            Loop(footsteps, false);
            Loop(running, false);
        }
    }
}
