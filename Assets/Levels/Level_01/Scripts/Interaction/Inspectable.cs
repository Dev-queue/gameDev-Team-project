using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class Inspectable : InteractableBase
    {
        [TextArea(2, 5)]
        public string message = "...";

        public bool onlyOnce;
        public bool markScrapbookClue;   
        private bool wasUsed;

        public override bool CanInteract(PlayerController2D player)
        {
            return base.CanInteract(player) && !(onlyOnce && wasUsed);
        }

        public override void Interact(PlayerController2D player)
        {
            wasUsed = true;
            if (markScrapbookClue && LevelOneSharedUiBridge.Instance != null)
                LevelOneSharedUiBridge.Instance.RegisterBedsideNoteRead();

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayPageTurn();
            LevelHud.Instance.ShowDialogue(message);
        }
    }
}
