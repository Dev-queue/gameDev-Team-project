using UnityEngine;

namespace Levels.Level2
{
    // Follows Mira on the X axis inside the current area's limits, with optional screen shake.
    public class Level2CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float smooth = 6f;
        public float minX;
        public float maxX;

        Vector3 basePos;
        bool init;
        float shakeAmount, shakeTime;

        void LateUpdate()
        {
            if (!init) { basePos = transform.position; init = true; }
            if (target != null)
            {
                float x = Mathf.Clamp(target.position.x, minX, maxX);
                Vector3 goal = new Vector3(x, basePos.y, basePos.z);
                basePos = Vector3.Lerp(basePos, goal, smooth * Time.deltaTime);
            }
            Vector3 offset = Vector3.zero;
            if (shakeTime > 0f)
            {
                shakeTime -= Time.deltaTime;
                offset = (Vector3)(Random.insideUnitCircle * shakeAmount * Mathf.Clamp01(shakeTime * 4f));
            }
            transform.position = basePos + offset;
        }

        public void Shake(float amount, float time)
        {
            shakeAmount = shakeTime > 0f ? Mathf.Max(shakeAmount, amount) : amount;
            shakeTime = Mathf.Max(shakeTime, time);
        }

        public void SetBounds(float min, float max, bool snap)
        {
            minX = min;
            maxX = max;
            if (!init) { basePos = transform.position; init = true; }
            if (snap && target != null)
            {
                basePos = new Vector3(Mathf.Clamp(target.position.x, minX, maxX), basePos.y, basePos.z);
                transform.position = basePos;
            }
        }
    }
}
