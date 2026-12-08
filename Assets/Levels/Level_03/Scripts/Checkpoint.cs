using UnityEngine;

namespace Levels.Level3
{
    // Lab 5 Checkpoint: when Mira passes it, it becomes the Level Manager's current checkpoint.
    public class Checkpoint : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.tag == "Player")
                FindObjectOfType<PlaygroundStory>().CurrentCheckpoint = this.gameObject;
        }
    }
}
