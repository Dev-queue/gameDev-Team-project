using UnityEngine;

namespace Levels.Level3
{
    // Lab 7 item pickup: Mira collects it by touching it, it plays a sound and disappears.
    public class PlaygroundPickup : MonoBehaviour
    {
        public enum Kind { MusicBoxKey, BrokenMusicBox, Mechanism, HeavyObject, Heartgun, HeartBullet, PocketWatch }
        public Kind kind;
        public float bobHeight = 0.1f;
        public SpriteRenderer sparkle;

        private Vector3 startPosition;

        void Start()
        {
            startPosition = transform.position;
        }

        void Update()
        {
            // A gentle float so items are easy to notice in the dark.
            transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * 2.5f) * bobHeight;
            if (sparkle != null)
            {
                Color c = sparkle.color;
                sparkle.color = new Color(c.r, c.g, c.b, 0.35f + 0.3f * Mathf.Sin(Time.time * 4f));
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.tag == "Player")
            {
                FindObjectOfType<PlaygroundStory>().Collect(kind);
                Destroy(gameObject);
            }
        }
    }
}
