using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class DoorSlot : LevelInteractable
    {
        public Inventory inventory;
        public LevelItem fragment;
        public GameObject placedVisual;
        public string prompt;

        public bool IsFilled { get; private set; }
        public event Action Filled;

        public override string Prompt => prompt;
        public override bool CanInteract => inventory && !IsFilled && inventory.Has(fragment);

        public override void Interact()
        {
            if (!CanInteract) return;
            if (!inventory.Use(fragment)) return;

            IsFilled = true;
            if (placedVisual)
                placedVisual.SetActive(true);

            var audio = AudioManager.Instance;
            if (audio) audio.PlayMusicSFX(audio.fragmentPlaced);
            Filled?.Invoke();
        }
    }
}
