using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Distorted.SystemUI
{
    public sealed class GameplayHudPause : MonoBehaviour
    {
        [SerializeField] private Button pauseButton;
        [SerializeField] private Sprite pauseIcon, resumeIcon;
        [SerializeField] private GameObject pausePanel, gameOverPanel;
        [SerializeField] private AudioClip gameOverSound;
        private MiraHealth health;
        private GameplayHudPanels panels;
        private bool pausedHere, changingScene;
        private float previousTimeScale;

        public bool IsGameOver => gameOverPanel != null && gameOverPanel.activeSelf;

        private void Start()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("HUD EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }

            panels = GetComponent<GameplayHudPanels>();
            if (pauseButton == null || !pauseButton.gameObject.activeInHierarchy)
                return;

            health = FindObjectOfType<MiraHealth>();
            if (health != null)
            {
                health.HeartsChanged += CheckHealth;
                CheckHealth(health.Hearts);
            }
        }

        public void TogglePause()
        {
            if (IsGameOver || changingScene)
                return;
            if (pausedHere)
            {
                Resume();
                return;
            }
            if (Time.timeScale <= 0f)
                return;

            panels.ClosePanels();
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            pausedHere = true;
            pauseButton.image.sprite = resumeIcon;
            if (pausePanel != null)
                pausePanel.SetActive(true);
        }

        public void OpenPauseSettings()
        {
            if (!pausedHere || IsGameOver)
                return;
            pausePanel.SetActive(false);
            panels.ToggleSettings();
        }

        public void ReturnToPause()
        {
            if (pausedHere && !IsGameOver && pausePanel != null)
                pausePanel.SetActive(true);
        }

        private void LateUpdate()
        {
            if (pausedHere && !changingScene && !IsGameOver && !panels.BlocksGameplay)
                ReturnToPause();
        }

        public void Resume()
        {
            if (!pausedHere || IsGameOver || changingScene)
                return;
            ReleasePause();
        }

        private void CheckHealth(int hearts)
        {
            if (hearts != 0 || gameOverPanel == null || IsGameOver)
                return;
            if (pausePanel != null)
                pausePanel.SetActive(false);
            panels.ClosePanels();
            if (!pausedHere)
                previousTimeScale = Time.timeScale;
            pausedHere = true;
            Time.timeScale = 0f;
            gameOverPanel.SetActive(true);
            GetComponent<GameplayUiAudio>().PlayEffect(gameOverSound);
        }

        public void RestartLevel() => GoToScene(SceneManager.GetActiveScene().path);
        public void OpenMainMenu() => GoToScene("Assets/Shared/Scenes/MainMenu.unity");

        private void GoToScene(string path)
        {
            if (!changingScene)
                StartCoroutine(LoadAfterClick(path));
        }

        private IEnumerator LoadAfterClick(string path)
        {
            changingScene = true;
            yield return new WaitForSecondsRealtime(.14f);
            ReleasePause();
            if (Application.CanStreamedLevelBeLoaded(path))
                SceneManager.LoadScene(path);
#if UNITY_EDITOR
            else
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                    path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            else
                Debug.LogError("Scene is missing from Build Settings: " + path, this);
#endif
            changingScene = false;
        }

        private void OnDisable()
        {
            if (health != null)
                health.HeartsChanged -= CheckHealth;
            ReleasePause();
        }

        private void ReleasePause()
        {
            if (!pausedHere)
                return;
            Time.timeScale = previousTimeScale;
            pausedHere = false;
            if (pausePanel != null)
                pausePanel.SetActive(false);
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
            if (pauseButton != null)
                pauseButton.image.sprite = pauseIcon;
        }
    }
}
