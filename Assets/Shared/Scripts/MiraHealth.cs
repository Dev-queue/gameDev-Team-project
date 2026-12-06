using System;
using UnityEngine;

namespace Distorted.SystemUI
{
    public sealed class MiraHealth : MonoBehaviour
    {
        public const int MaxHearts = 3;
        public int Hearts { get; private set; } = MaxHearts;
        public event Action<int> HeartsChanged;

        public void TakeDamage(int hearts) => SetHearts(Hearts - Mathf.Clamp(hearts, 0, MaxHearts));
        public void Heal(int hearts) => SetHearts(Hearts + Mathf.Clamp(hearts, 0, MaxHearts));

        [ContextMenu("Lose one heart")]
        private void LoseOneHeart() => TakeDamage(1);

        [ContextMenu("Restore all hearts")]
        private void RestoreAllHearts() => Heal(MaxHearts);

        private void SetHearts(int hearts)
        {
            int next = Mathf.Clamp(hearts, 0, MaxHearts);
            if (next == Hearts)
                return;
            Hearts = next;
            HeartsChanged?.Invoke(Hearts);
        }
    }
}
