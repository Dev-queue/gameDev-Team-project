using UnityEngine;

namespace Levels.Level3
{
    public sealed class PlaygroundRespawnZone : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlaygroundPlayer>();
            if (player != null)
                player.Respawn();
        }
    }
}
