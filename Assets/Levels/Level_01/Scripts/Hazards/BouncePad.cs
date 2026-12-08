using System.Collections;
using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class BouncePad : MonoBehaviour
    {
        public float launchVelocity = 16f;
        public float forwardBoost = 4f;
        public GameObject dustPuffPrefab;
        [TextArea(1, 3)]
        public string firstBounceMessage = "The old settee gives way beneath me!";

        private float cooldown;
        private bool saidMessage;
        private Vector3 startScale;

        private void Awake()
        {
            startScale = transform.localScale;
        }

        private void Update()
        {
            cooldown -= Time.deltaTime;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (cooldown > 0f)
                return;

            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player == null)
                return;

            cooldown = 0.9f;
            player.Launch(new Vector2(forwardBoost, launchVelocity));
            player.SpawnDust(14);
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayHazardImpact();
            StartCoroutine(SquashRoutine());

            if (!saidMessage && LevelHud.Instance != null)
            {
                saidMessage = true;
                LevelHud.Instance.ShowDialogue(firstBounceMessage);
            }
        }

        private IEnumerator SquashRoutine()
        {
            transform.localScale = new Vector3(startScale.x * 1.08f, startScale.y * 0.75f, startScale.z);
            yield return new WaitForSeconds(0.12f);
            transform.localScale = startScale;
        }

        private void SpawnDust()
        {
            if (dustPuffPrefab == null)
                return;

            GameObject puff = Instantiate(dustPuffPrefab, transform.position, Quaternion.identity);
            ParticleSystem particles = puff.GetComponent<ParticleSystem>();
            if (particles != null)
                particles.Play();
            Destroy(puff, 1.5f);
        }
    }
}
