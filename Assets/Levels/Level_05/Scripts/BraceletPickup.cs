using Distorted.SystemUI;
using UnityEngine;

namespace Levels.Level5
{
    public sealed class BraceletPickup : MonoBehaviour
    {
        [SerializeField] private MiraHealth miraHealth;
        [SerializeField] private WardEnding ward;
        [SerializeField, Range(1, MiraHealth.MaxHearts)] private int heartsToHeal = 1;

        public bool Consumed { get; private set; }

        public void PickUp()
        {
            if (Consumed) return;
            if (miraHealth.Hearts >= MiraHealth.MaxHearts)
            {
                ward.ShowStatus("Mira's health is already full.");
                return;
            }

            Consumed = true;
            miraHealth.Heal(heartsToHeal);
            gameObject.SetActive(false);
            ward.ShowStatus("Matching Bracelets restored health.");
        }
    }
}