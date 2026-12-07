using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Distorted.SystemUI
{
    public sealed class GameplayHudPanels : MonoBehaviour
    {
        [SerializeField] private GameObject settingsPanel, helpPanel, journalPanel;
        [SerializeField] private Toggle music, soundEffects, subtitles;
        [SerializeField] private bool mainMenuMode;
        [SerializeField] private Sprite toggleOn, toggleOff;
        [SerializeField] private AudioSource[] musicSources = new AudioSource[0];
        [SerializeField] private AudioSource[] effectSources = new AudioSource[0];
        [SerializeField] private GameObject subtitlesRoot;
        [SerializeField] private UnityEvent interact = new UnityEvent();
        [SerializeField] private UnityEvent useWatch = new UnityEvent();
        [SerializeField] private UnityEvent useMirror = new UnityEvent();
        [SerializeField] private UnityEvent useToyHeartgun = new UnityEvent();

        private ScrapbookPanel scrapbook;

        private void Awake() => scrapbook = GetComponent<ScrapbookPanel>();

        public bool BlocksGameplay => settingsPanel.activeSelf || helpPanel.activeSelf ||
            (journalPanel != null && journalPanel.activeSelf) || (scrapbook != null && scrapbook.IsOpen);
        public Vector2 MoveInput => BlocksGameplay || Time.timeScale == 0f ? Vector2.zero :
            Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);

        private void Start()
        {
            music.SetIsOnWithoutNotify(Read("Music"));
            soundEffects.SetIsOnWithoutNotify(Read("SoundEffects"));
            subtitles.SetIsOnWithoutNotify(Read("Subtitles"));
            ApplyMusic(music.isOn);
            UpdateToggleArtwork(music);
            ApplyEffects(soundEffects.isOn);
            UpdateToggleArtwork(soundEffects);
            ApplySubtitles(subtitles.isOn);
            UpdateToggleArtwork(subtitles);
        }

        private void Update()
        {
            if (GetComponent<GameplayHudPause>().IsGameOver)
                return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (BlocksGameplay)
                    ClosePanels();
                else if (!mainMenuMode)
                    GetComponent<GameplayHudPause>().TogglePause();
                return;
            }
            if (mainMenuMode)
                return;

            if (Time.timeScale == 0f)
                return;

            if (Input.GetKeyDown(KeyCode.Tab))
                ToggleJournal();
            if (Input.GetKeyDown(KeyCode.H))
                ToggleHelp();
            if (BlocksGameplay || Time.timeScale == 0f)
                return;

            if (Input.GetKeyDown(KeyCode.E)) interact.Invoke();
            if (Input.GetKeyDown(KeyCode.Q)) useWatch.Invoke();
            if (Input.GetKeyDown(KeyCode.R)) useMirror.Invoke();
            if (Input.GetKeyDown(KeyCode.F)) useToyHeartgun.Invoke();
        }

        public void ToggleSettings() => TogglePanel(settingsPanel);
        public void ToggleHelp() => TogglePanel(helpPanel);
        public void ToggleJournal()
        {
            if (mainMenuMode)
                return;

            if (scrapbook == null)
            {
                TogglePanel(journalPanel);
                return;
            }

            if (scrapbook.IsOpen)
            {
                scrapbook.Close();
                return;
            }

            ClosePanels();
            scrapbook.Toggle();
        }

        public void ClosePanels()
        {
            if (scrapbook != null)
                scrapbook.Close();
            settingsPanel.SetActive(false);
            helpPanel.SetActive(false);
            if (journalPanel != null)
                journalPanel.SetActive(false);
        }

        private void TogglePanel(GameObject panel)
        {
            if (panel == null)
                return;

            bool open = !panel.activeSelf;
            ClosePanels();
            panel.SetActive(open);
        }

        public void SetMusic(bool enabled) { Write("Music", enabled); ApplyMusic(enabled); UpdateToggleArtwork(music); }
        public void SetSoundEffects(bool enabled) { Write("SoundEffects", enabled); ApplyEffects(enabled); UpdateToggleArtwork(soundEffects); }
        public void SetSubtitles(bool enabled) { Write("Subtitles", enabled); ApplySubtitles(enabled); UpdateToggleArtwork(subtitles); }

        private void UpdateToggleArtwork(Toggle toggle)
        {
            if (toggle.targetGraphic is Image image && toggleOn != null && toggleOff != null)
                image.sprite = toggle.isOn ? toggleOn : toggleOff;
        }

        private void ApplyMusic(bool enabled)
        {
            SetMute(musicSources, !enabled);
            foreach (GameplayUiAudio audio in FindObjectsOfType<GameplayUiAudio>())
                audio.SetMusic(enabled);
        }
        private void ApplyEffects(bool enabled)
        {
            SetMute(effectSources, !enabled);
            foreach (GameplayUiAudio audio in FindObjectsOfType<GameplayUiAudio>())
                audio.SetEffects(enabled);
        }
        private void ApplySubtitles(bool enabled)
        {
            if (subtitlesRoot != null)
                subtitlesRoot.SetActive(enabled);
        }

        private static void SetMute(AudioSource[] sources, bool muted)
        {
            foreach (AudioSource source in sources)
                if (source != null)
                    source.mute = muted;
        }

        private static bool Read(string setting) => PlayerPrefs.GetInt("Distorted." + setting, 1) == 1;
        private static void Write(string setting, bool value)
        {
            PlayerPrefs.SetInt("Distorted." + setting, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
