using UnityEngine;
using UnityEngine.SceneManagement;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class MenuSpriteButton : MonoBehaviour
    {
        public enum MenuAction
        {
            Play,
            Quit
        }

        public MenuAction action = MenuAction.Play;

        private SpriteRenderer sprite;
        private Camera menuCamera;
        private bool pressed;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            menuCamera = Camera.main;
        }

        private void Update()
        {
            if (menuCamera == null)
                menuCamera = Camera.main;
            if (menuCamera == null)
                return;

            if (Input.GetMouseButtonDown(0))
                pressed = IsPointerOverSprite();

            if (Input.GetMouseButtonUp(0))
            {
                if (pressed && IsPointerOverSprite())
                    Activate();

                pressed = false;
            }
        }

        public void Activate()
        {
            if (action == MenuAction.Play)
            {
                LevelOneProgress.ResetForNewRun();
                SceneManager.LoadScene("Level1_TheRoom");
            }
            else
            {
                Application.Quit();
            }
        }

        private bool IsPointerOverSprite()
        {
            if (sprite == null)
                return false;

            Ray ray = menuCamera.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(transform.forward, transform.position);
            float distance;
            if (!plane.Raycast(ray, out distance))
                return false;

            Vector3 point = ray.GetPoint(distance);
            Bounds bounds = sprite.bounds;
            point.z = bounds.center.z;
            return bounds.Contains(point);
        }
    }
}
