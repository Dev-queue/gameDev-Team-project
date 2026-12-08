using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level4
{
    public sealed class AudioManager : MonoBehaviour
    {
        private const string SceneFolder = "Assets/Levels/Level_04/Scenes/";
        private const string Part1 = SceneFolder + "EndlessHouse_Part1.unity";
        private const string MirrorHall = SceneFolder + "EndlessHouse_MirrorHall.unity";

        public static AudioManager Instance;
        public const float SharedMusicVolume = 0.35f;
        public static bool SfxMuted => PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 0;

        public AudioSource musicSource;
        public AudioSource sfxSource;
        public AudioClip overworldMusic;
        public AudioClip caveMusic;
        public AudioClip[] variousSFX;

        public AudioClip cabinetOpen, cabinetClose, fragmentPlaced, pickup, statuePush;
        public AudioClip mirrorsShatter, loseHeart, defeat, completion, cageOpen;

        private AudioSource statuePushSource;

        private void Awake()
        {
            if (Instance && Instance != this)
            {
                musicSource.enabled = false;
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (Instance != this) return;
            // Same as every other level: the shared music level (GamePlayHUD uses 0.35) and the
            // game's Music / Sound Effects settings.
            musicSource.volume = SharedMusicVolume;
            musicSource.mute = PlayerPrefs.GetInt("Distorted.Music", 1) == 0;
            sfxSource.mute = SfxMuted;
            SceneManager.sceneLoaded += OnSceneLoaded;
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            AudioClip track;
            switch (scene.path)
            {
                case Part1: track = overworldMusic; break;
                case MirrorHall: track = caveMusic; break;
                default:
                    if (mode == LoadSceneMode.Single)
                    {
                        musicSource.Stop();
                        sfxSource.Stop();
                        Destroy(gameObject);
                    }
                    return;
            }

            if (musicSource.clip != track || !musicSource.isPlaying) PlayMusic(track);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (!clip) return;
            musicSource.clip = clip;
            musicSource.Play();
        }

        public void StopMusic() => musicSource.Stop();

        public void SetStatuePushing(bool pushing)
        {
            if (!pushing)
            {
                if (statuePushSource) statuePushSource.Stop();
                return;
            }

            if (!statuePush) return;
            if (!statuePushSource)
            {
                statuePushSource = gameObject.AddComponent<AudioSource>();
                statuePushSource.playOnAwake = false;
                statuePushSource.loop = true;
                statuePushSource.clip = statuePush;
                statuePushSource.mute = SfxMuted;
            }

            if (!statuePushSource.isPlaying) statuePushSource.Play();
        }

        public void PlayMusicSFX(AudioClip clip)
        {
            if (!clip) return;
            sfxSource.clip = clip;
            sfxSource.Play();
        }

        public void PlayRandomSFX(params AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0) return;
            variousSFX = clips;
            var clip = variousSFX[Random.Range(0, variousSFX.Length)];
            if (clip) sfxSource.PlayOneShot(clip);
        }
    }
}
