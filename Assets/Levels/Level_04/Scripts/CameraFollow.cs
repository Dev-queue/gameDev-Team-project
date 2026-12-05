using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private Transform target;
        [SerializeField] private float height = 1.25f;
        [SerializeField] private float size = 4.4f;

        private void LateUpdate()
        {
            if (!view || !target) return;
            view.orthographicSize = ViewSize;
            view.transform.position = new Vector3(target.position.x,height + .55f * (target.lossyScale.y - 1f),-10);
        }

        private float ViewSize => Mathf.Min(size * (target ? Mathf.Abs(target.lossyScale.y) : 1f), 10.5f / Mathf.Max(1, view.aspect));
        public bool Shows(RoomBounds room)
        {
            if (!view || !target || !room) return false;
            var area = room.Area;
            return Mathf.Abs(area.center.x-target.position.x) <= area.extents.x + ViewSize * view.aspect;
        }
    }
}
