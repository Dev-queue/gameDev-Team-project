using System.Collections;
using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class RoomSequenceController : MonoBehaviour
    {
        public static RoomSequenceController Instance { get; private set; }

        public LevelHud hud;
        public PlayerController2D player;
        public DoorController bedroomDoor;
        public ShadowController shadow;
        public GameObject darkCorner;
        public Sprite twinPhotoSprite;
        public MovingToyCar toyCar;

        private bool escapeStarted;
        private bool exiting;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Start()
        {
            if (!LevelOneProgress.RunStarted)
            {
                LevelOneProgress.ResetForNewRun();
                LevelOneProgress.RunStarted = true;
            }

            LevelOneProgress.MarkCheckpoint("Room");

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayRoomMusic();

            if (shadow != null)
                shadow.SetVisible(false);

            if (hud != null)
            {
                hud.FadeIn();
                hud.ShowTitle("The Room");
                hud.RefreshItemIcons();
                hud.HidePrompt();
            }

            RefreshObjective();
            StartCoroutine(IntroRoutine());
        }

        private IEnumerator IntroRoutine()
        {
            yield return new WaitForSeconds(0.8f);
            if (hud != null)
                hud.ShowDialogue("This room feels different tonight. The air is too still.");
            yield return new WaitForSeconds(3.2f);
            if (hud != null)
                hud.ShowDialogue("I need Teddy, my music box... and the photograph from the drawer.");
        }

        public void RefreshObjective()
        {
            if (hud == null)
                return;

            if (LevelOneProgress.HasPhoto)
                hud.SetObjective("RUN. Get out of the room.");
            else if (!LevelOneProgress.HasTeddy || !LevelOneProgress.HasMusicBox)
                hud.SetObjective("Find Teddy and my music box.");
            else if (LevelOneProgress.DrawerSolved)
                hud.SetObjective("Take the photograph from the desk drawer.");
            else
                hud.SetObjective("Solve the desk drawer and take the photograph.");
        }

        public void OnPhotoTaken()
        {
            if (escapeStarted)
                return;

            escapeStarted = true;
            StartCoroutine(EscapeRoutine());
        }

        private IEnumerator EscapeRoutine()
        {
            player.SetControlLocked(true);

            if (hud != null)
                hud.PlayMemoryFlash(twinPhotoSprite, "The photograph... two children. One of them is me.");

            yield return new WaitForSeconds(3.2f);

            if (hud != null)
                hud.ShowWarning("She's here.", 3f);

            yield return new WaitForSeconds(3f);

            if (darkCorner != null)
                darkCorner.SetActive(false);

            if (shadow != null)
                shadow.ActivateChase();

            if (LevelOneAudio.Instance != null)
            {
                LevelOneAudio.Instance.PlayChaseMusic();
                LevelOneAudio.Instance.PlayChaseStart(); 
            }

            if (bedroomDoor != null)
                bedroomDoor.Open();

            LevelOneProgress.BedroomDoorOpened = true;
            LevelOneProgress.ShadowAwakened = true;

            if (hud != null)
            {
                hud.SetObjective("RUN. Get out of the room.");
                hud.ShowDialogue("The door is open. Do not look back!");
            }

            player.SetControlLocked(false);
        }

        public void OnPlayerExitedRoom()
        {
            if (exiting || bedroomDoor == null || !bedroomDoor.IsOpen)
                return;

            exiting = true;
            LevelOneProgress.MarkCheckpoint("Stairs");

            if (hud != null)
                hud.FadeOutAndLoad("Level1_TheChase");
        }

        public void OnPlayerCaught()
        {
            if (shadow != null)
                shadow.Freeze();
        }
    }
}
