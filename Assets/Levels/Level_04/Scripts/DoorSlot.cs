using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class DoorSlot : LevelInteractable
    {
        [SerializeField] private Inventory inventory;
        [SerializeField] private LevelItem fragment;
        [SerializeField] private GameObject placedVisual;
        [SerializeField] private string prompt;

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

            Filled?.Invoke();
        }
    }
}
