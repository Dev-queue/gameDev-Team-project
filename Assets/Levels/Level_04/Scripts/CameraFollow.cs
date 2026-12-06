using UnityEngine;

namespace Levels.Level4
{
    public sealed class CameraFollow : MonoBehaviour
    {
        public Camera view;
        public Transform target;
        public float height = 1.25f;
        public float size = 4.4f;
        [Min(0f)] public float cameraSpeed = 12f;
        public float minX = float.NegativeInfinity;
        public float maxX = float.PositiveInfinity;

        private void FixedUpdate()
        {
            if (!view || !target) return;

            float nextX = Mathf.Lerp(view.transform.position.x, target.position.x, cameraSpeed * Time.fixedDeltaTime);
            float clampX = Mathf.Clamp(nextX, minX, maxX);
            float fixedY = height + .55f * (target.lossyScale.y - 1f);

            view.orthographicSize = ViewSize();
            view.transform.position = new Vector3(clampX, fixedY, -10f);
        }

        private float ViewSize()
        {
            float targetScale = Mathf.Abs(target.lossyScale.y);
            float maxSize = 10.5f / Mathf.Max(1f, view.aspect);
            return Mathf.Min(size * targetScale, maxSize);
        }

        public bool Shows(RoomBounds room)
        {
            if (!view || !target || !room) return false;

            Bounds area = room.Area;
            float halfWidth = area.extents.x + ViewSize() * view.aspect;
            float cameraDistance = Mathf.Abs(area.center.x - view.transform.position.x);
            float targetDistance = Mathf.Abs(area.center.x - Mathf.Clamp(target.position.x, minX, maxX));
            return cameraDistance <= halfWidth || targetDistance <= halfWidth;
        }
    }
}
