using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level6
{
    public sealed class BedroomExitPuzzle : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private GameObject[] collectibles;
        [SerializeField] private SpriteRenderer exitMarkers;
        [SerializeField] private Image exitMarkerImage;
        [SerializeField] private Sprite[] markerStates;
        [SerializeField] private SpriteRenderer exitDoor;
        [SerializeField] private Sprite openDoorSprite;
        [SerializeField] private Rect closedDoorArtwork = new Rect(0f, 0f, 1f, 1f);
        [SerializeField] private Rect openDoorArtwork = new Rect(0f, 0f, 1f, 1f);
        [SerializeField, Min(0f)] private float openDoorDrop = 0.2f;
        [SerializeField, Min(0.01f)] private float interactionRange = 0.9f;

        private readonly HashSet<GameObject> collectedItems = new HashSet<GameObject>();

        private void Start()
        {
            if (exitMarkerImage == null && exitMarkers == null)
                exitMarkers = FindExitMarkers();

            UpdateExitLights();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E))
                TryCollectNearest();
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

            // Match the closed door size and keep the configured opening offset.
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
                closedBottomLeft.y - openBottomLeft.y - openDoorDrop,
                0f);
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

