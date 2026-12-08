using TMPro;
using UnityEngine;

namespace Levels.Level5
{
    public class Room207PlayerStats : MonoBehaviour
    {
        public int maxHealth = 3;
        public int startingLives = 3;
        public TMP_Text statsText;

        public int Health { get; private set; }
        public int Lives { get; private set; }

        // Set the starting stats for a new attempt.
        public void ResetStats()
        {
            Health = maxHealth;
            Lives = startingLives;
            UpdateHUD();
        }

        // A capture costs one life.
        public void Capture()
        {
            Health = 0;
            Lives = Mathf.Max(0, Lives - 1);
            UpdateHUD();
        }

        // Restore health after Mira respawns.
        public void RestoreHealth()
        {
            Health = maxHealth;
            UpdateHUD();
        }

        private void UpdateHUD()
        {
            if (statsText != null)
            {
                statsText.text = "Health: " + Health + "    Lives: " + Lives;
            }
        }
    }
}
