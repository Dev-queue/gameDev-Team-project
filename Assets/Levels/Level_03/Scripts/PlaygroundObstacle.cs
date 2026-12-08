using UnityEngine;

namespace Levels.Level3
{
    // Playground things that hurt Mira only while they move (GDD: "Moving swing: must be
    // avoided when it is moving", "Falling tree branches: Mira must avoid them").
    //  - Swing: swings back and forth from its pivot. One swing slows down and stops.
    //  - FallingBranch: shakes, then falls when Mira walks under the tree (Lab 5: its
    //    Rigidbody2D changes from Kinematic to Dynamic so gravity pulls it down).
    public class PlaygroundObstacle : MonoBehaviour
    {
        public enum Kind { Swing, FallingBranch }
        public Kind kind;
        [TextArea] public string message;

        [Header("Swing")]
        public Transform pivot;
        public float swingAngle = 50f;
        public float swingSpeed = 2.2f;

        [Header("Falling branch")]
        public Rigidbody2D branchBody;
        public float groundY;
        public float shakeTime = 0.6f;
        public AudioSource crack;

        bool moving, slowingDown, dropped, landed;
        float timer, strength;
        Vector3 home;

        public void StartSwinging()
        {
            moving = true;
            strength = 1f;
        }

        public void SlowDown()
        {
            slowingDown = true;
        }

        public void Drop()
        {
            if (dropped) return;
            dropped = true;
            home = branchBody.transform.position;
            timer = 0f;
            if (crack) crack.Play();
        }

        void Update()
        {
            if (Time.timeScale == 0f) return;
            if (kind == Kind.Swing && moving)
            {
                timer += Time.deltaTime;
                if (slowingDown) strength = Mathf.MoveTowards(strength, 0f, Time.deltaTime / 3f);
                pivot.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(timer * swingSpeed) * swingAngle * strength);
                if (strength <= 0f) moving = false;
            }

            if (kind == Kind.FallingBranch && dropped && !landed)
            {
                timer += Time.deltaTime;
                if (timer < shakeTime)
                {
                    branchBody.transform.position = home + (Vector3)(Random.insideUnitCircle * 0.06f);
                }
                else if (branchBody.bodyType == RigidbodyType2D.Kinematic)
                {
                    branchBody.transform.position = home;
                    branchBody.bodyType = RigidbodyType2D.Dynamic;
                    moving = true;
                }
                else if (branchBody.position.y <= groundY)
                {
                    branchBody.bodyType = RigidbodyType2D.Kinematic;
                    branchBody.velocity = Vector2.zero;
                    branchBody.position = new Vector2(branchBody.position.x, groundY);
                    moving = false;
                    landed = true;
                }
            }
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (!moving || other.tag != "Player") return;
            PlaygroundStory story = FindObjectOfType<PlaygroundStory>();
            if (story.Busy || story.stats.isImmune) return;
            story.Hurt(message, false);
            story.PushAway(transform.position.x);
        }
    }
}
