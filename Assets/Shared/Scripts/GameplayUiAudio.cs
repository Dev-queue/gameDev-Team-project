using UnityEngine;
using UnityEngine.UI;

namespace Distorted.SystemUI
{
    public sealed class GameplayUiAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField] private AudioClip buttonClick;
        private AudioSource musicSource;
        private AudioSource effectsSource;

        private void Awake()
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.35f;
            musicSource.clip = backgroundMusic;

            effectsSource = gameObject.AddComponent<AudioSource>();
            effectsSource.playOnAwake = false;
            effectsSource.ignoreListenerPause = true;
            effectsSource.volume = 0.5f;

            SetMusic(PlayerPrefs.GetInt("Distorted.Music", 1) == 1);
            SetEffects(PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1);
            if (backgroundMusic != null)
                musicSource.Play();

            foreach (Button button in GetComponentsInChildren<Button>(true))
                button.onClick.AddListener(PlayClick);

            foreach (Toggle toggle in GetComponentsInChildren<Toggle>(true))
                toggle.onValueChanged.AddListener(PlayToggleClick);
        }

        public void SetMusic(bool enabled)
        {
            musicSource.mute = !enabled;
        }

        public void SetEffects(bool enabled)
        {
            effectsSource.mute = !enabled;
        }

        private void PlayToggleClick(bool value) => PlayClick();

        public void PlayClick() => PlayEffect(buttonClick);

        public void PlayEffect(AudioClip clip)
        {
            if (clip != null && effectsSource != null && !effectsSource.mute)
                effectsSource.PlayOneShot(clip);
        }
    }
}
