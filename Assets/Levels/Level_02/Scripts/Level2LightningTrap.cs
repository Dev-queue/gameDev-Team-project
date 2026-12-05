using UnityEngine;

namespace Levels.Level2
{
    // Night trap: a glowing ring warns on the ground, then lightning strikes that exact spot.
    public class Level2LightningTrap : MonoBehaviour
    {
        public SpriteRenderer warning;
        public float period = 4.5f;
        public float warnTime = 1.3f;
        public float offset;
        public float radius = 1.0f;
        public float groundY = -3.6f;

        float t, lastCycle;
        Vector3 baseScale;

        void Awake() { baseScale = warning.transform.localScale; }
        void OnEnable() { t = offset; lastCycle = 0f; }

        void Update()
        {
            var m = Level2Manager.Instance;
            if (m == null || !m.IsNight) { warning.color = new Color(1f, 1f, 1f, 0f); return; }
            t += Time.deltaTime * Level2Tools.EnemyTimeScale;
            float cycle = t % period;
            float warnStart = period - warnTime;
            if (cycle >= warnStart)
            {
                float k = (cycle - warnStart) / warnTime;
                warning.color = new Color(1f, 0.55f + 0.3f * k, 0.35f, 0.25f + 0.65f * Mathf.PingPong(k * 7f, 1f) * k);
                warning.transform.localScale = baseScale * (0.7f + 0.4f * k);
            }
            else
            {
                warning.color = new Color(0.7f, 0.8f, 1f, 0.1f);
                warning.transform.localScale = baseScale * 0.7f;
            }
            if (cycle < lastCycle) Strike();
            lastCycle = cycle;
        }

        void Strike()
        {
            var fx = Level2FX.Instance;
            Vector3 ground = new Vector3(transform.position.x, groundY, 0f);
            fx.Bolt(new Vector3(transform.position.x + Random.Range(-0.8f, 0.8f), 7f, 0f), ground, 0.2f);
            fx.Flash(new Color(0.9f, 0.95f, 1f, 0.4f), 0.22f);
            fx.Shake(0.22f, 0.25f);
            fx.Sparkle(ground + Vector3.up * 0.2f, new Color(0.6f, 0.85f, 1f), 26);
            fx.Debris(ground, new Color(0.35f, 0.33f, 0.4f, 0.9f), 10);

            var p = Level2Manager.Instance.player;
            if (Mathf.Abs(p.transform.position.x - transform.position.x) < radius && p.transform.position.y < groundY + 2.3f)
                Level2Manager.Instance.PlayerHurt("Lightning struck Mira!");
        }
    }
}
