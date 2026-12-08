using System.Collections.Generic;
using System.Reflection;
using Distorted.SystemUI;
using UnityEngine;
using UnityEngine.UI;

namespace Distorted.LevelOne
{
    
    public sealed class LevelOneSharedUiBridge : MonoBehaviour
    {
        public static LevelOneSharedUiBridge Instance { get; private set; }

        public Sprite photographSprite;
        public Sprite chaserSprite;
        public Sprite pauseIcon;
        public Sprite resumeIcon;

        private GameplayHudPanels panels;
        private ScrapbookPanel scrapbook;
        private GameplayUiAudio uiAudio;

        private static readonly FieldInfo ScrapbookOverlayField = typeof(ScrapbookPanel).GetField("scrapbookOverlay", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo BookFrameField = typeof(ScrapbookPanel).GetField("bookFrame", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo TabField = typeof(ScrapbookPanel).GetField("tab", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo SheetField = typeof(ScrapbookPanel).GetField("sheet", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo SelectedField = typeof(ScrapbookPanel).GetField("selected", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly MethodInfo BuildPageMethod = typeof(ScrapbookPanel).GetMethod("BuildPage", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo InventoryButtonsField = typeof(ScrapbookPanel).GetField("inventoryButtons", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo JournalButtonsField = typeof(ScrapbookPanel).GetField("journalButtons", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo CharacterButtonsField = typeof(ScrapbookPanel).GetField("characterButtons", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly MethodInfo BindMethod = typeof(ScrapbookPanel).GetMethod("Bind", BindingFlags.Instance | BindingFlags.NonPublic);

        private ScrapbookPanel.Entry[] originalInventory;

        public bool SharedBlocksGameplay
        {
            get { return panels != null && panels.BlocksGameplay; }
        }

        public static bool AnySharedBlocksGameplay
        {
            get { return Instance != null && Instance.SharedBlocksGameplay; }
        }

        private void Awake()
        {
            Instance = this;
            panels = GetComponent<GameplayHudPanels>();
            scrapbook = GetComponent<ScrapbookPanel>();
            uiAudio = GetComponent<GameplayUiAudio>();

            if (panels != null)
                panels.enabled = false;
            GameplayHudPause sharedPause = GetComponent<GameplayHudPause>();
            if (sharedPause != null)
                sharedPause.enabled = false;

            Transform pauseOverlay = FindChildRecursive(transform, "Pause Overlay");
            if (pauseOverlay != null)
                pauseOverlay.gameObject.SetActive(false);
            Transform gameOver = FindChildRecursive(transform, "Game Over Overlay");
            if (gameOver != null)
                gameOver.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Start()
        {
            WireSharedButtons();

            var miraHearts = FindChildComponent<Distorted.SystemUI.MiraHearts>("Mira Hearts");
            if (miraHearts != null)
                miraHearts.SetHearts(1);

            SyncSharedState();
        }

        private void WireSharedButtons()
        {
            AddButtonListener(FindChildComponent<Button>("Journal"), OpenJournal);
            AddButtonListener(FindChildComponent<Button>("Help"), OpenHelp);
            AddButtonListener(FindChildComponent<Button>("Pause Resume"), ToggleLevelOnePause);

            Transform topRightIcons = FindChildRecursive(transform, "Top Right Icons");
            Transform settingsTransform = FindChildRecursive(topRightIcons, "Settings");
            Button settings = settingsTransform != null ? settingsTransform.GetComponent<Button>() : null;
            AddButtonListener(settings, OpenSettings);

            Toggle music = FindChildComponent<Toggle>("Music Toggle");
            if (music != null)
            {
                music.onValueChanged.RemoveListener(OnSharedMusicToggled);
                music.onValueChanged.AddListener(OnSharedMusicToggled);
            }

            Toggle soundEffects = FindChildComponent<Toggle>("Sound-Effects Toggle");
            if (soundEffects != null)
            {
                soundEffects.onValueChanged.RemoveListener(OnSharedSfxToggled);
                soundEffects.onValueChanged.AddListener(OnSharedSfxToggled);
            }
        }

        private static void AddButtonListener(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null)
                return;

            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
        }

        private static void ToggleLevelOnePause()
        {
            if (LevelHud.Instance != null)
                LevelHud.Instance.TogglePause();
        }

        private void OnSharedMusicToggled(bool enabled)
        {
            if (LevelHud.Instance != null)
                LevelHud.Instance.SetMusicEnabled(enabled);
        }

        private void OnSharedSfxToggled(bool enabled)
        {
            if (LevelHud.Instance != null)
                LevelHud.Instance.SetSfxEnabled(enabled);
        }

        private void Update()
        {
            SyncSharedState();
        }

        private void SyncSharedState()
        {
            bool music = LevelOneAudio.Instance != null ? LevelOneAudio.Instance.MusicEnabled : PlayerPrefs.GetInt("Distorted.Music", 1) == 1;
            bool sfx = LevelOneAudio.Instance != null ? LevelOneAudio.Instance.SfxEnabled : PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1;

            if (uiAudio != null)
            {
                uiAudio.SetMusic(music);
                uiAudio.SetEffects(sfx);
            }

            Toggle sharedMusic = FindChildComponent<Toggle>("Music Toggle");
            if (sharedMusic != null)
                sharedMusic.SetIsOnWithoutNotify(music);

            Toggle sharedSfx = FindChildComponent<Toggle>("Sound-Effects Toggle");
            if (sharedSfx != null)
                sharedSfx.SetIsOnWithoutNotify(sfx);

            SyncScrapbookState();
            SyncPauseIcon();

            bool inventoryOpen = scrapbook != null && scrapbook.IsOpen && GetCurrentScrapbookTab() == 1;
            if (LevelHud.Instance != null && LevelHud.Instance.itemsRoot != null)
                LevelHud.Instance.itemsRoot.SetActive(!inventoryOpen);
        }

        private void SyncPauseIcon()
        {
            Button pauseButton = FindChildComponent<Button>("Pause Resume");
            if (pauseButton == null)
                return;

            Transform artworkTransform = FindChildRecursive(pauseButton.transform, "Artwork");
            Image artwork = artworkTransform != null ? artworkTransform.GetComponent<Image>() : pauseButton.GetComponentInChildren<Image>(true);
            if (artwork == null)
                return;

            bool isPaused = LevelHud.Instance != null && LevelHud.Instance.IsPaused;
            Sprite desired = isPaused ? resumeIcon : pauseIcon;
            if (desired != null)
                artwork.sprite = desired;
        }

        public void RegisterPhotographCollected(Sprite sprite)
        {
            if (sprite != null)
                photographSprite = sprite;

            SyncScrapbookState();
        }

        public void RegisterBedsideNoteRead()
        {
            LevelOneProgress.ClueNoteRead = true;
            SyncScrapbookState();
        }

        public void OpenScrapbook(int tabIndex)
        {
            if (scrapbook == null)
                scrapbook = GetComponent<ScrapbookPanel>();
            if (scrapbook == null)
                return;

            if (originalInventory == null)
                originalInventory = scrapbook.inventory;

            int clampedTab = Mathf.Clamp(tabIndex, 0, 2);
            CloseSharedPanelsExceptScrapbook();

            scrapbook.inventory = BuildLevelOneInventory();

            TabField.SetValue(scrapbook, clampedTab);
            SheetField.SetValue(scrapbook, 0);
            SelectedField.SetValue(scrapbook, -1);

            scrapbook.Toggle();
            RebindInventoryButtons();
            RebuildScrapbookPage();
        }

        public void OpenJournal() { OpenScrapbook(0); }
        public void OpenInventory() { OpenScrapbook(1); }
        public void OpenCharacters() { OpenScrapbook(2); }

        public void ToggleInventory()
        {
            if (scrapbook == null)
                scrapbook = GetComponent<ScrapbookPanel>();

            if (scrapbook != null && scrapbook.IsOpen && GetCurrentScrapbookTab() == 1)
            {
                scrapbook.Close();
                return;
            }

            OpenInventory();
        }

        private int GetCurrentScrapbookTab()
        {
            if (scrapbook == null || TabField == null)
                return -1;
            return (int)TabField.GetValue(scrapbook);
        }

        private ScrapbookPanel.Entry[] BuildLevelOneInventory()
        {
            var collected = new List<ScrapbookPanel.Entry>();

            if (LevelOneProgress.HasTeddy)
                collected.Add(CloneOriginalEntry("Teddy Bear I", "Teddy Bear I"));
            if (LevelOneProgress.HasMusicBox)
                collected.Add(CloneOriginalEntry("Music Box", "Music Box"));
            if (LevelOneProgress.HasPhoto)
                collected.Add(CloneOriginalEntry("Photograph Pieces", "Photograph Pieces"));

            return collected.ToArray();
        }

        private ScrapbookPanel.Entry CloneOriginalEntry(string originalTitle, string outputTitle)
        {
            ScrapbookPanel.Entry source = FindOriginalEntry(originalTitle);
            var result = new ScrapbookPanel.Entry();

            if (source != null)
            {
                result.title = source.title;
                result.chapter = source.chapter;
                result.image = source.image;
                result.description = source.description;
            }

            result.title = outputTitle;
            if (string.IsNullOrEmpty(result.chapter))
                result.chapter = "Level 1";
            return result;
        }

        private ScrapbookPanel.Entry FindOriginalEntry(string title)
        {
            if (originalInventory == null)
                return null;

            for (int i = 0; i < originalInventory.Length; i++)
            {
                if (originalInventory[i] != null && originalInventory[i].title == title)
                    return originalInventory[i];
            }

            return null;
        }

        private void RebindInventoryButtons()
        {
            if (scrapbook == null || InventoryButtonsField == null || BindMethod == null)
                return;

            Button[] buttons = InventoryButtonsField.GetValue(scrapbook) as Button[];
            if (buttons == null)
                return;

            int shown = scrapbook.inventory != null ? scrapbook.inventory.Length : 0;
            GameplayUiAudio uiAudio = scrapbook.GetComponent<GameplayUiAudio>();

            for (int i = 0; i < buttons.Length; i++)
            {
                Button button = buttons[i];
                if (button == null)
                    continue;

                bool active = i < shown;
                button.gameObject.SetActive(active);
                button.interactable = active;
                button.onClick.RemoveAllListeners();
            }

            BindMethod.Invoke(scrapbook, new object[] { buttons, scrapbook.inventory });

            for (int i = 0; i < buttons.Length; i++)
            {
                Button button = buttons[i];
                if (button == null)
                    continue;

                if (uiAudio != null)
                    button.onClick.AddListener(uiAudio.PlayClick);
            }
        }

        public void OpenSettings()
        {
            CloseScrapbook();
            if (panels != null)
                panels.ToggleSettings();
        }

        public void OpenHelp()
        {
            CloseScrapbook();
            if (panels != null)
                panels.ToggleHelp();
        }

        public void ClosePanels()
        {
            if (panels != null)
                panels.ClosePanels();
            CloseScrapbook();
        }

        private void CloseScrapbook()
        {
            if (scrapbook != null)
                scrapbook.Close();
        }

        private void CloseSharedPanelsExceptScrapbook()
        {
            
            if (panels != null)
                panels.ClosePanels();
            else
                CloseScrapbook();
        }

        private void RebuildScrapbookPage()
        {
            if (scrapbook == null || BuildPageMethod == null || BookFrameField == null)
                return;

            RectTransform frame = BookFrameField.GetValue(scrapbook) as RectTransform;
            if (frame != null)
                BuildPageMethod.Invoke(scrapbook, new object[] { frame });
        }

        private void SyncScrapbookState()
        {
            Button photoButton = FindInventoryButton("Photograph Pieces");
            if (photoButton != null)
            {
                bool collected = LevelOneProgress.HasPhoto;
                photoButton.interactable = collected;
            }

            Button bedsideNote = FindJournalButton("Bedside Note");
            if (bedsideNote != null)
                bedsideNote.interactable = LevelOneProgress.ClueNoteRead;

            Button chaser = FindCharacterButton("The Chaser");
            if (chaser != null)
            {
                chaser.interactable = true;
                if (chaserSprite != null)
                {
                    Transform portrait = chaser.transform.Find("Card layout/Portrait");
                    Image artwork = portrait != null ? portrait.GetComponent<Image>() : null;
                    if (artwork != null)
                        artwork.sprite = chaserSprite;
                }
            }

            Button mira = FindCharacterButton("Mira");
            if (mira != null)
                mira.interactable = true;
        }

        private Button FindInventoryButton(string buttonName)
        {
            return FindButtonInArray(InventoryButtonsField, buttonName);
        }

        private Button FindJournalButton(string buttonName)
        {
            return FindButtonInArray(JournalButtonsField, buttonName);
        }

        private Button FindCharacterButton(string buttonName)
        {
            return FindButtonInArray(CharacterButtonsField, buttonName);
        }

        private Button FindButtonInArray(FieldInfo field, string buttonName)
        {
            if (scrapbook == null || field == null)
                return null;

            Button[] buttons = field.GetValue(scrapbook) as Button[];
            if (buttons == null)
                return null;

            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] != null && buttons[i].name == buttonName)
                    return buttons[i];
            }

            return null;
        }

        private T FindChildComponent<T>(string childName) where T : Component
        {
            Transform child = FindChildRecursive(transform, childName);
            return child != null ? child.GetComponent<T>() : null;
        }

        public static Transform FindChildRecursive(Transform root, string childName)
        {
            if (root == null)
                return null;
            if (root.name == childName)
                return root;

            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindChildRecursive(root.GetChild(i), childName);
                if (found != null)
                    return found;
            }

            return null;
        }
    }
}
