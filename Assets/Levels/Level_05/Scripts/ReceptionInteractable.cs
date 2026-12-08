using UnityEngine;

namespace Levels.Level5
{
    public class ReceptionInteractable : MonoBehaviour
    {

        public enum InteractionType
        {
            Register,
            PowerSwitch,
            RecordsShelf,
            WardDoor
        }

        public InteractionType interactionType;
        public ReceptionManager receptionManager;

        [TextArea]
        public string recordsClue;

        public SpriteRenderer doorRenderer;
        public Sprite openDoorSprite;

        public void Interact()
        {
            switch (interactionType)
            {
                case InteractionType.Register:
                    receptionManager.ReadRegister();
                    break;

                case InteractionType.PowerSwitch:
                    receptionManager.OpenBreaker();
                    break;

                case InteractionType.RecordsShelf:
                    receptionManager.ReadRecords(recordsClue);
                    break;

                case InteractionType.WardDoor:
                    receptionManager.UseWardDoor(doorRenderer, openDoorSprite);
                    break;
            }
        }

    }
}
