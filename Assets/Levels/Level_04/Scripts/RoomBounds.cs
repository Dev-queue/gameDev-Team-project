using UnityEngine;

namespace Levels.Level4
{
    public sealed class RoomBounds : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D area, floor;

        public Transform Room => transform.parent;
        public Bounds Area => area.bounds;

        public void UseContinuousFloor()
        {
            if (floor)
                floor.enabled = false;
        }

        public bool Contains(Vector2 position)
        {
            if (!area) return false;

            var worldPoint = new Vector3(position.x, position.y, Area.center.z);
            return Area.Contains(worldPoint);
        }
    }
}
