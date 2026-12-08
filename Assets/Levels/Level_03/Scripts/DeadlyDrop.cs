using UnityEngine;

namespace Levels.Level3
{
    // Lab 5 DeadlyDrop: the pond, the electrical wires and the harmful pens.
    // Touching one costs Mira a heart and sends her back to the last checkpoint.
    public class DeadlyDrop : MonoBehaviour
    {
        [TextArea] public string message = "Mira fell into the pond.";

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.tag == "Player")
                FindObjectOfType<PlaygroundStory>().Hurt(message, true);
        }
    }
}
