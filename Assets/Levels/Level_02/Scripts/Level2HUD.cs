using UnityEngine;
using UnityEngine.UI; //*for img and txt

namespace Levels.Level2
{
    // The screen info: hearts, speed boost, heartgun ammo, pocket watch and memory fragments.
    public class Level2HUD : MonoBehaviour
    {
        public Level2PlayerMovement player; //*mira script 1
        public Level2Tools tools;//*mira script 2

        public Image hearts;
        public Sprite[] heartSprites;   // *picture number = hearts left (0 to 3), so i ts an array of sprite

        public Image boost; //*the paper airplane boost icon
        public Sprite[] boostSprites;   // picture number = seconds of boost left (0 to 5) //* arrayf spirtes

        public Image gun;
        public Sprite[] gunSprites;     // picture number = bulets left (0 to 2)

        public Image watch; //*the icon itslef
        //*the sprites
        public Sprite watchReady;
        public Sprite watchEmpty;
        public Sprite watchHalf;

        public Text fragmentsText; //*memory fragmets parts

        void Update()
        {
            //*this shows the pic of how many hearts does mira have
            hearts.sprite = heartSprites[Mathf.Clamp(player.hearts, 0, heartSprites.Length - 1)];

            // speed boost (only shown while it's on) of airplaneee
            bool boosting = player.boostTimer > 0f;
            boost.gameObject.SetActive(boosting); //*if we are boosing the show the icon
            if (boosting)
            {
                int secondsLeft = Mathf.CeilToInt(player.boostTimer); //*ceil cause we will use it into the array index
                boost.sprite = boostSprites[Mathf.Clamp(secondsLeft, 0, boostSprites.Length - 1)]; //*show the picture for that numer
            }
//same idea
            // heartgun (only after Mira finds it)
            gun.gameObject.SetActive(tools.hasGun);
            if (tools.hasGun) gun.sprite = gunSprites[Mathf.Clamp(tools.ammo, 0, gunSprites.Length - 1)];

            // pocket watch: empty -> half -> ready while it recharges
            watch.gameObject.SetActive(tools.hasWatch); //*if mira found the watch
            
            /////////////////////////////////////////////
            /// // pocket watch icon like a battery: empty after use, half when almost charged, ready when Z can be used again
            if (tools.hasWatch)
            {
                if (tools.watchTimer > 0f || tools.cooldownTimer > tools.watchCooldown / 2f) watch.sprite = watchEmpty;
                else if (tools.cooldownTimer > 0f) watch.sprite = watchHalf;
                else watch.sprite = watchReady;
            }
        /////////////////////////////////////////////
            // memory fragments
            fragmentsText.text = Level2Manager.Instance.fragments + " / " + Level2Manager.Instance.totalFragments;
        }
    }
}
