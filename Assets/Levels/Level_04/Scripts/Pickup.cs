using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class Pickup : LevelInteractable
    {
        public Inventory inventory;
        public LevelItem item;
        public string prompt;
        public ClockCabinet cabinet;
        public Cage cage;
        public event Action Collected;
        public override string Prompt => prompt;
        public override bool CanInteract => inventory && (!cabinet || cabinet.CanTakeFragment) && (!cage || cage.Accessible);

        public override void Interact()
        {
            if (!isActiveAndEnabled || !CanInteract || !inventory.Add(item)) return;
            if (cabinet) cabinet.Retire();
            var audio = AudioManager.Instance;
            if (audio) audio.PlayMusicSFX(audio.pickup);
            gameObject.SetActive(false);
            Collected?.Invoke();
        }
    }
}
