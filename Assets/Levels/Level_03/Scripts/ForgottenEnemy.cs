using System.Collections;
using UnityEngine;

namespace Levels.Level3
{
    // The Forgotten (sadness). Based on the Lab 6 follower enemy: it moves towards Mira
    // with MoveTowards, slowly. Inside its aura Mira is slowed down, and if it touches
    // her she is captured: she loses a heart and goes back to her checkpoint.
    // The pocket watch holds it still, and the repaired music box makes it retreat.
    public class ForgottenEnemy : MonoBehaviour
    {
        public PlaygroundStory story;
        public float moveSpeed = 2.4f;
        public float auraRadius = 3.5f;
        public SpriteRenderer aura;
        public AudioSource voice; // "Don't leave me..." repeating
        [HideInInspector] public bool frozen;

        private bool following, retreating;
        private SpriteRenderer sr;
        private Animator anim;
        private string current;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            anim = GetComponent<Animator>();
        }

        public void Appear(float x)
        {
            transform.position = new Vector3(x, transform.position.y, transform.position.z);
            gameObject.SetActive(true);
            following = true;
            if (voice) voice.Play();
            StartCoroutine(Fade(0f, 1f, 1f));
        }

        void Update()
        {
            if (!following || retreating) return;
            float distance = story.playerBody.position.x - transform.position.x;
            sr.flipX = distance > 0f; // the artwork looks to the left
            if (voice) voice.volume = Mathf.Clamp01(1f - Mathf.Abs(distance) / 14f);
            if (aura) aura.color = new Color(0.45f, 0.55f, 1f, 0.12f + 0.06f * Mathf.Sin(Time.time * 3f));

            if (frozen || story.Busy)
            {
                anim.speed = frozen ? 0f : 1f;
                return;
            }
            anim.speed = 1f;
            Play(Mathf.Abs(distance) < 2.5f ? "TheForgottenReach" : "TheForgottenAnim");
            Vector3 target = new Vector3(story.playerBody.position.x, transform.position.y, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
        }

        public bool SlowsMira()
        {
            return following && !retreating && !frozen &&
                Mathf.Abs(story.playerBody.position.x - transform.position.x) < auraRadius;
        }

        // Lab 6: touching the enemy costs health.
        void OnTriggerStay2D(Collider2D other)
        {
            if (!following || retreating || frozen || story.Busy) return;
            if (other.tag == "Player")
                story.Hurt("The Forgotten caught Mira.  \"Don't leave me...\"", true);
        }

        // After Mira goes back to a checkpoint, the Forgotten starts again a little behind her.
        public void ResetBehind(float x)
        {
            if (following && !retreating)
                transform.position = new Vector3(x - 10f, transform.position.y, transform.position.z);
        }

        public void Retreat()
        {
            if (!following || retreating) return;
            retreating = true;
            anim.speed = 1f;
            Play("TheForgottenWithdraw");
            StartCoroutine(FadeAway());
        }

        IEnumerator FadeAway()
        {
            float side = story.playerBody.position.x > transform.position.x ? -1f : 1f;
            float startVolume = voice ? voice.volume : 0f;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 3f)
            {
                transform.position += Vector3.right * side * 1.2f * Time.deltaTime;
                sr.color = new Color(1f, 1f, 1f, 1f - t);
                if (aura) aura.color = new Color(0.45f, 0.55f, 1f, 0.15f * (1f - t));
                if (voice) voice.volume = startVolume * (1f - t);
                yield return null;
            }
            following = false;
            gameObject.SetActive(false);
        }

        IEnumerator Fade(float from, float to, float seconds)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                sr.color = new Color(1f, 1f, 1f, Mathf.Lerp(from, to, t));
                yield return null;
            }
            sr.color = new Color(1f, 1f, 1f, to);
        }

        void Play(string state)
        {
            if (state == current) return;
            anim.Play(state);
            current = state;
        }
    }
}
