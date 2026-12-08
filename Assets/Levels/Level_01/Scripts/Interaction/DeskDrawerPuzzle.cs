using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class DeskDrawerPuzzle : InteractableBase
    {
        public PuzzlePanelUI panel;
        public GameObject drawerClosed;
        public GameObject drawerOpen;
        public GameObject photoPiece;
        public int[] solution = new int[] { 0, 1, 2 }; 
        public bool solved;

        private bool interactionLocked;

        public bool InteractionLocked { get { return interactionLocked; } }

        private void Start()
        {
            if (LevelOneProgress.DrawerSolved)
                ApplySolvedState();
            else if (photoPiece != null)
                photoPiece.SetActive(false);
        }

        public override bool CanInteract(PlayerController2D player)
        {
            return base.CanInteract(player) && !interactionLocked && !solved;
        }

        public override void Interact(PlayerController2D player)
        {
            if (solved || interactionLocked)
                return;

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayDoorOpen();

            if (panel != null)
                panel.Open(this);
        }

        public bool IsCorrect(System.Collections.Generic.List<int> attempt)
        {
            if (attempt == null || attempt.Count != solution.Length)
                return false;

            for (int i = 0; i < solution.Length; i++)
                if (attempt[i] != solution[i])
                    return false;

            return true;
        }

        public void OnSolved()
        {
            solved = true;
            LevelOneProgress.DrawerSolved = true;
            ApplySolvedState();

            if (LevelOneProgress.HasTeddy && LevelOneProgress.HasMusicBox)
                LevelHud.Instance.ShowDialogue("The lock clicks. The drawer slides open... a torn photograph.");
            else
                LevelHud.Instance.ShowDialogue("The drawer opens. The photograph is here, but I need Teddy and my music box first.");

            if (RoomSequenceController.Instance != null)
                RoomSequenceController.Instance.RefreshObjective();
        }

        private void ApplySolvedState()
        {
            solved = true;
            interactionLocked = true;
            prompt = string.Empty;
            if (drawerClosed != null)
                drawerClosed.SetActive(false);
            if (drawerOpen != null)
                drawerOpen.SetActive(true);
            if (photoPiece != null && !LevelOneProgress.HasPhoto)
                photoPiece.SetActive(true);
        }
    }
}
