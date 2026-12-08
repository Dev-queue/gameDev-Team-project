using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Distorted.SystemUI;

namespace Levels.Level6
{
    public sealed class BedroomExitPuzzle : MonoBehaviour
    {
        private const string HouseScene = "Assets/Levels/Level_06/Scenes/HouseOfMemories.unity";
        private const float CollectionIconSize = 100f;
        private const float CollectionIconSpacing = CollectionIconSize + 12f;
        [SerializeField, Min(0.1f)] private float doorwayRange = 0.85f;
        [SerializeField] private Transform player;
        [SerializeField] private GameObject[] collectibles;
        [SerializeField] private SpriteRenderer exitMarkers;
        [SerializeField] private Image exitMarkerImage;
        [SerializeField] private Sprite[] markerStates;
        [SerializeField] private SpriteRenderer exitDoor;
        [SerializeField] private Sprite openDoorSprite;
        [SerializeField] private Rect closedDoorArtwork = new Rect(0f, 0f, 1f, 1f);
        [SerializeField] private Rect openDoorArtwork = new Rect(0f, 0f, 1f, 1f);
        [SerializeField, Min(0.01f)] private float interactionRange = 0.9f;

        private readonly HashSet<GameObject> collectedItems = new HashSet<GameObject>();
        private readonly Dictionary<GameObject, (RawImage image, Texture2D collected)> collectionIcons =
            new Dictionary<GameObject, (RawImage, Texture2D)>();
        private AudioClip pickupSound;
        private AudioSource pickupAudio;
        private BedroomPreviewMovement movement;
        private bool doorOpened;
        private bool transitionStarted;

        private void Start()
        {
            if (player != null)
                movement = player.GetComponent<BedroomPreviewMovement>();
            pickupSound = Resources.Load<AudioClip>("Level6/CollectItem");
            if (pickupSound != null)
            {
                pickupAudio = gameObject.AddComponent<AudioSource>();
                pickupAudio.playOnAwake = false;
                pickupAudio.spatialBlend = 0f;
            }
            if (exitMarkerImage == null && exitMarkers == null)
                exitMarkers = FindExitMarkers();

            UpdateExitLights();
            CreateCollectionHud();
            gameObject.AddComponent<BedroomCollectionHint>();
        }

        private void CreateCollectionHud()
        {
            var hud = FindObjectOfType<GameplayHudPanels>();
            if (hud == null)
                return;

            var row = new GameObject("Collection HUD", typeof(RectTransform));
            var rowRect = (RectTransform)row.transform;
            rowRect.SetParent(hud.transform, false);
            rowRect.SetAsFirstSibling();
            rowRect.anchorMin = rowRect.anchorMax = rowRect.pivot = new Vector2(.5f, 1f);
            rowRect.anchoredPosition = new Vector2(0f, -20f);
            rowRect.sizeDelta = new Vector2(CollectionIconSize + 2f * CollectionIconSpacing, CollectionIconSize);

            AddCollectionIcon(rowRect, "Level1_Second_Teddy_Bear", "Teddy_Bear", -CollectionIconSpacing);
            AddCollectionIcon(rowRect, "Level4_Mirror_Fragment", "Mirror_Fragment", 0f);
            AddCollectionIcon(rowRect, "Level2_Paper_Airplane", "Paper_Airplane", CollectionIconSpacing);
        }

        private void AddCollectionIcon(RectTransform row, string itemName, string artwork, float x)
        {
            var item = Array.Find(collectibles, candidate => candidate != null && candidate.name == itemName);
            string resource = "Level6/Collection/" + artwork;
            var pending = Resources.Load<Texture2D>(resource + "_Pending");
            var collected = Resources.Load<Texture2D>(resource + "_Collected");
            if (item == null || pending == null || collected == null)
                return;

            var icon = new GameObject(artwork, typeof(RectTransform), typeof(RawImage));
            var image = icon.GetComponent<RawImage>();
            image.texture = pending;
            image.raycastTarget = false;
            var rect = image.rectTransform;
            rect.SetParent(row, false);
            rect.anchoredPosition = new Vector2(x, 0f);
            rect.sizeDelta = Vector2.one * CollectionIconSize;
            collectionIcons.Add(item, (image, collected));
        }

        private void Update()
        {
            if (Time.timeScale == 0f || (movement != null && movement.IsHudOpen))
                return;

            if (doorOpened && !transitionStarted && player != null && IsNearDoor())
            {
                transitionStarted = true;
                EnterHouse();
                return;
            }

            if (Input.GetKeyDown(KeyCode.E))
                TryCollectNearest();
        }

        private bool IsNearDoor()
        {
            float doorwayX = ArtworkBottomLeft(openDoorArtwork).x +
                exitDoor.bounds.size.x * openDoorArtwork.width * .5f;
            return Mathf.Abs(player.position.x - doorwayX) <= doorwayRange;
        }

        private void EnterHouse()
        {
            bool listedInBuild = Application.CanStreamedLevelBeLoaded(HouseScene);
#if !UNITY_EDITOR
            if (!listedInBuild)
            {
                Debug.LogError("Add HouseOfMemories to Build Settings to enable the bedroom exit.", this);
                return;
            }
#endif

            AudioSource bedroomMusic = FindBackgroundMusic(gameObject.scene);
            AudioClip previousClip = bedroomMusic != null ? bedroomMusic.clip : null;
            int previousSample = bedroomMusic != null ? bedroomMusic.timeSamples : 0;

            void ResumeMusic(Scene scene, LoadSceneMode mode)
            {
                if (scene.path != HouseScene)
                    return;

                SceneManager.sceneLoaded -= ResumeMusic;
                AudioSource houseMusic = FindBackgroundMusic(scene);
                if (houseMusic != null && houseMusic.clip == previousClip)
                    houseMusic.timeSamples = Mathf.Clamp(previousSample, 0, houseMusic.clip.samples - 1);
            }

            SceneManager.sceneLoaded += ResumeMusic;
            try
            {
                if (listedInBuild)
                    SceneManager.LoadScene(HouseScene);
#if UNITY_EDITOR
                else
                    UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                        HouseScene, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            }
            catch
            {
                SceneManager.sceneLoaded -= ResumeMusic;
                transitionStarted = false;
                throw;
            }
        }

        internal static AudioSource FindBackgroundMusic(Scene scene)
        {
            foreach (var audio in FindObjectsOfType<GameplayUiAudio>())
            {
                if (audio.gameObject.scene != scene)
                    continue;

                foreach (var source in audio.GetComponents<AudioSource>())
                    if (source.loop && source.clip != null)
                        return source;
            }

            return null;
        }

        public bool TryCollectNearest()
        {
            if (player == null || collectedItems.Count >= markerStates.Length - 1)
                return false;

            GameObject nearestItem = FindNearestItem();
            if (nearestItem == null)
                return false;

            collectedItems.Add(nearestItem);
            nearestItem.SetActive(false);
            if (collectionIcons.TryGetValue(nearestItem, out var icon))
                icon.image.texture = icon.collected;
            if (pickupAudio != null && PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                pickupAudio.PlayOneShot(pickupSound, .7f);
            UpdateExitLights();
            if (collectedItems.Count == markerStates.Length - 1)
                OpenExitDoor();

            return true;
        }

        private GameObject FindNearestItem()
        {
            GameObject nearestItem = null;
            float nearestDistance = interactionRange;

            foreach (GameObject item in collectibles)
            {
                if (item == null || !item.activeInHierarchy || collectedItems.Contains(item))
                    continue;

                // All three items are along the same side-scrolling path.
                float horizontalDistance = Mathf.Abs(item.transform.position.x - player.position.x);
                if (horizontalDistance > nearestDistance)
                    continue;

                nearestDistance = horizontalDistance;
                nearestItem = item;
            }

            return nearestItem;
        }

        private SpriteRenderer FindExitMarkers()
        {
            foreach (SpriteRenderer renderer in FindObjectsOfType<SpriteRenderer>(true))
            {
                if (renderer.gameObject.scene == gameObject.scene && renderer.sprite != null &&
                    Array.IndexOf(markerStates, renderer.sprite) >= 0)
                    return renderer;
            }

            return null;
        }

        private void OpenExitDoor()
        {
            if (exitDoor == null || exitDoor.sprite == null || openDoorSprite == null)
                return;

            // Match the visible artwork and align the bottom-left corner.
            Vector2 closedBottomLeft = ArtworkBottomLeft(closedDoorArtwork);
            Vector3 closedSize = exitDoor.sprite.bounds.size;
            Vector3 openSize = openDoorSprite.bounds.size;
            Vector3 scale = exitDoor.transform.localScale;
            exitDoor.transform.localScale = new Vector3(
                scale.x * (closedSize.x * closedDoorArtwork.width) / (openSize.x * openDoorArtwork.width),
                scale.y * (closedSize.y * closedDoorArtwork.height) / (openSize.y * openDoorArtwork.height),
                scale.z);
            exitDoor.sprite = openDoorSprite;
            Vector2 openBottomLeft = ArtworkBottomLeft(openDoorArtwork);
            exitDoor.transform.position += new Vector3(
                closedBottomLeft.x - openBottomLeft.x,
                closedBottomLeft.y - openBottomLeft.y,
                0f);
            doorOpened = true;
        }

        private Vector2 ArtworkBottomLeft(Rect artwork)
        {
            Bounds bounds = exitDoor.bounds;
            return (Vector2)bounds.min + Vector2.Scale(artwork.min, bounds.size);
        }

        private void UpdateExitLights()
        {
            if (collectedItems.Count >= markerStates.Length)
                return;

            if (exitMarkerImage != null)
                exitMarkerImage.sprite = markerStates[collectedItems.Count];
            else if (exitMarkers != null)
                exitMarkers.sprite = markerStates[collectedItems.Count];
        }
    }
}

