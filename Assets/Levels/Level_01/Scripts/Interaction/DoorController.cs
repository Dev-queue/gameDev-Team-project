using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Distorted.LevelOne
{
    
    public sealed class DoorController : MonoBehaviour
    {
        public Animator animator;
        public Collider2D blockingCollider;
        public string openStateName = "Open";
        public UnityEvent onOpened = new UnityEvent();

        public bool IsOpen { get; private set; }

        public void Open()
        {
            if (IsOpen)
                return;

            IsOpen = true;

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayDoorOpen();

            if (animator != null)
                animator.Play(openStateName, 0, 0f);

            StartCoroutine(OpenRoutine());
        }

        private IEnumerator OpenRoutine()
        {
            yield return new WaitForSeconds(0.3f);

            if (blockingCollider != null)
                blockingCollider.enabled = false;

            yield return new WaitForSeconds(0.7f);
            onOpened.Invoke();
        }
    }
}
