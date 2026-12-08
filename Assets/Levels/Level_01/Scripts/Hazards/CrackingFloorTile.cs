using System.Collections;
using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class CrackingFloorTile : MonoBehaviour
    {
        public float breakDelay = 0.55f;
        public GameObject revealObject;
        public GameObject dustPuffPrefab;

        private Collider2D tileCollider;
        private SpriteRenderer tileRenderer;
        private Vector3 startPosition;
        private bool breaking;
        private bool broken;

        private void Awake()
        {
            tileCollider = GetComponent<Collider2D>();
            tileRenderer = GetComponent<SpriteRenderer>();
            startPosition = transform.localPosition;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (breaking || broken)
                return;

            if (!collision.collider.CompareTag("Player"))
                return;

            breaking = true;
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayHazardImpact();
            StartCoroutine(BreakRoutine());
        }

        private IEnumerator BreakRoutine()
        {
            float timer = 0f;
            while (timer < breakDelay)
            {
                timer += Time.deltaTime;
                transform.localPosition = startPosition + (Vector3)(Random.insideUnitCircle * 0.035f);
                yield return null;
            }

            transform.localPosition = startPosition;
            broken = true;

            if (tileCollider != null)
                tileCollider.enabled = false;
            if (tileRenderer != null)
                tileRenderer.enabled = false;

            if (revealObject != null)
                revealObject.SetActive(true);

            SpawnDust();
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
