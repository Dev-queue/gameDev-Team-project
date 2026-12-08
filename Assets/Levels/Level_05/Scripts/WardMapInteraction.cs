using UnityEngine;

using TMPro;

namespace Levels.Level5
{
    public class WardMapInteraction : MonoBehaviour
    {
        public GameObject wardMapCodePopup;
        public TMP_InputField roomNumberInput;
        public GameObject wardMapPopup;
        public TMP_Text lookupFeedback;

        public bool PopupIsOpen =>
            (wardMapCodePopup != null && wardMapCodePopup.activeSelf) || (wardMapPopup != null && wardMapPopup.activeSelf);

        void Start()
        {
            if (wardMapCodePopup == null ||
                roomNumberInput == null ||
                wardMapPopup == null)
            {
                Debug.LogError(
                    "Assign the code popup, room number input, and map popup.",
                    this
                );
                enabled = false;
                return;
            }

            ClosePopups();
        }

        private void Update()
        {
            if (PopupIsOpen && Input.GetKeyDown(KeyCode.Escape)) ClosePopups();
        }

        // Open the lookup panel and focus the input.
        public void OpenCodePopup()
        {
            if (PopupIsOpen) return;
            if (lookupFeedback != null) lookupFeedback.text = string.Empty;
            wardMapCodePopup.SetActive(true);
            roomNumberInput.text = "";
            roomNumberInput.Select();
            roomNumberInput.ActivateInputField();

        }

        // Called by the Search button.
        public void SubmitRoomNumber()
        {
            if (!wardMapCodePopup.activeSelf)
            {
                return;
            }

            if (roomNumberInput.text.Trim() != "207")
            {
                if (lookupFeedback != null) lookupFeedback.text = "Room not found. Check the room number.";
                roomNumberInput.Select();
                roomNumberInput.ActivateInputField();
                return;
            }

            wardMapCodePopup.SetActive(false);
            wardMapPopup.SetActive(true);

        }

        // Called by the map's X button or by Escape.
        public void ClosePopups()
        {
            wardMapCodePopup.SetActive(false);
            wardMapPopup.SetActive(false);

        }

    }
}
