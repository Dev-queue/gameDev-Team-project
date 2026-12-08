using UnityEngine;

namespace Levels.Level3
{
    // Mud puddles: Mira should jump over them. Walking through one slows her down,
    // which gives the Forgotten time to catch up.
    public class MudPuddle : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.tag == "Player")
                FindObjectOfType<PlaygroundStory>().inMud = true;
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.tag == "Player")
                FindObjectOfType<PlaygroundStory>().inMud = false;
        }
    }
}
