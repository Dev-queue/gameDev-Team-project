using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Distorted.SystemUI;

namespace Levels.Level6
{
    public sealed class HouseMemoryPuzzle : MonoBehaviour
    {
        [SerializeField] private Transform player, wallLamp;
        [SerializeField] private Behaviour movement;
        [SerializeField] private GameObject overlay, instructions;
        [SerializeField] private Button[] slots;
        [SerializeField] private Sprite[] correctPieces;
        [SerializeField] private Image selection, title;
        [SerializeField] private Sprite solvedTitle;
        [SerializeField] private CanvasGroup completePicture;
        [SerializeField] private Button continueButton;
        [SerializeField] private GameplayUiAudio audioPlayer;
        [SerializeField] private AudioClip solvedSound;
        private AudioClip swapSound;

        private readonly int[] pieceOrder = { 3, 1, 0, 2 };
        private int selectedSlot = -1;
        private bool opened, solved, movementWasEnabled;
        private bool puzzleClosed, leaving;
        private SpriteRenderer accidentDoor;

        private void Awake()
        {
            gameObject.AddComponent<BedroomCollectionHint>();
            swapSound = Resources.Load<AudioClip>("Level6/PuzzleSwap");
            accidentDoor = GameObject.Find("The_Accident_Closed")?.GetComponent<SpriteRenderer>();
            SpriteRenderer corridorWall = GameObject.Find("Corridor_Wall")?.GetComponent<SpriteRenderer>();
            SpriteRenderer corridorFloor = GameObject.Find("Corridor_Floor")?.GetComponent<SpriteRenderer>();
            if (movement is BedroomPreviewMovement houseMovement && corridorWall != null && corridorFloor != null)
            {
                float left = Mathf.Max(corridorWall.bounds.min.x, corridorFloor.bounds.min.x);
                float right = Mathf.Min(corridorWall.bounds.max.x, corridorFloor.bounds.max.x);
                houseMovement.SetCameraEdges(left, right);
            }
            for (int i = 0; i < slots.Length; i++)
                slots[i].image.sprite = correctPieces[pieceOrder[i]];
        }

        private void Update()
        {
            if (!opened && !(movement is BedroomPreviewMovement preview && preview.IsHudOpen) &&
                Mathf.Abs(player.position.x - wallLamp.position.x) <= 0.8f)
            {
                opened = true;
                overlay.SetActive(true);
                if (movement != null)
                {
                    movementWasEnabled = movement.enabled;
                    movement.enabled = false;
                }
            }
            AdvanceReveal(Time.unscaledDeltaTime);

            if (solved && puzzleClosed && !leaving && accidentDoor != null &&
                Time.timeScale > 0f && !(movement is BedroomPreviewMovement controller && controller.IsHudOpen) &&
                Mathf.Abs(player.position.x - accidentDoor.bounds.center.x) <= accidentDoor.bounds.extents.x + .15f)
            {
                leaving = true;
                EnterStreet();
            }
        }

        private void EnterStreet()
        {
            string streetScene = AccidentStreetAudio.ScenePath;
            bool inBuild = Application.CanStreamedLevelBeLoaded(streetScene);
#if !UNITY_EDITOR
            if (!inBuild)
            {
                Debug.LogError("Add AccidentStreet to Scenes In Build to enable the Street door.", this);
                return;
            }
#endif
            AudioSource music = BedroomExitPuzzle.FindBackgroundMusic(gameObject.scene);
            AudioClip clip = music != null ? music.clip : null;
            int sample = music != null ? music.timeSamples : 0;
            float volume = music != null ? music.volume : 0f;
            BedroomPreviewMovement mira = movement as BedroomPreviewMovement;
            if (mira != null)
                DontDestroyOnLoad(mira.gameObject);

            void Arrive(Scene scene, LoadSceneMode mode)
            {
                if (scene.path != streetScene)
                    return;

                SceneManager.sceneLoaded -= Arrive;
                if (mira != null)
                    mira.EnterAccidentStreet(scene);
                AccidentStreetAudio.GetOrCreate(scene).ResumeMusic(clip, sample, volume);
            }

            SceneManager.sceneLoaded += Arrive;
            try
            {
                if (inBuild)
                    SceneManager.LoadScene(streetScene);
#if UNITY_EDITOR
                else
                    UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                        streetScene, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            }
            catch
            {
                SceneManager.sceneLoaded -= Arrive;
                if (mira != null)
                    SceneManager.MoveGameObjectToScene(mira.gameObject, gameObject.scene);
                leaving = false;
                throw;
            }
        }

        public void SelectSlot(int slot)
        {
            if (solved || !overlay.activeSelf)
                return;

            if (selectedSlot == -1)
            {
                if (audioPlayer != null)
                    audioPlayer.PlayClick();
                selectedSlot = slot;
                selection.rectTransform.SetParent(slots[slot].transform, false);
                selection.gameObject.SetActive(true);
                return;
            }

            int firstSlot = selectedSlot;
            selectedSlot = -1;
            selection.gameObject.SetActive(false);
            if (firstSlot == slot)
            {
                if (audioPlayer != null)
                    audioPlayer.PlayClick();
                return;
            }

            int firstPiece = pieceOrder[firstSlot];
            pieceOrder[firstSlot] = pieceOrder[slot];
            pieceOrder[slot] = firstPiece;
            slots[firstSlot].image.sprite = correctPieces[pieceOrder[firstSlot]];
            slots[slot].image.sprite = correctPieces[pieceOrder[slot]];
            if (audioPlayer != null)
                audioPlayer.PlayEffect(swapSound);

            for (int i = 0; i < pieceOrder.Length; i++)
            {
                if (pieceOrder[i] != i)
                    return;
            }

            solved = true;
            if (audioPlayer != null)
                audioPlayer.PlayEffect(solvedSound);
            ShowSolvedTitle();
            instructions.SetActive(false);
            foreach (Button tile in slots)
                tile.interactable = false;
            completePicture.gameObject.SetActive(true);
        }

        private void ShowSolvedTitle()
        {
            RectTransform titleRect = title.rectTransform;
            Vector2 oldSize = title.sprite.rect.size;
            Vector2 newSize = solvedTitle.rect.size;
            float widthRatio = (newSize.x / newSize.y) / (oldSize.x / oldSize.y);

            Vector2 left = titleRect.anchorMin;
            Vector2 right = titleRect.anchorMax;
            float center = (left.x + right.x) * 0.5f;
            float halfWidth = (right.x - left.x) * 0.5f * widthRatio;
            titleRect.anchorMin = new Vector2(center - halfWidth, left.y);
            titleRect.anchorMax = new Vector2(center + halfWidth, right.y);
            title.sprite = solvedTitle;
        }

        private void AdvanceReveal(float seconds)
        {
            if (!solved || !overlay.activeSelf || completePicture.alpha == 1f)
                return;

            completePicture.alpha = Mathf.MoveTowards(completePicture.alpha, 1f, seconds / 0.65f);
            if (completePicture.alpha < 1f)
                return;

            foreach (Button tile in slots)
                tile.gameObject.SetActive(false);
            continueButton.gameObject.SetActive(true);
        }

        public void ClosePuzzle()
        {
            if (audioPlayer != null)
                audioPlayer.PlayClick();
            overlay.SetActive(false);
            puzzleClosed = solved;
            if (movement != null)
                movement.enabled = movementWasEnabled;
        }
    }
}
