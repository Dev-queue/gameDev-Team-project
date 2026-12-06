using System;
using UnityEngine;

namespace Levels.Level4
{
    [DefaultExecutionOrder(-100)]
    public sealed class LoopManager : MonoBehaviour
    {
        public RoomBounds[] rooms;
        public Transform target;
        public float roomWidth = 22f;
        public BoxCollider2D continuousFloor;
        private int centerSlot;

        public event Action BeforeRecycle;
        public event Action<Transform> RoomRecycled;
        public event Action<int> LoopCompleted;
        public int LoopCount { get; private set; }

        private void Start()
        {
            if (continuousFloor && rooms != null)
            {
                for (int i = 0; i < rooms.Length; i++)
                {
                    if (rooms[i]) rooms[i].UseContinuousFloor();
                }
            }
            UpdateSlots();
        }

        private void LateUpdate()
        {
            if (!target || rooms == null || rooms.Length < 3) return;
            int slot = Mathf.FloorToInt((target.position.x + roomWidth / 2f) / roomWidth);
            if (slot == centerSlot) return;
            int previous = centerSlot;
            centerSlot = slot;
            BeforeRecycle?.Invoke();
            UpdateSlots();
            if (slot <= previous) return;
            int crossings = Mathf.FloorToInt(slot / 3f) - Mathf.FloorToInt(previous / 3f);
            if (crossings <= 0) return;
            LoopCount += crossings;
            LoopCompleted?.Invoke(LoopCount);
        }

        public RoomBounds RoomAt(float x)
        {
            if (rooms == null) return null;
            for (int i = 0; i < rooms.Length; i++)
            {
                var room = rooms[i];
                if (!room || !room.Room) continue;
                var area = room.Area;
                if (x >= area.min.x && x < area.max.x) return room;
            }
            return null;
        }

        private void UpdateSlots()
        {
            if (rooms == null || rooms.Length < 3) return;
            for (int offset = -1; offset <= 1; offset++)
            {
                var bounds = rooms[((centerSlot+offset) % 3 + 3) % 3];
                if (!bounds || !bounds.Room) continue;
                Transform room = bounds.Room;
                var position = room.position;
                position.x = (centerSlot + offset) * roomWidth;
                if (position == room.position) continue;
                room.position = position;
                RoomRecycled?.Invoke(room);
            }
            if (continuousFloor)
            {
                Vector2 offset = continuousFloor.offset;
                offset.x = centerSlot * roomWidth - continuousFloor.transform.position.x;
                continuousFloor.offset = offset;
                continuousFloor.size = new Vector2(roomWidth * 3f,continuousFloor.size.y);
            }
            Physics2D.SyncTransforms();
        }
    }
}
