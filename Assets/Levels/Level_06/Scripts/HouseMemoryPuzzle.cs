using UnityEngine;
using UnityEngine.UI;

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

        private readonly int[] pieceOrder = { 3, 1, 0, 2 };
        private int selectedSlot = -1;
        private bool opened, solved, movementWasEnabled;

        private void Awake()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                int slot = i;
                slots[i].image.sprite = correctPieces[pieceOrder[i]];
                slots[i].onClick.AddListener(() => SelectSlot(slot));
            }
            continueButton.onClick.AddListener(ClosePuzzle);
        }

        private void Update()
        {
            if (!opened && Mathf.Abs(player.position.x - wallLamp.position.x) <= 0.8f)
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
        }

        private void SelectSlot(int slot)
        {
            if (solved || !overlay.activeSelf)
                return;

            if (selectedSlot == -1)
            {
                selectedSlot = slot;
                selection.rectTransform.SetParent(slots[slot].transform, false);
                selection.gameObject.SetActive(true);
                return;
            }

            int firstSlot = selectedSlot;
            selectedSlot = -1;
            selection.gameObject.SetActive(false);
            if (firstSlot == slot)
                return;

            int firstPiece = pieceOrder[firstSlot];
            pieceOrder[firstSlot] = pieceOrder[slot];
            pieceOrder[slot] = firstPiece;
            slots[firstSlot].image.sprite = correctPieces[pieceOrder[firstSlot]];
            slots[slot].image.sprite = correctPieces[pieceOrder[slot]];

            for (int i = 0; i < pieceOrder.Length; i++)
            {
                if (pieceOrder[i] != i)
                    return;
            }

            solved = true;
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

        private void ClosePuzzle()
        {
            overlay.SetActive(false);
            if (movement != null)
                movement.enabled = movementWasEnabled;
        }
    }
}
