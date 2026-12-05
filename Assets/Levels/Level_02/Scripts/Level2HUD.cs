using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level2
{
    // Hearts, speed boost, tools (Toy Heartgun ammo, Pocket Watch charge) and the memory fragment counter.
    public class Level2HUD : MonoBehaviour
    {
        public Level2PlayerMovement player;
        public Level2Tools tools;
        public Image hearts;
        public Sprite[] heartSprites;   // index = hearts left (0-3)
        public Image boost;
        public Sprite[] boostSprites;   // index = seconds left (0-5)
        public Image gun;
        public Sprite[] gunSprites;     // index = ammo (0-2)
        public Image watch;
        public Sprite watchReady, watchEmpty, watchHalf;
        public Text fragmentsText;

        void Update()
        {
            if (player == null) return;
            hearts.sprite = heartSprites[Mathf.Clamp(player.Hearts, 0, heartSprites.Length - 1)];
            bool boosting = player.BoostLeft > 0f;
            boost.gameObject.SetActive(boosting);
            if (boosting) boost.sprite = boostSprites[Mathf.Clamp(Mathf.CeilToInt(player.BoostLeft), 0, boostSprites.Length - 1)];

            gun.gameObject.SetActive(tools.hasGun);
            if (tools.hasGun) gun.sprite = gunSprites[Mathf.Clamp(tools.Ammo, 0, gunSprites.Length - 1)];

            watch.gameObject.SetActive(tools.hasWatch);
            if (tools.hasWatch)
            {
                if (tools.WatchActive || tools.WatchCooldownLeft > tools.watchCooldown * 0.5f) watch.sprite = watchEmpty;
                else if (tools.WatchCooldownLeft > 0f) watch.sprite = watchHalf;
                else watch.sprite = watchReady;
            }

            var m = Level2Manager.Instance;
            if (m != null && fragmentsText != null) fragmentsText.text = m.Fragments + " / " + m.totalFragments;
        }
    }
}
