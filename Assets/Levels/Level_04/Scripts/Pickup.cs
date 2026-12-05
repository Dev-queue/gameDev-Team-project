using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class Pickup : LevelInteractable
    {
        [SerializeField] private Inventory inventory;
        [SerializeField] private LevelItem item;
        [SerializeField] private string prompt;
        [SerializeField] private ClockCabinet cabinet;
        [SerializeField] private Cage cage;
        public event Action Collected;
        public override string Prompt => prompt;
        public override bool CanInteract => inventory && (!cabinet || cabinet.CanTakeFragment) && (!cage || cage.Accessible);

        public override void Interact()
        {
            if (!isActiveAndEnabled || !CanInteract || !inventory.Add(item)) return;
            if (cabinet) cabinet.Retire();
            gameObject.SetActive(false);
            Collected?.Invoke();
        }
    }
}
