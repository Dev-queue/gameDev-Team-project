using UnityEngine;

namespace Levels.Level2
{
    // One script for every simple trigger zone in the level.
    public class Level2Trigger : MonoBehaviour
    {
        public enum Kind { Checkpoint, FallZone, Bracelet, PaperAirplane, NightStart, DrawingPiece, MemoryFragment, ToyHeartgun, PocketWatch }
        public Kind kind;
        [TextArea] public string message;

        Vector3 startPos;
        bool used;
        float nextGlint;

        bool IsCollectible { get { return kind != Kind.Checkpoint && kind != Kind.FallZone && kind != Kind.NightStart; } }

        void Awake() { startPos = transform.position; }

        void Update()
        {
            // pickups gently float
            if (!IsCollectible) return;
            transform.position = startPos + new Vector3(0f, Mathf.Sin(Time.time * 2.5f + startPos.x) * 0.12f, 0f);
            if (Time.time > nextGlint && Level2FX.Instance != null)
            {
                nextGlint = Time.time + Random.Range(0.6f, 1.4f);
                Color c = kind == Kind.MemoryFragment ? new Color(1f, 0.7f, 0.8f) : new Color(1f, 0.9f, 0.6f);
                Level2FX.Instance.Sparkle(transform.position + (Vector3)(Random.insideUnitCircle * 0.3f), c, 3);
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<Level2PlayerMovement>();
            if (player == null) return;
            var m = Level2Manager.Instance;

            switch (kind)
            {
                case Kind.Checkpoint:
                    player.SetCheckpoint(transform.position);
                    if (!used && !string.IsNullOrEmpty(message)) m.ShowMessage(message, 2.5f);
                    used = true;
                    break;
                case Kind.FallZone:
                    m.PlayerHurt("Mira fell...");
                    break;
                case Kind.Bracelet:
                    player.Heal(1);
                    m.ShowMessage(message, 3f);
                    m.Collected(this);
                    break;
                case Kind.PaperAirplane:
                    player.StartBoost(5f);
                    m.ShowMessage(message, 2.5f);
                    m.Collected(this);
                    break;
                case Kind.NightStart:
                    if (!used) { used = true; m.StartNight(message); }
                    break;
                case Kind.MemoryFragment:
                    if (!used) { used = true; m.FragmentFound(this); }
                    break;
                case Kind.ToyHeartgun:
                    if (!used) { used = true; player.GetComponent<Level2Tools>().GiveGun(); m.Claim(this, message, new Color(1f, 0.55f, 0.7f)); }
                    break;
                case Kind.PocketWatch:
                    if (!used) { used = true; player.GetComponent<Level2Tools>().GiveWatch(); m.Claim(this, message, new Color(1f, 0.82f, 0.4f)); }
                    break;
                case Kind.DrawingPiece:
                    if (!used) { used = true; m.LevelComplete(message); gameObject.SetActive(false); }
                    break;
            }
        }

        public void ResetTrigger()
        {
            used = false;
            transform.position = startPos;
            gameObject.SetActive(true);
        }
    }
}
