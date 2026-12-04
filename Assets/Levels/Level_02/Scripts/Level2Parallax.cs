using UnityEngine;

namespace Levels.Level2
{
    // Moves a background slower than the camera so it feels far away.
    public class Level2Parallax : MonoBehaviour
    {
        public Transform cam;
        public float areaCenterX;
        [Range(0f, 1f)] public float follow = 0.7f;

        void LateUpdate()
        {
            if (cam == null) return;
            Vector3 p = transform.position;
            p.x = areaCenterX + (cam.position.x - areaCenterX) * follow;
            transform.position = p;
        }
    }
}
