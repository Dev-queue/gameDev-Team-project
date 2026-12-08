using UnityEngine;
using Distorted.SystemUI;

namespace Levels.Level6
{
    public sealed class HousePitRespawn : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D mira;
        [SerializeField] private Transform checkpoint;
        [SerializeField] private MiraHealth health;
        [SerializeField] private AudioClip loseHeartSound;
        [SerializeField, Range(0f, 1f)] private float loseHeartVolume = .35f;
        private AudioSource pitAudio;

        private void Awake()
        {
            pitAudio = gameObject.AddComponent<AudioSource>();
            pitAudio.playOnAwake = false;
            pitAudio.spatialBlend = 0f;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.attachedRigidbody != mira)
                return;

            if (mira.TryGetComponent(out BedroomPreviewMovement movement))
                movement.StopMovementSound();
            if (health != null && health.Hearts > 0)
            {
                health.TakeDamage(1);
                if (loseHeartSound != null && PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                    pitAudio.PlayOneShot(loseHeartSound, loseHeartVolume);
            }

            mira.velocity = Vector2.zero;
            mira.position = checkpoint.position;
        }
    }
}
