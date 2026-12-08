using System.Collections;
using UnityEngine;
using Distorted.SystemUI;

namespace Levels.Level6
{
    public sealed class FallingCeiling : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D mira;
        [SerializeField] private SpriteRenderer crackedCeiling, fallingWood, rubble;
        [SerializeField] private Sprite brokenCeiling;
        [SerializeField] private GameplayUiAudio audioPlayer;
        [SerializeField] private AudioClip warningSound, impactSound;
        [SerializeField] private Transform[] splinters;
        [SerializeField] private ParticleSystem warningDust, impactDust;
        [SerializeField] private float warningSeconds = .55f;
        [SerializeField] private float fallSeconds = .48f;
        private bool triggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (triggered || other.attachedRigidbody != mira)
                return;

            triggered = true;
            StartCoroutine(Collapse(other));
        }

        private IEnumerator Collapse(Collider2D playerCollider)
        {
            Vector3 ceilingPosition = crackedCeiling.transform.localPosition;
            Vector2 safePosition = mira.position;
            warningDust.Emit(18);
            if (audioPlayer != null)
                audioPlayer.PlayEffect(warningSound);
            for (float time = 0; time < warningSeconds; time += Time.deltaTime)
            {
                Vector3 shake = Vector3.right * (Mathf.Sin(time * 85f) * .045f);
                crackedCeiling.transform.localPosition = ceilingPosition + shake;
                yield return null;
            }

            crackedCeiling.transform.localPosition = ceilingPosition;
            if (brokenCeiling != null)
                crackedCeiling.sprite = brokenCeiling;
            else
                crackedCeiling.enabled = false;
            fallingWood.gameObject.SetActive(true);
            if (audioPlayer != null)
                audioPlayer.PlayEffect(impactSound);
            foreach (Transform splinter in splinters)
                splinter.gameObject.SetActive(true);
            Vector3 start = fallingWood.transform.position;
            float landing = rubble.transform.position.y + .12f;
            bool hit = false;
            for (float time = 0; time < fallSeconds; time += Time.deltaTime)
            {
                float progress = Mathf.Clamp01(time / fallSeconds);
                fallingWood.transform.position = new Vector3(start.x, Mathf.Lerp(start.y, landing, progress * progress), start.z);
                fallingWood.transform.rotation = Quaternion.Euler(0, 0, progress * -24f);
                for (int i = 0; i < splinters.Length; i++)
                {
                    float direction = i == 0 ? -1f : 1f;
                    splinters[i].position = fallingWood.transform.position +
                        new Vector3(direction * (.32f + progress * .62f), -progress * .21f, 0);
                    splinters[i].rotation = Quaternion.Euler(0, 0, direction * progress * 105f);
                }

                if (!hit && fallingWood.bounds.Intersects(playerCollider.bounds))
                {
                    hit = true;
                    mira.velocity = Vector2.zero;
                    mira.position = safePosition;
                }
                yield return null;
            }

            fallingWood.gameObject.SetActive(false);
            foreach (Transform splinter in splinters)
                splinter.gameObject.SetActive(false);
            rubble.gameObject.SetActive(true);
            impactDust.Emit(30);
        }
    }
}
