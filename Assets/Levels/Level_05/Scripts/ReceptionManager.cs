using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level5
{
    public class ReceptionManager : MonoBehaviour
    {
        public TMP_Text messageText;
        public GameObject messageBackdrop;
        public GameObject registerPopup;
        public GameObject breakerPopup;
        public TMP_InputField breakerInput;
        public TMP_Text breakerFeedback;
        public GameObject recordsPopup;
        public GameObject recordsGlow;
        public GameObject keyIndicator;
        public string wardSceneName = "Level05_Ward";

        private bool powerOn;
        private bool hasWardKey;
        private bool openingDoor;
        private Coroutine messageTimer;

        public bool CanInteract => !openingDoor && !IsOpen(registerPopup) &&
                                   !IsOpen(breakerPopup) && !IsOpen(recordsPopup);
        public bool PowerOn => powerOn;

        private static bool IsOpen(GameObject panel) => panel != null && panel.activeSelf;

        private void Awake()
        {
            CloseRegister();
            CloseBreaker();
            if (recordsPopup != null) recordsPopup.SetActive(false);
            if (recordsGlow != null) recordsGlow.SetActive(false);
            if (keyIndicator != null) keyIndicator.SetActive(false);
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (IsOpen(recordsPopup)) CloseRecords();
            else if (IsOpen(breakerPopup)) CloseBreaker();
            else if (IsOpen(registerPopup)) CloseRegister();
        }

        public void ReadRegister()
        {
            if (CanInteract && registerPopup != null) registerPopup.SetActive(true);
        }

        public void CloseRegister()
        {
            if (registerPopup != null) registerPopup.SetActive(false);
        }

        public void OpenBreaker()
        {
            if (!CanInteract || powerOn || breakerPopup == null || breakerInput == null) return;
            breakerPopup.SetActive(true);
            breakerInput.SetTextWithoutNotify(string.Empty);
            if (breakerFeedback != null) breakerFeedback.text = string.Empty;
            FocusBreaker();
        }

        public void CloseBreaker()
        {
            if (breakerPopup != null) breakerPopup.SetActive(false);
        }

        public void SubmitBreakerCode()
        {
            if (!IsOpen(breakerPopup) || powerOn || breakerInput == null) return;
            if (!string.Equals(breakerInput.text.Trim(), "TSC", StringComparison.OrdinalIgnoreCase))
            {
                if (breakerFeedback != null) breakerFeedback.text = "Incorrect maintenance code.";
                FocusBreaker();
                return;
            }

            powerOn = true;
            CloseBreaker();
            if (recordsGlow != null) recordsGlow.SetActive(true);
            ShowMessage("Power restored. Check the records shelf.");
        }

        private void FocusBreaker()
        {
            breakerInput.Select();
            breakerInput.ActivateInputField();
        }

        public void ReadRecords(string recordsClue)
        {
            if (!CanInteract) return;
            if (!powerOn)
            {
                ShowMessage("The records area has no power.");
                return;
            }

            if (recordsPopup != null) recordsPopup.SetActive(true);
            else ShowMessage(recordsClue);
        }

        public void CloseRecords()
        {
            if (!IsOpen(recordsPopup)) return;
            recordsPopup.SetActive(false);
            if (hasWardKey) return;
            hasWardKey = true;
            if (keyIndicator != null) keyIndicator.SetActive(true);
            ShowMessage("Ward Key collected.");
        }

        public void UseWardDoor(SpriteRenderer doorRenderer, Sprite openDoorSprite)
        {
            if (!CanInteract) return;
            if (!hasWardKey)
            {
                ShowMessage("The ward door is locked. Find the Ward Key.");
                return;
            }

            if (doorRenderer == null || openDoorSprite == null)
            {
                ShowMessage("The ward door is unavailable.");
                return;
            }

            if (string.IsNullOrWhiteSpace(wardSceneName) || !Application.CanStreamedLevelBeLoaded(wardSceneName))
            {
                ShowMessage("The Ward scene is missing from Scenes In Build.");
                return;
            }

            openingDoor = true;
            doorRenderer.sprite = openDoorSprite;
            StartCoroutine(LoadWard());
        }

        private IEnumerator LoadWard()
        {
            yield return new WaitForSeconds(0.4f);
            SceneManager.LoadScene(wardSceneName);
        }

        private void ShowMessage(string message)
        {
            if (messageText == null) return;
            if (messageTimer != null) StopCoroutine(messageTimer);
            messageText.text = message;
            if (messageBackdrop != null) messageBackdrop.SetActive(!string.IsNullOrEmpty(message));
            messageTimer = StartCoroutine(ClearMessage());
        }

        private IEnumerator ClearMessage()
        {
            yield return new WaitForSeconds(3f);
            messageText.text = string.Empty;
            if (messageBackdrop != null) messageBackdrop.SetActive(false);
            messageTimer = null;
        }
    }
}