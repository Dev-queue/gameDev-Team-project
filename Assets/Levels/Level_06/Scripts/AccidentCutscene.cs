using System.Collections;
using Distorted.SystemUI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Levels.Level6
{
    public sealed class AccidentCutscene : MonoBehaviour
    {
        private const string WhiteRoom = "Assets/Levels/Level_06/Scenes/WhiteRoom.unity";

        private IEnumerator Start()
        {
            Transform sign = GameObject.Find("Bent_Sign")?.transform;
            if (sign == null)
                yield break;

            MiraHealth mira = null;
            yield return new WaitUntil(() =>
            {
                if (mira == null)
                    mira = FindObjectOfType<MiraHealth>();
                return mira != null && mira.gameObject.scene == gameObject.scene && mira.Hearts > 0 &&
                    Time.timeScale > 0f && Mathf.Abs(mira.transform.position.x - sign.position.x) <= 1.2f;
            });

            bool listed = Application.CanStreamedLevelBeLoaded(WhiteRoom);
#if !UNITY_EDITOR
            if (!listed)
            {
                Debug.LogError("Add WhiteRoom to Scenes In Build.", this);
                yield break;
            }
#endif
            AudioClip clip = Resources.Load<AudioClip>("Level6/AccidentCutsceneVoice");
            if (clip == null)
            {
                Debug.LogError("Accident cutscene recording is missing.", this);
                yield break;
            }

            GameObject overlay = new GameObject("Accident Cutscene", typeof(Canvas), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(overlay, gameObject.scene);
            Canvas canvas = overlay.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;
            Image background = overlay.AddComponent<Image>();
            background.color = Color.clear;

            if (mira.TryGetComponent(out BedroomPreviewMovement movement))
                movement.enabled = false;
            if (TryGetComponent(out StreetRatEncounter encounter))
            {
                encounter.StopAllCoroutines();
                encounter.enabled = false;
            }
            foreach (AudioSource source in FindObjectsOfType<AudioSource>())
                if (source.gameObject.scene == gameObject.scene)
                    source.Stop();

            AudioSource voice = overlay.AddComponent<AudioSource>();
            voice.clip = clip;
            AudioSource score = overlay.AddComponent<AudioSource>();
            score.clip = Resources.Load<AudioClip>("Level6/AccidentCutsceneScore");
            score.volume = .58f;
            score.loop = true;

            VideoClip footage = Resources.Load<VideoClip>("Level6/AccidentCutscene");
            VideoPlayer video = overlay.AddComponent<VideoPlayer>();
            video.playOnAwake = false;
            video.clip = footage;
            video.renderMode = VideoRenderMode.APIOnly;
            video.audioOutputMode = VideoAudioOutputMode.None;
            RawImage picture = null;
            bool videoDone = footage == null;
            video.loopPointReached += _ => videoDone = true;
            video.errorReceived += (_, message) =>
            {
                Debug.LogWarning(message, this);
                videoDone = true;
            };
            if (!videoDone)
            {
                video.Prepare();
                float prepareDeadline = Time.realtimeSinceStartup + 8f;
                yield return new WaitUntil(() => videoDone || video.isPrepared ||
                    Time.realtimeSinceStartup >= prepareDeadline);
                videoDone |= !video.isPrepared;
            }

            if (!videoDone)
            {
                background.color = Color.black;
                GameObject screen = new GameObject("Cutscene Picture", typeof(RawImage));
                screen.transform.SetParent(overlay.transform, false);
                picture = screen.GetComponent<RawImage>();
                picture.rectTransform.anchorMin = Vector2.zero;
                picture.rectTransform.anchorMax = Vector2.one;
                picture.rectTransform.offsetMin = Vector2.zero;
                picture.rectTransform.offsetMax = Vector2.zero;
                video.Play();
            }

            voice.Play();
            if (score.clip != null && PlayerPrefs.GetInt("Distorted.Music", 1) == 1)
                score.Play();

            float playbackDeadline = Time.realtimeSinceStartup +
                Mathf.Max(clip.length, !videoDone ? (float)footage.length : 0f) + 5f;
            while ((voice.isPlaying || !videoDone) && Time.realtimeSinceStartup < playbackDeadline)
            {
                if (picture != null && video.texture != null)
                {
                    picture.texture = video.texture;
                    Rect display = canvas.pixelRect;
                    float displayAspect = display.width / Mathf.Max(1f, display.height);
                    float videoAspect = (float)footage.width / footage.height;
                    float width = Mathf.Min(1f, displayAspect / videoAspect);
                    float height = Mathf.Min(1f, videoAspect / displayAspect);
                    picture.uvRect = new Rect((1f - width) * .5f, 0f, width, height);
                }
                float remaining = Mathf.Max(voice.isPlaying ? clip.length - voice.time : 0f,
                    !videoDone ? (float)(footage.length - video.time) : 0f);
                score.volume = .58f * Mathf.Clamp01(remaining / 2f);
                yield return null;
            }
            score.Stop();

            Time.timeScale = 1f;
            if (listed)
                SceneManager.LoadSceneAsync(WhiteRoom, LoadSceneMode.Single);
#if UNITY_EDITOR
            else
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                    WhiteRoom, new LoadSceneParameters(LoadSceneMode.Single));
#endif
        }
    }
}
