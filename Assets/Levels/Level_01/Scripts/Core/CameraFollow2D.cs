using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow2D : MonoBehaviour
    {
        public Transform target;
        public bool followTarget = true;
        public Vector2 offset = Vector2.zero;
        public float minX = -100f;
        public float maxX = 100f;
        public float fixedY;
        public float smoothTime = 0.15f;
        public float swayAmplitude;
        public float swaySpeed = 0.7f;
        public float shakeAmplitude = 0.055f;  
        public float shakeSpeed = 1.55f;       

        private Camera cameraComponent;
        private Vector3 velocity;

        private void Awake()
        {
            cameraComponent = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (cameraComponent == null)
                return;

            float halfWidth = cameraComponent.orthographicSize * cameraComponent.aspect;
            float leftLimit = minX + halfWidth;
            float rightLimit = maxX - halfWidth;

            float desiredX;
            if (followTarget && target != null)
                desiredX = target.position.x + offset.x;
            else
                desiredX = transform.position.x;

            if (leftLimit <= rightLimit)
                desiredX = Mathf.Clamp(desiredX, leftLimit, rightLimit);
            else
                desiredX = (minX + maxX) * 0.5f;

            float sway = swayAmplitude > 0f ? Mathf.Sin(Time.time * swaySpeed) * swayAmplitude : 0f;
            float swayY = swayAmplitude > 0f ? Mathf.Sin(Time.time * swaySpeed * 0.5f + 1.4f) * swayAmplitude * 0.45f : 0f;

            float shakeX = shakeAmplitude * Mathf.Sin(Time.time * shakeSpeed + 3.1f);
            float shakeY = shakeAmplitude * 0.55f * Mathf.Cos(Time.time * shakeSpeed * 1.37f + 0.7f);

            Vector3 desired = new Vector3(
                desiredX + sway + shakeX,
                fixedY + offset.y + swayY + shakeY,
                transform.position.z);

            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        }
    }
}
