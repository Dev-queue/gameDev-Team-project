using System.Collections;
using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Collider2D))]
    public sealed class FallZone : MonoBehaviour
    {
        private bool fired;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (fired || !other.CompareTag("Player"))
                return;

            fired = true;
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayHazardImpact();
            StartCoroutine(FallRoutine());
        }

        private IEnumerator FallRoutine()
        {
            if (LevelHud.Instance != null)
                LevelHud.Instance.ShowDialogue("The floor gives way...");

            yield return new WaitForSecondsRealtime(0.4f);

            if (LevelHud.Instance != null)
                LevelHud.Instance.Retry();
        }
    }
}
