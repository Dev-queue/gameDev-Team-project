using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Distorted.LevelOne
{
    
    [DefaultExecutionOrder(-100)]
    public sealed class LevelOneAudio : MonoBehaviour
    {
        [Header("Music")]
        public AudioClip roomMusic;
        public AudioClip chaseMusic;
        [Range(0f, 1f)] public float musicVolume = 0.35f;

        [Header("Mira movement")]
        public AudioClip walkLoop;
        public AudioClip runLoop;
        public AudioClip landing;
        public AudioClip jump;                 
        [Range(0f, 1f)] public float stepVolume = 0.5f;
        [Range(0f, 1f)] public float landingVolume = 0.25f;
        [Range(0f, 1f)] public float jumpVolume = 0.55f;

        [Header("Event clips")]
        public AudioClip collect;
        public AudioClip puzzleSwap;
        public AudioClip uiClick;
        public AudioClip puzzleComplete;
        public AudioClip puzzleError;              
        public AudioClip error;                    
        public AudioClip pageTurn;
        public AudioClip toyCar;
        public AudioClip heartLoss;
        public AudioClip hazardImpact;
        public AudioClip capture;
        public AudioClip doorOpen;
        public AudioClip fallingLampGround;       
        public AudioClip levelWin;                

        [Header("Event volumes")]
        [Range(0f, 1f)] public float collectVolume = 0.7f;
        [Range(0f, 1f)] public float uiClickVolume = 0.65f;
        [Range(0f, 1f)] public float puzzleSwapVolume = 0.55f;
        [Range(0f, 1f)] public float puzzleCompleteVolume = 0.85f;
        [Range(0f, 1f)] public float puzzleErrorVolume = 0.65f;
        [Range(0f, 1f)] public float errorVolume = 0.6f;
        [Range(0f, 1f)] public float pageTurnVolume = 0.55f;
        [Range(0f, 1f)] public float toyCarVolume = 0.55f;
        [Range(0f, 1f)] public float heartVolume = 0.35f;
        [Range(0f, 1f)] public float hazardVolume = 0.6f;
        [Range(0f, 1f)] public float captureVolume = 0.7f;
        [Range(0f, 1f)] public float doorVolume = 0.5f;
        [Range(0f, 1f)] public float fallingLampVolume = 0.65f;
        [Range(0f, 1f)] public float levelWinVolume = 0.8f;

        public static LevelOneAudio Instance { get; private set; }

        public bool MusicEnabled { get; private set; }
        public bool SfxEnabled { get; private set; }

        private AudioSource musicA;
        private AudioSource musicB;
        private AudioSource sfx;
        private AudioSource footsteps;
        private AudioSource activeMusic;
        private Coroutine musicFade;
        private AudioClip pendingMusicClip;
        private AudioClip currentStepClip;

        private void Awake()
        {
            
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicA = CreateSource("Music A", true);
            musicB = CreateSource("Music B", true);
            sfx = CreateSource("SFX", false);
            sfx.volume = 1f;                 
            sfx.spatialBlend = 0f;
            sfx.mute = !SfxEnabled;
            footsteps = CreateSource("Footsteps", true);

            MusicEnabled = PlayerPrefs.GetInt("Distorted.Music", 1) == 1;
            SfxEnabled = PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1;
            ApplyToggles();

            SceneManager.sceneLoaded += OnSceneLoaded;

            if (roomMusic != null)
                PlayMusic(roomMusic, 0f);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            if (Instance == this)
            {
                PlayerPrefs.Save();
                Instance = null;
            }
        }

        private AudioSource CreateSource(string sourceName, bool loop)
        {
            
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f; 
            source.volume = 0f;
            return source;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            
            // Level 1's music only belongs to Level 1's scenes: stop it when the game
            // moves on to Level 2 (or back to the Main Menu).
            if (scene.name == "MainMenu" || !scene.path.StartsWith("Assets/Levels/Level_01/"))
                Destroy(gameObject);
        }

        private void Update()
        {
            
            if (Time.timeScale == 0f ||
                (LevelHud.Instance != null && LevelHud.Instance.BlocksGameplay))
                StopFootsteps();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                StopFootsteps();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                StopFootsteps();
        }

        public void PlayRoomMusic()
        {
            PlayMusic(roomMusic);
        }

        public void PlayChaseMusic()
        {
            PlayMusic(chaseMusic);
        }

        public void PlayMusic(AudioClip clip, float fadeTime = 1.25f)
        {
            if (clip == null)
                return;

            if (activeMusic != null && activeMusic.clip == clip)
            {
                if (!activeMusic.isPlaying)
                    activeMusic.Play();
                return;
            }

            if (musicFade != null && pendingMusicClip == clip)
                return;

            if (musicFade != null)
                StopCoroutine(musicFade);

            pendingMusicClip = clip;
            musicFade = StartCoroutine(CrossfadeMusic(clip, Mathf.Max(0f, fadeTime)));
        }

        private IEnumerator CrossfadeMusic(AudioClip clip, float fadeTime)
        {
            AudioSource from = activeMusic;
            AudioSource to = from == musicA ? musicB : musicA;

            if (to == null)
                yield break;

            to.clip = clip;
            to.loop = true;
            to.volume = 0f;
            to.mute = !MusicEnabled;
            to.Play();

            if (fadeTime <= 0f)
            {
                if (from != null)
                {
                    from.Stop();
                    from.clip = null;
                }

                to.volume = musicVolume;
                activeMusic = to;
                musicFade = null;
                pendingMusicClip = null;
                yield break;
            }

            float timer = 0f;
            float fromStart = from != null ? from.volume : 0f;

            while (timer < fadeTime)
            {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(timer / fadeTime);

                if (from != null)
                    from.volume = Mathf.Lerp(fromStart, 0f, t);

                to.volume = Mathf.Lerp(0f, musicVolume, t);
                yield return null;
            }

            if (from != null)
            {
                from.Stop();
                from.clip = null;
                from.volume = 0f;
            }

            to.volume = musicVolume;
            activeMusic = to;
            musicFade = null;
            pendingMusicClip = null;
        }

        public void ToggleMusic()
        {
            SetMusicEnabled(!MusicEnabled);
        }

        public void SetMusicEnabled(bool enabled)
        {
            MusicEnabled = enabled;
            PlayerPrefs.SetInt("Distorted.Music", enabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplyToggles();
        }

        public void ToggleSfx()
        {
            SetSfxEnabled(!SfxEnabled);
        }

        public void SetSfxEnabled(bool enabled)
        {
            SfxEnabled = enabled;
            PlayerPrefs.SetInt("Distorted.SoundEffects", enabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplyToggles();

            if (!enabled)
                StopFootsteps();
        }

        private void ApplyToggles()
        {
            if (musicA != null) musicA.mute = !MusicEnabled;
            if (musicB != null) musicB.mute = !MusicEnabled;
            if (sfx != null) sfx.mute = !SfxEnabled;
            if (footsteps != null) footsteps.mute = !SfxEnabled;
        }

        public void PlaySfx(AudioClip clip, float volume)
        {
            if (clip == null || !SfxEnabled || sfx == null)
                return;

            sfx.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        public void PlayCollect() { PlaySfx(collect, collectVolume); }
        public void PlayUiClick() { PlaySfx(uiClick, uiClickVolume); }
        public void PlayPuzzleSwap() { PlaySfx(puzzleSwap, puzzleSwapVolume); }
        public void PlayPuzzleComplete() { PlaySfx(puzzleComplete, puzzleCompleteVolume); }
        public void PlayPuzzleError() { PlaySfx(puzzleError, puzzleErrorVolume); }
        public void PlayError() { PlaySfx(error, errorVolume); }
        public void PlayPageTurn() { PlaySfx(pageTurn, pageTurnVolume); }
        public void PlayToyCar() { PlaySfx(toyCar, toyCarVolume); }
        public void PlayHeartLoss() { PlaySfx(heartLoss, heartVolume); }
        public void PlayHazardImpact() { PlaySfx(hazardImpact, hazardVolume); }
        public void PlayChaserAlert() { PlaySfx(error, errorVolume); }
        public void PlayChaseStart()
        {
            
            PlayChaserAlert();
            PlayHazardImpact();
        }
        public void PlayCapture() { PlaySfx(capture, captureVolume); }
        public void PlayDoorOpen() { PlaySfx(doorOpen, doorVolume); }
        public void PlayFallingLampHitGround() { PlaySfx(fallingLampGround, fallingLampVolume); }
        public void PlayLevelWin() { PlaySfx(levelWin, levelWinVolume); }

        public void SetFootsteps(bool moving, bool running)
        {
            if (footsteps == null || !moving || !SfxEnabled || Time.timeScale == 0f)
            {
                StopFootsteps();
                return;
            }

            AudioClip clip = running ? runLoop : walkLoop;
            if (clip == null)
            {
                StopFootsteps();
                return;
            }

            footsteps.volume = stepVolume;
            footsteps.loop = true;
            footsteps.spatialBlend = 0f;

            if (currentStepClip != clip)
            {
                currentStepClip = clip;
                footsteps.clip = clip;
                footsteps.Play();
            }
            else if (!footsteps.isPlaying)
            {
                footsteps.Play();
            }
        }

        public void StopFootsteps()
        {
            currentStepClip = null;
            if (footsteps != null && footsteps.isPlaying)
                footsteps.Stop();
        }

        public void PlayLanding()
        {
            PlaySfx(landing, landingVolume);
        }

        public void PlayJump()
        {
            PlaySfx(jump, jumpVolume);
        }

        public void Shutdown()
        {
            StopFootsteps();
            if (musicA != null) musicA.Stop();
            if (musicB != null) musicB.Stop();
            Destroy(gameObject);
        }
    }
}
