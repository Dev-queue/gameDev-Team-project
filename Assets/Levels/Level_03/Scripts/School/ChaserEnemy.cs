using System.Collections;
using UnityEngine;

namespace Levels.Level3
{
    // The Chaser (guilt). Based on the Lab 6 FollowerEnemy: it moves left and right
    // towards Mira with MoveTowards and hurts her on contact. Lab 9's bullet idea
    // stuns it, and the pocket watch delays it. It always recovers after 3 seconds.
    public class ChaserEnemy : MonoBehaviour
    {
        public SchoolStory story;
        public float maxSpeed = 4.4f;
        public int damage = 1;
        public float stunSeconds = 3f;
        [Tooltip("Tick if the Chaser artwork looks to the right when flipX is off.")]
        public bool artFacesRight;
        public AudioSource voice;

        SpriteRenderer sr;
        Animator anim;
        bool chasing;
        float stunnedUntil, pausedUntil;
        string current;

        public bool IsChasing { get { return chasing; } }
        public bool IsStunned { get { return Time.time < stunnedUntil; } }

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            anim = GetComponent<Animator>();
        }

        public void Begin(Vector3 position)
        {
            transform.position = position;
            gameObject.SetActive(true);
            chasing = true;
            pausedUntil = Time.time + 0.8f;
            StartCoroutine(Fade(0f, 1f, 0.6f));
            Play("TheChaserIdle");
            if (voice) voice.Play();
        }

        void Update()
        {
            if (!chasing || !story || Time.timeScale == 0f) return;
            Vector2 mira = story.playerBody.position;
            float dx = mira.x - transform.position.x;
            sr.flipX = artFacesRight ? dx < 0 : dx > 0;

            if (IsStunned) { Tint(new Color(0.65f, 0.75f, 1f)); Play("Chaser_Stunned", false); return; }
            Tint(Color.white);
            if (story.WatchActive || Time.time < pausedUntil) { Play("TheChaserIdle"); return; }

            Vector3 goal = new Vector3(mira.x, transform.position.y, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, goal, maxSpeed * Time.deltaTime);
            Play("Chaser_ChaseAndAttack");
        }

        // Lab 6: touching the enemy's trigger costs Mira health.
        void OnTriggerStay2D(Collider2D other)
        {
            if (!chasing || IsStunned || story.WatchActive || Time.time < pausedUntil) return;
            if (other.isTrigger || other.attachedRigidbody != story.playerBody) return;
            pausedUntil = Time.time + 2f; // give Mira a moment to run after a hit
            story.CaughtByChaser(this);
        }

        // Lab 9: the heart shot "damages" the enemy. The Chaser cannot be defeated, only stunned.
        public void Stun()
        {
            if (!chasing) return;
            stunnedUntil = Time.time + stunSeconds;
            pausedUntil = stunnedUntil;
            current = null;
        }

        public void HoldBack(float seconds)
        {
            pausedUntil = Mathf.Max(pausedUntil, Time.time + seconds);
        }

        public void Reposition(float x)
        {
            Vector3 p = transform.position;
            transform.position = new Vector3(x, p.y, p.z);
            HoldBack(1.5f);
        }

        public IEnumerator Vanish()
        {
            chasing = false;
            if (voice) voice.Stop();
            Play("TheChaserIdle");
            yield return Fade(1f, 0f, 0.8f);
            gameObject.SetActive(false);
        }

        IEnumerator Fade(float from, float to, float seconds)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                Color c = sr.color;
                sr.color = new Color(c.r, c.g, c.b, Mathf.Lerp(from, to, t));
                yield return null;
            }
            Color end = sr.color;
            sr.color = new Color(end.r, end.g, end.b, to);
        }

        void Tint(Color color)
        {
            sr.color = new Color(color.r, color.g, color.b, sr.color.a);
        }

        void Play(string state, bool loop = true)
        {
            if (!anim || !anim.runtimeAnimatorController) return;
            if (state != current)
            {
                anim.Play(state, 0, 0f);
                current = state;
                return;
            }
            // The chase clip does not loop on its own, so start it again when it ends.
            if (loop && anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
                anim.Play(state, 0, 0f);
        }
    }
}
