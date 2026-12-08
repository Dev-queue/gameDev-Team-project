using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Levels.Level5
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float cameraspeed = 5f;

        public float corridorWidth;
        public float corridorStart;
        public float minX;
        public float maxX;
        public float minY;
        public float maxY;

        private Camera sceneCamera;
        private float normalSize;

        private void Awake()
        {
            sceneCamera = GetComponent<Camera>();
            if (sceneCamera != null) normalSize = sceneCamera.orthographicSize;
        }

        private bool snap = true;

        public void SnapToTarget()
        {
            snap = true;
        }

        void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            float left = minX;
            float right = maxX;
            if (corridorWidth > 0f && sceneCamera != null)
            {
                sceneCamera.orthographicSize = Mathf.Min(normalSize, corridorWidth / (2f * sceneCamera.aspect));
                float halfView = sceneCamera.aspect * sceneCamera.orthographicSize;
                left = corridorStart + halfView;
                right = corridorStart + corridorWidth - halfView;
            }

            float x = Mathf.Clamp(target.position.x, left, right);
            float y = Mathf.Clamp(target.position.y, minY, maxY);

            Vector3 targetPosition = new Vector3(x, y, transform.position.z);

            if (snap)
            {
                transform.position = targetPosition;
                snap = false;
                return;
            }

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                cameraspeed * Time.deltaTime
            );
        }
    }
}
