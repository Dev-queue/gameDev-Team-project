using UnityEngine;
using UnityEngine.SceneManagement;

namespace Distorted.SystemUI
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class MainMenuSettingsButton : MonoBehaviour
    {
        [SerializeField] private GameplayHudPanels settings;
        [SerializeField] private bool opensSettings;
        [SerializeField] private string sceneToOpen;
        private SpriteRenderer sprite;
        private GameplayUiAudio menuAudio;
        private Camera menuCamera;
        private bool pressed;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            menuCamera = Camera.main;
            if (menuCamera != null)
                menuCamera.TryGetComponent(out menuAudio);
        }

        private void Update()
        {
            if (settings == null || menuCamera == null || settings.BlocksGameplay)
            {
                pressed = false;
                return;
            }

            if (Input.GetMouseButtonDown(0))
                pressed = IsPointerOverButton();

            if (Input.GetMouseButtonUp(0))
            {
                if (pressed && IsPointerOverButton())
                {
                    if (menuAudio != null)
                        menuAudio.PlayClick();
                    if (opensSettings)
                        settings.ToggleSettings();
                    else if (!string.IsNullOrEmpty(sceneToOpen))
                        SceneManager.LoadScene(sceneToOpen);
                }
                pressed = false;
            }
        }

        private bool IsPointerOverButton()
        {
            Ray ray = menuCamera.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(transform.forward, transform.position);
            if (!plane.Raycast(ray, out float distance))
                return false;

            Vector3 point = ray.GetPoint(distance);
            Bounds bounds = sprite.bounds;
            point.z = bounds.center.z;
            return bounds.Contains(point);
        }
    }
}
