using Distorted.SystemUI;
using UnityEngine;

namespace Levels.Level3
{
    // Lab 6 PlayerStats: Mira loses health when she is hurt, then she is immune for a
    // moment and her sprite flickers. Her hearts are the shared MiraHealth that the
    // GamePlayHUD shows (and it shows Game Over when they reach zero).
    public class PlayerStats : MonoBehaviour
    {
        public MiraHealth health;
        public AudioSource hurtSound;
        public float flickerDuration = 0.1f;
        public float immunityDuration = 1.5f;
        public bool isImmune = false;

        private float flickerTime = 0f;
        private float immunityTime = 0f;
        private SpriteRenderer sr;

        void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            if (health == null) health = GetComponent<MiraHealth>();
        }

        void Update()
        {
            if (isImmune == true)
            {
                SpriteFlicker();
                immunityTime += Time.deltaTime;
                if (immunityTime >= immunityDuration)
                {
                    isImmune = false;
                    sr.enabled = true;
                }
            }
        }

        void SpriteFlicker()
        {
            if (flickerTime < flickerDuration)
            {
                flickerTime += Time.deltaTime;
            }
            else if (flickerTime >= flickerDuration)
            {
                sr.enabled = !(sr.enabled);
                flickerTime = 0;
            }
        }

        public void TakeDamage(int damage)
        {
            if (isImmune == false)
            {
                health.TakeDamage(damage);
                if (hurtSound != null) hurtSound.Play();
                isImmune = true;
                immunityTime = 0f;
            }
        }
    }
}
