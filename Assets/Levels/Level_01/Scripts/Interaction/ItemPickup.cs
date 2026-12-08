using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class ItemPickup : InteractableBase
    {
        public enum ItemKind
        {
            Teddy,
            MusicBox,
            Photo
        }

        public ItemKind kind;
        public string pickupMessage = "I picked it up.";

        public override bool CanInteract(PlayerController2D player)
        {
            if (!base.CanInteract(player))
                return false;

            if (kind == ItemKind.Photo)
                return LevelOneProgress.HasTeddy && LevelOneProgress.HasMusicBox;

            return true;
        }

        public override void Interact(PlayerController2D player)
        {
            if (kind == ItemKind.Photo && (!LevelOneProgress.HasTeddy || !LevelOneProgress.HasMusicBox))
            {
                LevelHud.Instance.ShowDialogue("I cannot leave without Teddy and my music box. I should find them first.");
                return;
            }

            switch (kind)
            {
                case ItemKind.Teddy:
                    LevelOneProgress.HasTeddy = true;
                    break;
                case ItemKind.MusicBox:
                    LevelOneProgress.HasMusicBox = true;
                    break;
                case ItemKind.Photo:
                    LevelOneProgress.HasPhoto = true;
                    break;
            }

            LevelHud.Instance.SetItem(kind, true);
            LevelHud.Instance.ShowDialogue(pickupMessage);
            LevelHud.Instance.HidePrompt();
            player.SpawnDust(10);

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayCollect();

            if (kind == ItemKind.Photo && LevelOneSharedUiBridge.Instance != null)
            {
                SpriteRenderer renderer = GetComponent<SpriteRenderer>();
                LevelOneSharedUiBridge.Instance.RegisterPhotographCollected(renderer != null ? renderer.sprite : null);
            }

            if (kind == ItemKind.Photo && RoomSequenceController.Instance != null)
                RoomSequenceController.Instance.OnPhotoTaken();
            else if (RoomSequenceController.Instance != null)
                RoomSequenceController.Instance.RefreshObjective();

            gameObject.SetActive(false);
        }
    }
}
