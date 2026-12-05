using System;
using System.Collections.Generic;
using UnityEngine;

namespace Levels.Level6
{
    public sealed class BedroomExitPuzzle : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private GameObject[] collectibles;
        [SerializeField] private SpriteRenderer exitMarkers;
        [SerializeField] private Sprite[] markerStates;
        [SerializeField] private SpriteRenderer exitDoor;
        [SerializeField] private Sprite openDoorSprite;
        [SerializeField, Min(0f)] private float openDoorDrop = 0.2f;
        [SerializeField, Min(0.01f)] private float interactionRange = 0.9f;

        private readonly HashSet<GameObject> collectedItems = new HashSet<GameObject>();

        private void Start()
        {
            if (exitMarkers == null)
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

            // Keep the door frame at the same height and let the open door extend to the right.
            Vector3 closedBottomLeft = exitDoor.bounds.min;
            float heightRatio = exitDoor.sprite.bounds.size.y / openDoorSprite.bounds.size.y;
            Vector3 scale = exitDoor.transform.localScale;
            exitDoor.transform.localScale = new Vector3(scale.x * heightRatio, scale.y * heightRatio, scale.z);
            exitDoor.sprite = openDoorSprite;
            Vector3 openBottomLeft = exitDoor.bounds.min;
            exitDoor.transform.position += new Vector3(
                closedBottomLeft.x - openBottomLeft.x,
                closedBottomLeft.y - openBottomLeft.y - openDoorDrop,
                0f);
        }

        private void UpdateExitLights()
        {
            if (exitMarkers != null && collectedItems.Count < markerStates.Length)
                exitMarkers.sprite = markerStates[collectedItems.Count];
        }
    }
}
