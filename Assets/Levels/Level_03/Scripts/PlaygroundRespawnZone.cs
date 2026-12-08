using UnityEngine;

namespace Levels.Level3
{
    // A safety net under the whole playground: if Mira ever falls out of the world
    // she is put back at her last checkpoint (Lab 5 respawn).
    public class PlaygroundRespawnZone : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.tag == "Player")
                FindObjectOfType<PlaygroundStory>().RespawnPlayer();
        }
    }
}
