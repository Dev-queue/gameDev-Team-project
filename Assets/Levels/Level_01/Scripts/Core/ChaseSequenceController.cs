using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Distorted.LevelOne
{
    
    public sealed class ChaseSequenceController : MonoBehaviour
    {
        public static ChaseSequenceController Instance { get; private set; }

        public LevelHud hud;
        public PlayerController2D player;
        public ShadowController shadow;
        public DoorController frontDoor;
        public SlowMotionZoom slowMotionZoom;
        public Transform doorFocus;
        public ChaseLightingController lighting;

        public bool IsEnding { get; private set; }

        private bool caught;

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
            
            LevelOneProgress.EnsureChaseItems();
            LevelOneProgress.RunStarted = true;
            LevelOneProgress.MarkCheckpoint("Stairs");

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayChaseMusic();

            if (lighting != null)
                lighting.BeginChase();

            if (hud != null)
            {
                hud.FadeIn();
                hud.ShowTitle("The Chase");
                hud.RefreshItemIcons();
                hud.SetObjective("Reach the front door.");
                hud.HidePrompt();
            }

            StartCoroutine(IntroRoutine());
        }

        private IEnumerator IntroRoutine()
        {
            yield return new WaitForSeconds(0.7f);

            if (hud != null)
                hud.ShowDialogue("Do not look back. Just run.");

            yield return new WaitForSeconds(2.4f);

            if (shadow != null)
                shadow.ActivatePatrol();

            if (lighting != null)
                lighting.Pulse();

            yield return new WaitForSeconds(1.5f);

            if (!IsEnding && !caught && hud != null)
                hud.ShowWarning("RUN.", 1.2f);
        }

        public void RefreshObjective()
        {
            if (hud == null)
                return;

            hud.SetObjective(LevelOneProgress.HasAllExitItems
                ? "Reach the front door."
                : "Find the missing items.");
        }

        public void BeginEnding()
        {
            if (IsEnding || caught)
                return;

            IsEnding = true;

            if (player != null)
                player.SetControlLocked(true);

            if (shadow != null)
                shadow.Freeze();

            if (hud != null)
            {
                hud.SetObjective("");
                hud.ShowDialogue("The light holds her back. The front door...");
            }

            if (frontDoor != null)
                frontDoor.Open();

            StartCoroutine(EndingRoutine());
        }

        private IEnumerator EndingRoutine()
        {
            yield return new WaitForSeconds(1.4f);

            if (slowMotionZoom != null && doorFocus != null)
                slowMotionZoom.Play(doorFocus);

            yield return new WaitForSecondsRealtime(2.1f);
            OnEndingZoomFinished();
        }

        public void OnEndingZoomFinished()
        {
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayLevelWin();

            if (hud == null)
                return;

            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
                hud.FadeOutAndLoad(string.Empty);
            else
                hud.ShowEndCard();
        }

        public void OnPlayerCaught()
        {
            caught = true;
            if (shadow != null)
                shadow.Freeze();
        }
    }
}
