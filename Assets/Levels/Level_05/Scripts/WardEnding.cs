using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level5
{
    public class WardEnding : MonoBehaviour
    {
        [SerializeField] private GameObject revealPanel;
        [SerializeField] private PlayerControl mira;
        [SerializeField] private Rigidbody2D miraBody;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private GameObject statusBackdrop;
        [SerializeField] private string level6SceneName;

        public Transform roomSpawn;
        public Transform corridorReturnSpawn;
        public CameraFollow cameraFollow;
        public float roomLeft;
        public float roomWidth;
        public BoxCollider2D inspectionZone;
        public BoxCollider2D exitZone;
        public BoxCollider2D finalExitZone;
        public GameObject seatedPatient;
        public PatientRunTrigger escape;

        public bool IsOpen { get; private set; }
        public bool RoomEntered { get; private set; }
        public bool EvidenceRecorded { get; private set; }
        private bool loading;
        private bool warnedAboutDestination;
        private float hideStatusAt;
        private float corridorLeft;
        private float corridorWidth;

        private void Awake()
        {
            corridorLeft = cameraFollow.corridorStart;
            corridorWidth = cameraFollow.corridorWidth;
        }

        public void EnterRoom()
        {
            if (RoomEntered) return;
            RoomEntered = true;
            MoveMira(roomSpawn, roomLeft, roomWidth);
        }

        public void LeaveRoom()
        {
            if (!RoomEntered || IsOpen) return;
            if (!EvidenceRecorded)
            {
                ShowStatus("Examine the evidence before leaving Room 207.");
                return;
            }
            if (!escape.HasReachedDoor)
            {
                ShowStatus("Wait for the Patient to reach the door.");
                return;
            }

            RoomEntered = false;
            MoveMira(corridorReturnSpawn, corridorLeft, corridorWidth);
        }

        private void MoveMira(Transform destination, float left, float width)
        {
            HideStatus();
            miraBody.velocity = Vector2.zero;
            miraBody.position = destination.position;
            miraBody.transform.position = destination.position;
            Physics2D.SyncTransforms();
            cameraFollow.corridorStart = left;
            cameraFollow.corridorWidth = width;
            cameraFollow.SnapToTarget();
        }

        private void Update()
        {
            if (hideStatusAt > 0f && Time.unscaledTime >= hideStatusAt) HideStatus();
            if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) FinishInspection();
        }

        public void OpenReveal()
        {
            if (!RoomEntered || IsOpen || EvidenceRecorded) return;
            HideStatus();
            IsOpen = true;
            miraBody.velocity = Vector2.zero;
            revealPanel.SetActive(true);
        }

        public void FinishInspection()
        {
            if (!IsOpen || EvidenceRecorded) return;
            IsOpen = false;
            EvidenceRecorded = true;
            revealPanel.SetActive(false);

            escape.BeginRun();
        }

        public void ContinueToLevel6()
        {
            if (RoomEntered || loading) return;
            if (!EvidenceRecorded || !escape.HasReachedDoor)
            {
                ShowStatus("Complete the Room 207 encounter before leaving the Ward.");
                return;
            }

            if (string.IsNullOrWhiteSpace(level6SceneName) ||
                !Application.CanStreamedLevelBeLoaded(level6SceneName))
            {
                ShowStatus("The next scene is unavailable.");
                if (!warnedAboutDestination)
                {
                    warnedAboutDestination = true;
                    Debug.LogWarning("Level 5 exit: assign Level 6 Scene Name on Ward Ending (WardEnding) and enable the destination in Scenes In Build.", this);
                }
                return;
            }

            loading = true;
            mira.enabled = false;
            miraBody.velocity = Vector2.zero;
            SceneManager.LoadScene(level6SceneName);
        }

        public void ShowStatus(string message)
        {
            statusText.text = message;
            statusBackdrop.SetActive(true);
            statusText.gameObject.SetActive(true);
            hideStatusAt = Time.unscaledTime + 3f;
        }

        private void HideStatus()
        {
            statusText.gameObject.SetActive(false);
            statusBackdrop.SetActive(false);
            hideStatusAt = 0f;
        }
    }
}