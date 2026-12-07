using UnityEngine;

namespace Levels.Level6
{
    public sealed class BedroomPreviewMovement : MonoBehaviour
    {
        [SerializeField] private float speed = 4.5f;
        [SerializeField] private Vector2 minimum = new Vector2(-7.25f, -3.8f);
        [SerializeField] private Vector2 maximum = new Vector2(7.25f, 0.1f);

        [SerializeField] private Camera followCamera;

        private void LateUpdate()
        {
            if (followCamera == null)
                return;

            Vector3 cameraPosition = followCamera.transform.position;
            cameraPosition.x = transform.position.x;
            followCamera.transform.position = cameraPosition;
        }

        private void Update()
        {
            var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Vector3 position = transform.position + (Vector3)Vector2.ClampMagnitude(input, 1f) * speed * Time.deltaTime;
            position.x = Mathf.Clamp(position.x, minimum.x, maximum.x);
            position.y = Mathf.Clamp(position.y, minimum.y, maximum.y);
            transform.position = position;
        }
    }
}
