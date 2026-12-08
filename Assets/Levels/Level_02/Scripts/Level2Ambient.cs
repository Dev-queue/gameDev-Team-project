using System.Collections;
using UnityEngine;

namespace Levels.Level2
{
    // background life: far fireworks and falling leaves in the day, rain and lightning at night,
    // and the big fireworks show at the end
    public class Level2Ambient : MonoBehaviour
    {
        public Transform cam;
        public ParticleSystem rain;     // child of the main camera so it always covers the screen
        public ParticleSystem leaves;   // child of the main camera too

        // firework colors
        Color[] colors = {
            new Color(1f, 0.55f, 0.65f), new Color(1f, 0.85f, 0.45f), new Color(0.6f, 0.85f, 1f),
            new Color(0.85f, 0.6f, 1f), new Color(1f, 0.7f, 0.4f), new Color(0.7f, 1f, 0.75f) };

        bool night;
        bool celebrating;      // true during the end fireworks show
        float fireworkTimer;   // countdown to the next far firework
        float lightningTimer;  // countdown to the next sky lightning

        void Start()
        {
            SetNight(night);
        }

        // the manager calls this when day/night changes
        public void SetNight(bool isNight)
        {
            night = isNight;
            if (night)
            {
                rain.Play();     // rain on
                leaves.Stop();   // leaves off
            }
            else
            {
                rain.Stop();
                rain.Clear();    // remove the drops already falling
                leaves.Play();
            }
            fireworkTimer = 1f;
            lightningTimer = 3f;
        }

        // picks a random color from the list
        Color RandomColor()
        {
            return colors[Random.Range(0, colors.Length)];
        }

        void Update()
        {
            // ---------- day: small fireworks far away ----------
            if (!night && !celebrating)
            {
                fireworkTimer -= Time.deltaTime;
                if (fireworkTimer <= 0f)
                {
                    fireworkTimer = Random.Range(1.4f, 3.2f);   // next one in 1.4 to 3.2 sec
                    float x = cam.position.x + Random.Range(-8f, 8f);   // somewhere on screen
                    Vector3 from = new Vector3(x, -1.5f, 0f);
                    Vector3 to = new Vector3(x + Random.Range(-1f, 1f), Random.Range(2.3f, 4.6f), 0f);
                    Level2FX.Instance.Rocket(from, to, RandomColor(), true);   // true = far, behind the buildings
                    Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.firework, 0.12f);   // very quiet, its far
                }
            }

            // ---------- night: lightning in the sky ----------
            if (night)
            {
                lightningTimer -= Time.deltaTime;
                if (lightningTimer <= 0f)
                {
                    lightningTimer = Random.Range(5f, 10f);   // next one in 5 to 10 sec
                    StartCoroutine(SkyLightning());
                }
            }
        }

        IEnumerator SkyLightning()
        {
            float x = cam.position.x + Random.Range(-7f, 7f);
            Vector3 top = new Vector3(x, 6.5f, 0f);
            Vector3 bottom = new Vector3(x + Random.Range(-2.5f, 2.5f), Random.Range(0.5f, 2.5f), 0f);
            Level2FX.Instance.Bolt(top, bottom, 0.1f, true);   // thin far bolt
            Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.thunder, 0.35f);

            // two quick flashes then a small shake (the thunder)
            Level2FX.Instance.Flash(new Color(0.85f, 0.9f, 1f, 0.45f), 0.25f);
            yield return new WaitForSeconds(0.12f);
            Level2FX.Instance.Flash(new Color(0.85f, 0.9f, 1f, 0.3f), 0.35f);
            yield return new WaitForSeconds(0.35f);
            Level2FX.Instance.Shake(0.07f, 0.35f);
        }

        // the fireworks show when the level is done
        public void Celebrate()
        {
            StartCoroutine(CelebrateRoutine());
        }

        IEnumerator CelebrateRoutine()
        {
            celebrating = true;
            for (int i = 0; i < 16; i++)   // 16 rockets
            {
                float x = cam.position.x + Random.Range(-7f, 7f);
                Vector3 from = new Vector3(x, -3.5f, 0f);
                Vector3 to = new Vector3(x + Random.Range(-1.5f, 1.5f), Random.Range(0.5f, 4f), 0f);
                Level2FX.Instance.Rocket(from, to, RandomColor(), false);   // false = big ones in front
                Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.firework, 0.4f);
                yield return new WaitForSeconds(Random.Range(0.12f, 0.3f));   // small random gap between rockets
            }
            celebrating = false;
        }
    }
}
