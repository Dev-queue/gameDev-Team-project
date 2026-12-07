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
        public void Click()
        {
            if (settings == null || settings.BlocksGameplay)
                return;

            Camera camera = Camera.main;
            if (camera != null && camera.TryGetComponent(out GameplayUiAudio audio))
                audio.PlayClick();

            if (opensSettings)
                settings.ToggleSettings();
            else if (!string.IsNullOrEmpty(sceneToOpen))
                SceneManager.LoadScene(sceneToOpen);
        }
    }
}
