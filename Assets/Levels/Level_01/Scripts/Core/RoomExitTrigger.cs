using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Collider2D))]
    public sealed class RoomExitTrigger : MonoBehaviour
    {
        public DoorController door;
        public RoomSequenceController sequence;
        private bool fired;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (fired || door == null || !door.IsOpen)
                return;

            if (!other.CompareTag("Player"))
                return;

            fired = true;
            if (sequence != null)
                sequence.OnPlayerExitedRoom();
        }
    }
}
