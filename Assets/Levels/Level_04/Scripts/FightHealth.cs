using System;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level4
{
    public sealed class FightHealth : MonoBehaviour
    {
        public Image[] hearts;
        [SerializeField] private Image heartStrip;
        [SerializeField] private Sprite[] heartStates;
        private int remaining = 3;
        public event Action Depleted;

        private void Awake() => RefreshHeartStrip();

        private void RefreshHeartStrip()
        {
            if (heartStrip && heartStates != null && heartStates.Length > remaining)
                heartStrip.sprite = heartStates[remaining];
        }
        public bool LoseHeart()
        {
            if (remaining == 0) return false;
            remaining--;
            var audio = AudioManager.Instance;
            if (audio) audio.PlayMusicSFX(remaining == 0 ? audio.defeat : audio.loseHeart);
            RefreshHeartStrip();
            if (!heartStrip && remaining < hearts.Length && hearts[remaining]) hearts[remaining].color = new Color(.26f, .22f, .28f, .45f);
            if (remaining == 0) Depleted?.Invoke();
            return remaining > 0;
        }
    }
}
