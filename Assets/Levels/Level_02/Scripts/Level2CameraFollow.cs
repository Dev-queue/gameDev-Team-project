using UnityEngine;

namespace Levels.Level2
{
    //* The camera follows Mira left/right, but never goes past the edges of the current area.
    // *It can also shake (hits, lightning, crash).
    public class Level2CameraFollow : MonoBehaviour
    {
        public Transform target;   // Mira
        public float smooth = 6f;  // bigger = follows faster
        public float minX;         // left edge
        public float maxX;         // right edge

        Vector3 followPos;         // where the camera is without the shake
        float shakeAmount; //*how strong is the shaske
        float shakeTime; //*how long left shaking

        void Awake()
        {
            followPos = transform.position;
        }

        // *LateUpdate runs after Mira moved, so the camera doesn't be too quick
        void LateUpdate()
        {
            float x = Mathf.Clamp(target.position.x, minX, maxX);   //*to follow mira but there are min and max x that it cant pass
            
            Vector3 goal = new Vector3(x, followPos.y, followPos.z);


            followPos = Vector3.Lerp(followPos, goal, smooth * Time.deltaTime);  //*it makes movement smooth not jumpy

            // shake = a small random offset for a short time
            Vector3 offset = Vector3.zero;
            if (shakeTime > 0f) //*now already shaking
            {
                shakeTime -= Time.deltaTime;
                offset = Random.insideUnitCircle * shakeAmount;
            }
            transform.position = followPos + offset;
        }

        public void Shake(float amount, float time) //*other scripts will call this
        {
            shakeAmount = amount; //*shake this hard
            shakeTime = time; //*for thi long
        }

        // Changes the edges (day area / night area). snap = jump there right away.
        public void SetBounds(float min, float max, bool snap)
        {
            minX = min;
            maxX = max;
            if (snap) //*means jump to night dont glide
            {
                followPos = new Vector3(Mathf.Clamp(target.position.x, minX, maxX), followPos.y, followPos.z);
                transform.position = followPos;
            }
        }
    }
}

 