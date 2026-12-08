using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

namespace Levels.Level6
{
    public sealed class WhiteRoomChoices : MonoBehaviour
    {
        [SerializeField] private Sprite blankButton;
        [SerializeField, Min(0.1f)] private float blankDuration = 0.5f;
        private AudioSource clickSource;
        private AudioClip clickSound;
        private AudioSource roomMusic;
        private bool ending;
        private const string MainMenu = "Assets/Shared/Scenes/MainMenu.unity";

        private void Awake()
        {
            clickSound = Resources.Load<AudioClip>("Level6/BedroomHintOpen");
            clickSource = gameObject.AddComponent<AudioSource>();
            clickSource.playOnAwake = false;
        }

        private void Start()
        {
            if (BedroomExitPuzzle.FindBackgroundMusic(gameObject.scene) != null)
                return;

            AudioClip theme = Resources.Load<AudioClip>("Level6/WhiteRoomTheme");
            if (theme == null)
                return;

            roomMusic = gameObject.AddComponent<AudioSource>();
            roomMusic.playOnAwake = false;
            roomMusic.clip = theme;
            roomMusic.loop = true;
            roomMusic.volume = .35f;
            roomMusic.mute = PlayerPrefs.GetInt("Distorted.Music", 1) == 0;
            roomMusic.Play();
        }

        private void Update()
        {
            if (roomMusic != null)
                roomMusic.mute = PlayerPrefs.GetInt("Distorted.Music", 1) == 0;
        }

        public void ShowBlank(Button choice)
        {
            if (!ending && choice != null && choice.interactable)
            {
                if (choice.GetComponentInParent<Distorted.SystemUI.GameplayUiAudio>() == null &&
                    clickSound != null && PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                    clickSource.PlayOneShot(clickSound);
                if (choice.name == "Remember")
                    StartCoroutine(PlayRememberEnding());
                else if (choice.name == "Forget")
                    StartCoroutine(ReturnToMenuAfterClick());
                else if (choice.name == "Ignore")
                    StartCoroutine(PlayIgnoreEnding());
                else
                    StartCoroutine(ShowBlankTemporarily(choice));
            }
        }

        private IEnumerator PlayRememberEnding()
        {
            ending = true;
            GameObject overlay = null;
            VideoClip clip = Resources.Load<VideoClip>("Level6/RememberEnding");
            if (clip != null)
            {
                overlay = new GameObject("Remember Ending", typeof(Canvas), typeof(GraphicRaycaster));
                Canvas canvas = overlay.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = short.MaxValue;
                GameObject screen = new GameObject("Ending Video", typeof(RawImage), typeof(AspectRatioFitter));
                screen.transform.SetParent(overlay.transform, false);
                Image black = overlay.AddComponent<Image>();
                black.color = Color.black;
                var fitter = screen.GetComponent<AspectRatioFitter>();
                RectTransform videoRect = screen.GetComponent<RectTransform>();
                videoRect.anchorMin = new Vector2(0f, .5f);
                videoRect.anchorMax = new Vector2(1f, .5f);
                videoRect.anchoredPosition = Vector2.zero;
                videoRect.sizeDelta = Vector2.zero;
                fitter.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight;
                fitter.aspectRatio = (float)clip.width / Mathf.Max(1f, clip.height);
                var video = overlay.AddComponent<VideoPlayer>();
                video.playOnAwake = false;
                video.clip = clip;
                video.renderMode = VideoRenderMode.APIOnly;
                video.audioOutputMode = VideoAudioOutputMode.Direct;
                bool finished = false;
                bool failed = false;
                video.loopPointReached += _ => finished = true;
                video.errorReceived += (_, message) =>
                {
                    Debug.LogWarning(message, this);
                    failed = true;
                };
                video.Prepare();
                float deadline = Time.realtimeSinceStartup + 12f;
                yield return new WaitUntil(() => video.isPrepared || failed || Time.realtimeSinceStartup >= deadline);
                if (video.isPrepared && !failed)
                {
                    screen.GetComponent<RawImage>().texture = video.texture;
                    // Keep the ending soundtrack separate from the room's background music.
                    foreach (AudioSource source in FindObjectsOfType<AudioSource>())
                        if (source.loop && source.gameObject.scene == gameObject.scene)
                            source.Stop();
                    video.Play();
                    yield return new WaitUntil(() => finished || failed);
                }
            }
            else
                Debug.LogWarning("RememberEnding video is missing.", this);

            if (!OpenMainMenu())
            {
                Destroy(overlay);
                ending = false;
            }
        }

        private IEnumerator PlayIgnoreEnding()
        {
            ending = true;
            GameObject overlay = new GameObject("Ignore Ending", typeof(Canvas), typeof(GraphicRaycaster));
            Canvas canvas = overlay.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;
            Image fade = overlay.AddComponent<Image>();

            const float fadeDuration = 1.25f;
            for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                fade.color = new Color(0f, 0f, 0f, elapsed / fadeDuration);
                yield return null;
            }
            fade.color = Color.black;

            foreach (AudioSource source in FindObjectsOfType<AudioSource>())
                if (source.loop && source.gameObject.scene == gameObject.scene)
                    source.Stop();

            AudioClip voice = Resources.Load<AudioClip>("Level6/IgnoreEndingVoice");
            if (voice != null)
            {
                clickSource.PlayOneShot(voice);
                yield return new WaitForSecondsRealtime(voice.length);
            }
            else
                Debug.LogWarning("Ignore ending voice is missing.", this);

            if (!OpenMainMenu())
            {
                Destroy(overlay);
                ending = false;
            }
        }

        private IEnumerator ReturnToMenuAfterClick()
        {
            ending = true;
            yield return new WaitForSecondsRealtime(.14f);
            if (!OpenMainMenu())
                ending = false;
        }

        private static bool OpenMainMenu()
        {
            if (Application.CanStreamedLevelBeLoaded(MainMenu))
            {
                SceneManager.LoadSceneAsync(MainMenu, LoadSceneMode.Single);
                return true;
            }
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                MainMenu, new LoadSceneParameters(LoadSceneMode.Single));
            return true;
#else
            Debug.LogError("MainMenu is missing from Scenes In Build.");
            return false;
#endif
        }

        private IEnumerator ShowBlankTemporarily(Button choice)
        {
            Sprite originalSprite = choice.image.sprite;
            choice.interactable = false;
            choice.image.sprite = blankButton;

            yield return new WaitForSecondsRealtime(blankDuration);

            if (choice != null)
            {
                choice.image.sprite = originalSprite;
                choice.interactable = true;
            }
        }
    }
}
