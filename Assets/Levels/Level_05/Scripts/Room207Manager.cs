using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level5
{
    public class Room207Manager : MonoBehaviour
    {
        [Header("Mira and Checkpoint")]
        public PlayerControl miraController;
        public Rigidbody2D miraBody;
        public Transform miraCheckpoint;
        public Room207PlayerStats playerStats;

        [Header("Chaser and Whisper")]
        public Room207Chaser chaser;
        public Transform chaserSpawn;
        public AudioSource whisperSource;
        public AudioClip whisperClip;
        public float chaseDelay = 1.6f;

        [Header("Evidence UI")]
        public GameObject evidencePanel;
        public GameObject wristbandPage;
        public GameObject reportPage;
        public GameObject comparisonPage;
        public GameObject compareButton;
        public GameObject gameOverPanel;
        public TMP_Text hintText;

        [Header("Exit Puzzle")]
        public GameObject falseDoor;
        public GameObject realDoorSymbol;
        public string level6SceneName;

        private bool readWristband;
        private bool readReport;
        private bool comparedEvidence;
        private bool escapeStarted;
        private bool chaseActive;
        private bool mirrorUsed;
        private bool busy;

        public bool CanInteract =>
            !busy && !evidencePanel.activeSelf && !gameOverPanel.activeSelf;

        private void Start()
        {
            evidencePanel.SetActive(false);
            gameOverPanel.SetActive(false);
            realDoorSymbol.SetActive(false);
            chaser.gameObject.SetActive(false);

            playerStats.ResetStats();
            miraController.SetChaseActive(false);
            SetHint("");
        }

        private void Update()
        {
            if (evidencePanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            {
                CloseEvidence();
            }
        }

        // Open the cabinet and show the available evidence.
        public void OpenEvidence()
        {
            if (!CanInteract || escapeStarted)
            {
                return;
            }

            SetMiraMovement(false);
            ShowEvidencePage(null);
            evidencePanel.SetActive(true);
        }

        public void ShowWristband()
        {
            readWristband = true;
            ShowEvidencePage(wristbandPage);
        }

        public void ShowReport()
        {
            readReport = true;
            ShowEvidencePage(reportPage);
        }

        public void CompareEvidence()
        {
            if (!readWristband || !readReport)
            {
                return;
            }

            comparedEvidence = true;
            ShowEvidencePage(comparisonPage);
        }

        private void ShowEvidencePage(GameObject page)
        {
            wristbandPage.SetActive(page == wristbandPage);
            reportPage.SetActive(page == reportPage);
            comparisonPage.SetActive(page == comparisonPage);
            compareButton.SetActive(readWristband && readReport);
        }

        // Start the escape once the player closes the completed comparison.
        public void CloseEvidence()
        {
            if (!evidencePanel.activeSelf)
            {
                return;
            }

            evidencePanel.SetActive(false);

            if (comparedEvidence && !escapeStarted)
            {
                escapeStarted = true;
                StartCoroutine(StartEscape(true));
                return;
            }

            SetMiraMovement(true);
        }

        private IEnumerator StartEscape(bool playWhisper)
        {
            busy = true;
            SetMiraMovement(false);

            if (playWhisper && whisperSource != null && whisperClip != null)
            {
                whisperSource.PlayOneShot(whisperClip);
                yield return new WaitForSeconds(chaseDelay);
            }

            chaser.gameObject.SetActive(true);
            chaser.PlaceAt(chaserSpawn.position);
            chaser.BeginChase(miraBody);

            chaseActive = true;
            miraController.SetChaseActive(true);
            SetMiraMovement(true);
            SetHint("Use the cracked mirror to find the real exit.");
            busy = false;
        }

        // A capture spends one life and restarts from the cabinet.
        public void CaptureMira()
        {
            if (!chaseActive || busy)
            {
                return;
            }

            busy = true;
            chaseActive = false;
            chaser.StopChase();
            miraController.SetChaseActive(false);
            SetMiraMovement(false);
            playerStats.Capture();

            if (playerStats.Lives == 0)
            {
                SetHint("");
                gameOverPanel.SetActive(true);
                return;
            }

            StartCoroutine(RespawnMira());
        }

        private IEnumerator RespawnMira()
        {
            SetHint("Caught. Try again.");
            yield return new WaitForSeconds(0.6f);

            MoveMiraToCheckpoint();
            playerStats.RestoreHealth();
            yield return StartCoroutine(StartEscape(false));
        }

        public void RetryFromCheckpoint()
        {
            if (!gameOverPanel.activeSelf)
            {
                return;
            }

            gameOverPanel.SetActive(false);
            playerStats.ResetStats();
            MoveMiraToCheckpoint();
            StartCoroutine(StartEscape(false));
        }

        private void MoveMiraToCheckpoint()
        {
            miraBody.position = miraCheckpoint.position;
            miraBody.velocity = Vector2.zero;
        }

        // Reveal the marked door and end the pursuit.
        public void UseMirror()
        {
            if (!CanInteract || !chaseActive || mirrorUsed)
            {
                return;
            }

            mirrorUsed = true;
            chaseActive = false;
            chaser.StopChase();
            chaser.gameObject.SetActive(false);
            miraController.SetChaseActive(false);

            falseDoor.SetActive(false);
            realDoorSymbol.SetActive(true);
            SetHint("The ward symbol marks the real door.");
        }

        public void TryFalseDoor()
        {
            if (escapeStarted && !mirrorUsed)
            {
                SetHint("Use the cracked mirror at the inspection spot.");
            }
        }

        public void TryRealDoor()
        {
            if (!mirrorUsed)
            {
                SetHint("Use the cracked mirror at the inspection spot.");
                return;
            }

            if (string.IsNullOrWhiteSpace(level6SceneName) ||
                !Application.CanStreamedLevelBeLoaded(level6SceneName))
            {
                Debug.LogError(
                    "Set Level 6 Scene Name and enable it in Scenes In Build.",
                    this
                );
                return;
            }

            busy = true;
            SetMiraMovement(false);
            SceneManager.LoadScene(level6SceneName);
        }

        private void SetMiraMovement(bool allowMovement)
        {
            miraController.enabled = allowMovement;
            miraBody.velocity = Vector2.zero;
        }

        private void SetHint(string message)
        {
            if (hintText != null)
            {
                hintText.text = message;
            }
        }
    }
}
