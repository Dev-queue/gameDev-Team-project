using UnityEngine;

namespace Levels.Level2
{
    // audio manager: one audio source for the music, one for the sound effects
    // Other scripts play a sound like this:
    //     Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.jump);
    public class Level2AudioManager : MonoBehaviour
    {
        // static = only one Audio Manager, and every script can reach it
        public static Level2AudioManager Instance; //*so it can be called by class name and seen by all scripts

        public AudioSource musicSource;   // plays the background music (Loop is on)
        public AudioSource sfxSource;     // plays the sound effects

        [Header("Music")]
        public AudioClip dayMusic;
        public AudioClip nightMusic;      // night song with the rain mixed in

        [Header("Sound effects")]
        public AudioClip jump;
        public AudioClip land;
        public AudioClip pickup;
        public AudioClip fragment;
        public AudioClip hurt;
        public AudioClip checkpoint;
        public AudioClip thunder;
        public AudioClip firework;
        public AudioClip shoot;
        public AudioClip watch;
        public AudioClip potBreak;
        public AudioClip complete;
        public AudioClip bounce;

        void Awake()
        {
            Instance = this; //*i am the audio manager
        }

        void Start()
        {
            // follow the game's Music / Sound Effects settings (same keys as the shared HUD)
            musicSource.mute = PlayerPrefs.GetInt("Distorted.Music", 1) == 0;
            sfxSource.mute = PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 0;
            PlayMusic(dayMusic);
        }

        // Changes the background music.
        public void PlayMusic(AudioClip clip)
        {
            if (musicSource.clip == clip) return;   // already playing this song
            musicSource.clip = clip;
            musicSource.Play();
        }

        // Plays one sound effect. PlayOneShot lets sounds overlap instead of cutting each other off.
        public void PlaySFX(AudioClip clip)
        {
            sfxSource.PlayOneShot(clip);
        }

        // Same, but quieter or louder (1 = normal).
        public void PlaySFX(AudioClip clip, float volume)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}
