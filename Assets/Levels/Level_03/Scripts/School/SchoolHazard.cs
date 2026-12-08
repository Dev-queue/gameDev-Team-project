using UnityEngine;

namespace Levels.Level3
{
    // Broken floor (a pit Mira can fall into) and other things that cost a heart.
    public class SchoolHazard : MonoBehaviour
    {
        public SchoolStory story;
        [TextArea] public string message = "Mira fell through the broken floor.";
        public bool sendBackToCheckpoint = true;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (story && !other.isTrigger && other.attachedRigidbody == story.playerBody)
                story.Hurt(message, sendBackToCheckpoint);
        }
    }
}
