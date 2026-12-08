using UnityEngine;

namespace Levels.Level2
{
    // night trap: a ring on the ground glows and blinks as a warning, then lightning hits that spot
    public class Level2LightningTrap : MonoBehaviour
    {
        public SpriteRenderer warning;   // the ring on the ground
        public float period = 4.5f;      // one strike every 4.5 sec
        public float warnTime = 1.3f;    // the ring warns in the last 1.3 sec before a strike
        public float offset;             // so traps next to each other dont strike at the same time
        public float radius = 1f;        // mira gets hurt if shes this close
        public float groundY = -3.6f;    // where the bolt hits

        float timer;
        Vector3 normalScale;   // the ring's normal size

        void Awake()
        {
            normalScale = warning.transform.localScale;
        }

        void OnEnable()
        {
            timer = offset;   // each trap starts at a different time
        }

        void Update()
        {
            // only works at night
            if (!Level2Manager.Instance.isNight)
            {
                warning.color = Color.clear;   // invisible in the day
                return;
            }

            timer += Time.deltaTime * Level2Tools.EnemyTimeScale;   // slower with the pocket watch

            // time to strike, then start counting again
            if (timer >= period)
            {
                timer -= period;
                Strike();
            }

            if (timer >= period - warnTime)
            {
                // warning: orange ring that grows and blinks
                float progress = (timer - (period - warnTime)) / warnTime;   // 0 -> 1 during the warning
                bool blinkOn = (int)(timer * 8f) % 2 == 0;                   // on/off fast = blinking
                float alpha = 0.3f;
                if (blinkOn) alpha = 0.3f + 0.6f * progress;                 // brighter as the strike gets closer
                warning.color = new Color(1f, 0.6f + 0.3f * progress, 0.35f, alpha);
                warning.transform.localScale = normalScale * (0.7f + 0.4f * progress);   // grows
            }
            else
            {
                // calm: very faint blue ring
                warning.color = new Color(0.7f, 0.8f, 1f, 0.1f);
                warning.transform.localScale = normalScale * 0.7f;
            }
        }

        void Strike()
        {
            Vector3 ground = new Vector3(transform.position.x, groundY, 0f);                           // where it hits
            Vector3 sky = new Vector3(transform.position.x + Random.Range(-0.8f, 0.8f), 7f, 0f);       // where it starts

            Level2FX.Instance.Bolt(sky, ground, 0.2f, false);                                   // draw the bolt
            Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.thunder, 0.8f);     // thunder
            Level2FX.Instance.Flash(new Color(0.9f, 0.95f, 1f, 0.4f), 0.22f);                   // white flash
            Level2FX.Instance.Shake(0.22f, 0.25f);
            Level2FX.Instance.Sparkle(ground + Vector3.up * 0.2f, new Color(0.6f, 0.85f, 1f), 26);
            Level2FX.Instance.Debris(ground, new Color(0.35f, 0.33f, 0.4f), 10);

            // is mira standing in the ring?
            Vector3 mira = Level2Manager.Instance.player.transform.position;
            if (Mathf.Abs(mira.x - transform.position.x) < radius && mira.y < groundY + 2.3f)
            {
                Level2Manager.Instance.PlayerHurt("Lightning struck Mira!");
            }
        }
    }
}
