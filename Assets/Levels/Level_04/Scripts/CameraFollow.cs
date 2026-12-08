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

        // The edges of the painted house, so the camera never shows the empty space around it
        // (any screen shape). Infinity means no limit on that side.
        public float viewLeft = float.NegativeInfinity;
        public float viewRight = float.PositiveInfinity;
        public float viewBottom = float.NegativeInfinity;
        public float viewTop = float.PositiveInfinity;

        private void FixedUpdate()
        {
            if (!view || !target) return;

            float viewSize = ViewSize();
            float nextX = Mathf.Lerp(view.transform.position.x, target.position.x, cameraSpeed * Time.fixedDeltaTime);
            float clampX = Mathf.Clamp(nextX, minX, maxX);
            float fixedY = height + .55f * (target.lossyScale.y - 1f);

            float halfWidth = viewSize * view.aspect;
            if (!float.IsInfinity(viewLeft)) clampX = Mathf.Max(clampX, viewLeft + halfWidth);
            if (!float.IsInfinity(viewRight)) clampX = Mathf.Min(clampX, viewRight - halfWidth);
            if (!float.IsInfinity(viewBottom)) fixedY = Mathf.Max(fixedY, viewBottom + viewSize);
            if (!float.IsInfinity(viewTop)) fixedY = Mathf.Min(fixedY, viewTop - viewSize);

            view.orthographicSize = viewSize;
            view.transform.position = new Vector3(clampX, fixedY, -10f);
        }

        private float ViewSize()
        {
            float targetScale = Mathf.Abs(target.lossyScale.y);
            float aspect = Mathf.Max(0.01f, view.aspect);
            float maxSize = 10.5f / Mathf.Max(1f, aspect);
            float viewSize = Mathf.Min(size * targetScale, maxSize);
            if (!float.IsInfinity(viewBottom) && !float.IsInfinity(viewTop))
                viewSize = Mathf.Min(viewSize, (viewTop - viewBottom) / 2f);
            if (!float.IsInfinity(viewLeft) && !float.IsInfinity(viewRight))
                viewSize = Mathf.Min(viewSize, (viewRight - viewLeft) / (2f * aspect));
            return viewSize;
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
