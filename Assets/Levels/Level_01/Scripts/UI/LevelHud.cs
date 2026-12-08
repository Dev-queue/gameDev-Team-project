using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Distorted.LevelOne
{
    
    public sealed class LevelHud : MonoBehaviour
    {
        public static LevelHud Instance { get; private set; }

        [Header("General")]
        public Canvas canvas;
        public Image fadeImage;
        public GameObject titleRoot;
        public Text titleText;
        public CanvasGroup titleGroup;

        [Header("Objective and items")]
        public GameObject objectiveRoot;
        public GameObject itemsRoot;       
        public Text objectiveText;
        public Image teddyIcon;
        public Image musicBoxIcon;
        public Image photoIcon;

        [Header("Prompt and dialogue")]
        public GameObject promptRoot;
        public Text promptText;
        public GameObject dialogueRoot;
        public Text dialogueText;
        public CanvasGroup dialogueGroup;

        [Header("Warning")]
        public GameObject warningRoot;
        public Text warningText;
        public CanvasGroup warningGroup;

        [Header("Panels")]
        public GameObject captureRoot;
        public GameObject pauseRoot;
        public GameObject endCardRoot;
        public PuzzlePanelUI puzzlePanel;

        [Header("Hints")]
        public GameObject hintRoot;
        public Text hintText;
        public Text hintCountText;
        [TextArea(1, 3)]
        public string[] hints = new string[0];

        [Header("Audio toggles")]
        public Text musicLabel;
        public Text sfxLabel;

        [Header("Memory flash")]
        public GameObject memoryRoot;
        public Image memoryWhite;
        public Image memoryImage;
        public Text memoryText;

        private readonly Queue<DialogueEntry> dialogueQueue = new Queue<DialogueEntry>();
        private Coroutine dialogueRoutine;
        private Coroutine warningRoutine;
        private Coroutine titleRoutine;
        private Coroutine hintRoutine;
        private bool isTransitioning;
        private bool retrying;
        private bool paused;
        private int hintsRemaining = 3;
        private int hintIndex;

        public int HintsRemaining { get { return hintsRemaining; } }
        public string CurrentHintText { get { return hintText != null ? hintText.text : string.Empty; } }
        public bool IsPaused { get { return paused; } }

        private struct DialogueEntry
        {
            public string text;
            public float duration;
        }

        public bool BlocksGameplay
        {
            get
            {
                return (captureRoot != null && captureRoot.activeSelf) ||
                       (pauseRoot != null && pauseRoot.activeSelf) ||
                       (endCardRoot != null && endCardRoot.activeSelf) ||
                       (puzzlePanel != null && puzzlePanel.IsOpen) ||
                       LevelOneSharedUiBridge.AnySharedBlocksGameplay ||
                       TutorialManager.IsOpen ||
                       isTransitioning;
            }
        }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Confined;

            if (captureRoot != null) captureRoot.SetActive(false);
            if (pauseRoot != null) pauseRoot.SetActive(false);
            if (endCardRoot != null) endCardRoot.SetActive(false);
            if (memoryRoot != null) memoryRoot.SetActive(false);
            if (promptRoot != null) promptRoot.SetActive(false);
            if (dialogueRoot != null) dialogueRoot.SetActive(false);
            if (warningRoot != null) warningRoot.SetActive(false);
            if (titleRoot != null) titleRoot.SetActive(false);
            if (hintRoot != null) hintRoot.SetActive(false);

            hintsRemaining = 3;
            hintIndex = 0;
            UpdateHintCount();
            RefreshAudioLabels();

            if (fadeImage != null)
            {
                fadeImage.gameObject.SetActive(true);
                SetAlpha(fadeImage, 1f);
            }

            RefreshItemIcons();
        }

        private void Update()
        {
            
            if (TutorialManager.IsOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                    TutorialManager.CloseCurrent();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (puzzlePanel != null && puzzlePanel.IsOpen)
                {
                    puzzlePanel.Close();
                    return;
                }

                if (LevelOneSharedUiBridge.Instance != null && LevelOneSharedUiBridge.Instance.SharedBlocksGameplay)
                {
                    LevelOneSharedUiBridge.Instance.ClosePanels();
                    return;
                }

                if (captureRoot != null && captureRoot.activeSelf)
                    return;

                if (endCardRoot != null && endCardRoot.activeSelf)
                    return;

                TogglePause();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (LevelOneSharedUiBridge.Instance != null)
                    LevelOneSharedUiBridge.Instance.ToggleInventory();
                return;
            }

            if (Input.GetKeyDown(KeyCode.R) && captureRoot != null && captureRoot.activeSelf)
                Retry();

            if (Input.GetKeyDown(KeyCode.H) && !BlocksGameplay)
                ShowNextHint();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            Time.timeScale = 1f;
            Cursor.visible = true;
        }

        public void FadeIn()
        {
            if (fadeImage == null)
                return;

            StartCoroutine(FadeInRoutine());
        }

        private IEnumerator FadeInRoutine()
        {
            fadeImage.gameObject.SetActive(true);
            float timer = 0f;
            while (timer < 0.8f)
            {
                timer += Time.unscaledDeltaTime;
                SetAlpha(fadeImage, Mathf.Lerp(1f, 0f, timer / 0.8f));
                yield return null;
            }

            SetAlpha(fadeImage, 0f);
            fadeImage.gameObject.SetActive(false);
        }

        public void FadeOutAndLoad(string sceneName)
        {
            if (isTransitioning)
                return;

            isTransitioning = true;
            StartCoroutine(FadeOutAndLoadRoutine(sceneName));
        }

        private IEnumerator FadeOutAndLoadRoutine(string sceneName)
        {
            if (fadeImage != null)
            {
                fadeImage.gameObject.SetActive(true);
                float timer = 0f;
                while (timer < 0.55f)
                {
                    timer += Time.unscaledDeltaTime;
                    SetAlpha(fadeImage, timer / 0.55f);
                    yield return null;
                }
                SetAlpha(fadeImage, 1f);
            }

            Time.timeScale = 1f;
            if (!string.IsNullOrEmpty(sceneName))
                SceneManager.LoadScene(sceneName);
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        public void ShowPrompt(string text)
        {
            if (promptRoot == null || BlocksGameplay)
                return;

            promptRoot.SetActive(true);
            if (promptText != null)
                promptText.text = text;
        }

        public void HidePrompt()
        {
            if (promptRoot != null)
                promptRoot.SetActive(false);
        }

        public void SetHints(string[] hintTexts)
        {
            hints = hintTexts;
            hintsRemaining = 3;
            hintIndex = 0;
            UpdateHintCount();
        }

        public void ShowNextHint()
        {
            if (hintRoot == null || hintText == null || hints == null || hints.Length == 0)
                return;

            if (hintsRemaining <= 0)
            {
                hintRoot.SetActive(true);
                hintText.text = "No hints left. I have to trust what I know.";
                if (hintRoutine != null)
                    StopCoroutine(hintRoutine);
                hintRoutine = StartCoroutine(HideHintRoutine(2.5f));
                UpdateHintCount();
                return;
            }

            string message = hints[Mathf.Clamp(hintIndex, 0, hints.Length - 1)];
            hintIndex++;
            hintsRemaining--;
            UpdateHintCount();

            hintRoot.SetActive(true);
            hintText.text = message;

            if (hintRoutine != null)
                StopCoroutine(hintRoutine);
            hintRoutine = StartCoroutine(HideHintRoutine(7f));
        }

        private IEnumerator HideHintRoutine(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            if (hintRoot != null)
                hintRoot.SetActive(false);
            hintRoutine = null;
        }

        private void UpdateHintCount()
        {
            if (hintCountText != null)
                hintCountText.text = "Hints " + hintsRemaining + "/3  [H]";
        }

        public void ToggleMusic()
        {
            bool current = LevelOneAudio.Instance != null
                ? LevelOneAudio.Instance.MusicEnabled
                : PlayerPrefs.GetInt("Distorted.Music", 1) == 1;
            SetMusicEnabled(!current);
        }

        public void SetMusicEnabled(bool enabled)
        {
            if (LevelOneAudio.Instance != null)
            {
                LevelOneAudio.Instance.SetMusicEnabled(enabled);
            }
            else
            {
                PlayerPrefs.SetInt("Distorted.Music", enabled ? 1 : 0);
                PlayerPrefs.Save();
            }

            RefreshAudioLabels();
        }

        public void ToggleSfx()
        {
            bool current = LevelOneAudio.Instance != null
                ? LevelOneAudio.Instance.SfxEnabled
                : PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1;
            SetSfxEnabled(!current);
        }

        public void SetSfxEnabled(bool enabled)
        {
            if (LevelOneAudio.Instance != null)
            {
                LevelOneAudio.Instance.SetSfxEnabled(enabled);
            }
            else
            {
                PlayerPrefs.SetInt("Distorted.SoundEffects", enabled ? 1 : 0);
                PlayerPrefs.Save();
            }

            RefreshAudioLabels();
        }

        private void RefreshAudioLabels()
        {
            bool musicOn = LevelOneAudio.Instance != null
                ? LevelOneAudio.Instance.MusicEnabled
                : PlayerPrefs.GetInt("Distorted.Music", 1) == 1;
            bool sfxOn = LevelOneAudio.Instance != null
                ? LevelOneAudio.Instance.SfxEnabled
                : PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1;

            if (musicLabel != null)
                musicLabel.text = musicOn ? "Music: ON" : "Music: OFF";
            if (sfxLabel != null)
                sfxLabel.text = sfxOn ? "SFX: ON" : "SFX: OFF";
        }

        public void ShowDialogue(string message)
        {
            ShowDialogue(message, 2.8f);
        }

        public void ShowDialogue(string message, float duration)
        {
            if (string.IsNullOrEmpty(message) || dialogueRoot == null)
                return;

            if (dialogueQueue.Count > 3)
                return;

            DialogueEntry entry;
            entry.text = message;
            entry.duration = duration;
            dialogueQueue.Enqueue(entry);

            if (dialogueRoutine == null)
                dialogueRoutine = StartCoroutine(DialogueRoutine());
        }

        private IEnumerator DialogueRoutine()
        {
            while (dialogueQueue.Count > 0)
            {
                DialogueEntry entry = dialogueQueue.Dequeue();
                dialogueRoot.SetActive(true);
                if (dialogueText != null)
                    dialogueText.text = entry.text;

                if (dialogueGroup != null)
                    dialogueGroup.alpha = 1f;

                yield return new WaitForSecondsRealtime(entry.duration);
            }

            if (dialogueRoot != null)
                dialogueRoot.SetActive(false);
            dialogueRoutine = null;
        }

        public void ShowWarning(string message, float duration)
        {
            if (warningRoot == null)
                return;

            if (warningRoutine != null)
                StopCoroutine(warningRoutine);

            warningRoutine = StartCoroutine(WarningRoutine(message, duration));
        }

        private IEnumerator WarningRoutine(string message, float duration)
        {
            warningRoot.SetActive(true);
            if (warningText != null)
                warningText.text = message;

            float timer = 0f;
            while (timer < 0.25f)
            {
                timer += Time.unscaledDeltaTime;
                if (warningGroup != null)
                    warningGroup.alpha = timer / 0.25f;
                yield return null;
            }

            if (warningGroup != null)
                warningGroup.alpha = 1f;

            yield return new WaitForSecondsRealtime(duration);

            timer = 0f;
            while (timer < 0.4f)
            {
                timer += Time.unscaledDeltaTime;
                if (warningGroup != null)
                    warningGroup.alpha = 1f - timer / 0.4f;
                yield return null;
            }

            warningRoot.SetActive(false);
            warningRoutine = null;
        }

        public void ShowTitle(string text)
        {
            if (titleRoot == null)
                return;

            if (titleRoutine != null)
                StopCoroutine(titleRoutine);

            if (titleText != null)
                titleText.text = text;

            titleRoutine = StartCoroutine(TitleRoutine());
        }

        private IEnumerator TitleRoutine()
        {
            titleRoot.SetActive(true);

            float timer = 0f;
            while (timer < 0.6f)
            {
                timer += Time.unscaledDeltaTime;
                if (titleGroup != null)
                    titleGroup.alpha = timer / 0.6f;
                yield return null;
            }

            if (titleGroup != null)
                titleGroup.alpha = 1f;

            yield return new WaitForSecondsRealtime(1.4f);

            timer = 0f;
            while (timer < 0.8f)
            {
                timer += Time.unscaledDeltaTime;
                if (titleGroup != null)
                    titleGroup.alpha = 1f - timer / 0.8f;
                yield return null;
            }

            titleRoot.SetActive(false);
            titleRoutine = null;
        }

        public void PlayMemoryFlash(Sprite image, string message)
        {
            if (memoryRoot == null)
                return;

            memoryRoot.SetActive(true);
            if (memoryImage != null)
            {
                memoryImage.sprite = image;
                memoryImage.color = new Color(1f, 1f, 1f, 0f);
            }
            if (memoryText != null)
            {
                memoryText.text = message;
                memoryText.color = new Color(1f, 0.94f, 0.82f, 0f);
            }
            if (memoryWhite != null)
                memoryWhite.color = new Color(1f, 1f, 1f, 0f);

            StartCoroutine(MemoryFlashRoutine());
        }

        private IEnumerator MemoryFlashRoutine()
        {
            float timer = 0f;
            while (timer < 0.2f)
            {
                timer += Time.unscaledDeltaTime;
                if (memoryWhite != null)
                    memoryWhite.color = new Color(1f, 1f, 1f, timer / 0.2f);
                yield return null;
            }

            timer = 0f;
            while (timer < 0.45f)
            {
                timer += Time.unscaledDeltaTime;
                float alpha = 1f - timer / 0.45f;
                if (memoryWhite != null)
                    memoryWhite.color = new Color(1f, 1f, 1f, alpha);
                if (memoryImage != null)
                    memoryImage.color = new Color(1f, 1f, 1f, 1f - alpha);
                if (memoryText != null)
                    memoryText.color = new Color(1f, 0.94f, 0.82f, 1f - alpha);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(1.5f);

            timer = 0f;
            while (timer < 0.55f)
            {
                timer += Time.unscaledDeltaTime;
                float alpha = 1f - timer / 0.55f;
                if (memoryImage != null)
                    memoryImage.color = new Color(1f, 1f, 1f, alpha);
                if (memoryText != null)
                    memoryText.color = new Color(1f, 0.94f, 0.82f, alpha);
                yield return null;
            }

            memoryRoot.SetActive(false);
        }

        public void SetObjective(string text)
        {
            if (objectiveRoot != null)
                objectiveRoot.SetActive(!string.IsNullOrEmpty(text));
            if (objectiveText != null)
                objectiveText.text = text;
        }

        public void SetItem(ItemPickup.ItemKind kind, bool collected)
        {
            Image icon = null;
            if (kind == ItemPickup.ItemKind.Teddy) icon = teddyIcon;
            if (kind == ItemPickup.ItemKind.MusicBox) icon = musicBoxIcon;
            if (kind == ItemPickup.ItemKind.Photo) icon = photoIcon;

            if (icon == null)
                return;

            icon.color = collected
                ? new Color(1f, 1f, 1f, 1f)
                : new Color(0.3f, 0.25f, 0.22f, 0.55f);
        }

        public void RefreshItemIcons()
        {
            SetItem(ItemPickup.ItemKind.Teddy, LevelOneProgress.HasTeddy);
            SetItem(ItemPickup.ItemKind.MusicBox, LevelOneProgress.HasMusicBox);
            SetItem(ItemPickup.ItemKind.Photo, LevelOneProgress.HasPhoto);
        }

        public void ShowCapture()
        {
            if (captureRoot == null)
                return;

            HidePrompt();
            captureRoot.SetActive(true);
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            if (LevelOneAudio.Instance != null)
            {
                LevelOneAudio.Instance.StopFootsteps();
                LevelOneAudio.Instance.PlayHeartLoss();
                LevelOneAudio.Instance.PlayCapture();
            }
        }

        public void TogglePause()
        {
            if (pauseRoot == null || captureRoot == null)
                return;

            if (captureRoot.activeSelf || (endCardRoot != null && endCardRoot.activeSelf))
                return;

            paused = !paused;
            if (paused && LevelOneSharedUiBridge.Instance != null)
                LevelOneSharedUiBridge.Instance.ClosePanels();

            pauseRoot.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f;
            Cursor.visible = paused;
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Confined;

            if (paused)
            {
                HidePrompt();
                if (LevelOneAudio.Instance != null)
                    LevelOneAudio.Instance.StopFootsteps();
            }
        }

        public void Resume()
        {
            paused = false;
            if (LevelOneSharedUiBridge.Instance != null)
                LevelOneSharedUiBridge.Instance.ClosePanels();
            if (pauseRoot != null)
                pauseRoot.SetActive(false);
            Time.timeScale = 1f;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Confined;
        }

        public void Retry()
        {
            if (retrying)
                return;

            retrying = true;
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.StopFootsteps();
            StartCoroutine(RetryRoutine());
        }

        private IEnumerator RetryRoutine()
        {
            Time.timeScale = 1f;
            if (fadeImage != null)
            {
                fadeImage.gameObject.SetActive(true);
                float timer = 0f;
                while (timer < 0.3f)
                {
                    timer += Time.unscaledDeltaTime;
                    SetAlpha(fadeImage, timer / 0.3f);
                    yield return null;
                }
            }

            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName == "Level1_TheRoom")
                LevelOneProgress.ResetForNewRun();

            SceneManager.LoadScene(sceneName);
        }

        public void GoToMainMenu()
        {
            Time.timeScale = 1f;
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.Shutdown();
            SceneManager.LoadScene("MainMenu");
        }

        public void ShowEndCard()
        {
            if (endCardRoot == null)
                return;

            endCardRoot.SetActive(true);
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        private static void SetAlpha(Image image, float alpha)
        {
            if (image == null)
                return;

            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}
