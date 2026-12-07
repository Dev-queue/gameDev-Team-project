using UnityEngine;

namespace Levels.Level3
{
    public sealed class PlaygroundRespawnZone : MonoBehaviour
    {
        public PlaygroundStory story;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (story && name == "Left Boundary Reset" && transform.position.x >= story.StartX) return;
            if (story && !other.isTrigger && other.attachedRigidbody == story.playerBody)
                story.Retry("Mira missed the path.");
        }
    }
}
