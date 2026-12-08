using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class FrontDoorInteractable : InteractableBase
    {
        public DoorController door;
        public ChaseSequenceController chase;

        public override bool CanInteract(PlayerController2D player)
        {
            return base.CanInteract(player) && (chase == null || !chase.IsEnding);
        }

        public override void Interact(PlayerController2D player)
        {
            if (!LevelOneProgress.HasAllExitItems)
            {
                if (LevelOneAudio.Instance != null)
                    LevelOneAudio.Instance.PlayError();
                LevelHud.Instance.ShowDialogue("The door will not budge. I need Teddy, my music box, and the photograph.");
                return;
            }

            if (chase != null)
                chase.BeginEnding();
        }
    }
}
