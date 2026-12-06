using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Distorted.SystemUI
{
    public sealed class GameplayHudPause : MonoBehaviour
    {
        [SerializeField] private Button pauseButton;
        [SerializeField] private Sprite pauseIcon;
        [SerializeField] private Sprite resumeIcon;

        private bool pausedHere;
        private float previousTimeScale;

        private void Start()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("HUD EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }

        public void TogglePause()
        {
            if (pausedHere)
            {
                Resume();
                return;
            }

            if (Time.timeScale <= 0f)
                return;

            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            pausedHere = true;
            pauseButton.image.sprite = resumeIcon;
        }

        private void OnDisable() => Resume();

        private void Resume()
        {
            if (!pausedHere)
                return;

            Time.timeScale = previousTimeScale;
            pausedHere = false;
            if (pauseButton != null)
                pauseButton.image.sprite = pauseIcon;
        }
    }
}
