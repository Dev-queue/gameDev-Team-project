using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Camera))]
    public sealed class SlowMotionZoom : MonoBehaviour
    {
        public Camera targetCamera;
        public CameraFollow2D cameraFollow;
        public float targetSize = 2.4f;
        public float duration = 1.7f;
        public Vector3 focusOffset = new Vector3(0f, 1.2f, -10f);
        public UnityEvent onFinished = new UnityEvent();

        private bool playing;
        private Vector3 startPosition;
        private float startSize;

        private void Awake()
        {
            if (targetCamera == null)
                targetCamera = GetComponent<Camera>();
            if (cameraFollow == null)
                cameraFollow = GetComponent<CameraFollow2D>();
        }

        public void Play(Transform focus)
        {
            if (playing || focus == null)
                return;

            playing = true;
            startPosition = targetCamera.transform.position;
            startSize = targetCamera.orthographicSize;

            if (cameraFollow != null)
                cameraFollow.enabled = false;

            Time.timeScale = 0.25f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;

            StartCoroutine(ZoomRoutine(focus));
        }

        private IEnumerator ZoomRoutine(Transform focus)
        {
            Vector3 targetPosition = focus.position + focusOffset;
            targetPosition.z = startPosition.z;

            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, timer / duration);
                targetCamera.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
                targetCamera.orthographicSize = Mathf.Lerp(startSize, targetSize, t);
                yield return null;
            }

            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
            playing = false;
            onFinished.Invoke();
        }

        private void OnDisable()
        {
            if (!playing)
                return;

            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }
    }
}
