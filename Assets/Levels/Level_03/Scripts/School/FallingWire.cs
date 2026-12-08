using UnityEngine;

namespace Levels.Level3
{
    // Electrical wires hanging from the ceiling. When Mira comes close they spark and
    // shake, then fall. While falling and for a moment on the floor they are live and
    // cost a heart. Mira can dash under them before they land, or wait until they die.
    [RequireComponent(typeof(BoxCollider2D))]
    public class FallingWire : MonoBehaviour
    {
        public SchoolStory story;
        public SpriteRenderer art, spark;
        public AudioSource buzz;
        public float triggerDistance = 4f;
        public float warnSeconds = 0.6f;
        public float fallSpeed = 13f;
        public float floorY = -3f;
        public float liveSeconds = 2f;

        enum State { Hanging, Warning, Falling, Live, Dead }
        State state;
        float stateTime;
        Vector3 artHome, sparkBase;
        AudioClip zap;

        void Start()
        {
            artHome = art.transform.localPosition;
            sparkBase = spark.transform.localScale;
            spark.enabled = false;
            zap = SchoolSounds.Zap();
        }

        void Update()
        {
            if (!story || Time.timeScale == 0f) return;
            stateTime += Time.deltaTime;
            float x = story.playerBody.position.x;
            switch (state)
            {
                case State.Hanging:
                    if (x > transform.position.x - triggerDistance && x < transform.position.x + 1f) Next(State.Warning);
                    break;
                case State.Warning:
                    art.transform.localPosition = artHome + (Vector3)(Random.insideUnitCircle * 0.05f);
                    Spark(0.6f);
                    if (stateTime >= warnSeconds) { art.transform.localPosition = artHome; Next(State.Falling); }
                    break;
                case State.Falling:
                    transform.position += Vector3.down * fallSpeed * Time.deltaTime;
                    Spark(0.8f);
                    if (art.bounds.min.y <= floorY)
                    {
                        transform.position += Vector3.up * (floorY - art.bounds.min.y);
                        if (buzz) buzz.PlayOneShot(zap, 1f);
                        Next(State.Live);
                    }
                    break;
                case State.Live:
                    Spark(1f);
                    if (stateTime >= liveSeconds) Die();
                    break;
            }
        }

        void Next(State next)
        {
            state = next;
            stateTime = 0f;
            if (next == State.Warning && buzz)
            {
                buzz.clip = zap;
                buzz.loop = true;
                buzz.volume = 0.45f;
                buzz.Play();
            }
        }

        void Spark(float strength)
        {
            spark.enabled = Random.value < 0.55f;
            spark.transform.localScale = sparkBase * Random.Range(0.6f, 1.3f) * strength;
            Color c = spark.color;
            spark.color = new Color(c.r, c.g, c.b, Random.Range(0.5f, 1f));
        }

        void Die()
        {
            state = State.Dead;
            spark.enabled = false;
            if (buzz) buzz.Stop();
            art.color = new Color(art.color.r * 0.7f, art.color.g * 0.7f, art.color.b * 0.7f, art.color.a);
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (state != State.Falling && state != State.Live) return;
            if (other.isTrigger || other.attachedRigidbody != story.playerBody) return;
            story.Shocked(transform.position.x);
        }
    }
}
