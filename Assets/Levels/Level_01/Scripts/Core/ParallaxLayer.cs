using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class ParallaxLayer : MonoBehaviour
    {
        public Transform cameraTransform;
        [Range(0f, 1.5f)]
        public float parallaxFactor = 1f;

        private Vector3 startPosition;
        private Vector3 cameraStart;

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;

            startPosition = transform.position;
            if (cameraTransform != null)
                cameraStart = cameraTransform.position;
        }

        private void LateUpdate()
        {
            if (cameraTransform == null)
                return;

            Vector3 delta = cameraTransform.position - cameraStart;
            transform.position = startPosition + new Vector3(delta.x * parallaxFactor, delta.y * parallaxFactor, 0f);
        }
    }
}
