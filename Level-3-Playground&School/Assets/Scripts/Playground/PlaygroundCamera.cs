using UnityEngine;

namespace Levels.Level3
{
    public sealed class PlaygroundCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float minimumX = 0f;
        [SerializeField] private float maximumX = 85f;
        [SerializeField] private float lookAhead = 2f;

        private void LateUpdate()
        {
            if (target == null)
                return;

            var position = transform.position;
            position.x = Mathf.Clamp(target.position.x + lookAhead, minimumX, maximumX);
            transform.position = position;
        }
    }
}
