using System.Collections;
using UnityEngine;

namespace Levels.Level2
{
    // Background life: fireworks and falling leaves by day, rain and lightning storms by night, and the finale fireworks show.
    public class Level2Ambient : MonoBehaviour
    {
        public Transform cam;
        public Material alphaMaterial;
        public Material additiveMaterial;

        static readonly Color[] palette = {
            new Color(1f, 0.55f, 0.65f), new Color(1f, 0.85f, 0.45f), new Color(0.6f, 0.85f, 1f),
            new Color(0.85f, 0.6f, 1f), new Color(1f, 0.7f, 0.4f), new Color(0.7f, 1f, 0.75f) };

        ParticleSystem rain, leaves;
        bool night, celebrating;
        float nextFirework, nextLightning;

        void Start()
        {
            rain = MakeRain();
            leaves = MakeLeaves();
            SetNight(false);
        }

        public void SetNight(bool isNight)
        {
            night = isNight;
            if (rain == null) return;
            var re = rain.emission; re.enabled = isNight;
            var le = leaves.emission; le.enabled = !isNight;
            if (!isNight) rain.Clear();
            nextLightning = Time.time + 3f;
            nextFirework = Time.time + 1f;
        }

        void Update()
        {
            var fx = Level2FX.Instance;
            if (fx == null || cam == null) return;
            if (!night && !celebrating && Time.time > nextFirework)
            {
                nextFirework = Time.time + Random.Range(1.4f, 3.2f);
                float x = cam.position.x + Random.Range(-8f, 8f);
                fx.Rocket(new Vector3(x, -1.5f, 0f), new Vector3(x + Random.Range(-1f, 1f), Random.Range(2.3f, 4.6f), 0f), palette[Random.Range(0, palette.Length)], true);
            }
            if (night && Time.time > nextLightning)
            {
                nextLightning = Time.time + Random.Range(5f, 10f);
                StartCoroutine(SkyLightning());
            }
        }

        IEnumerator SkyLightning()
        {
            var fx = Level2FX.Instance;
            float x = cam.position.x + Random.Range(-7f, 7f);
            fx.Bolt(new Vector3(x, 6.5f, 0f), new Vector3(x + Random.Range(-2.5f, 2.5f), Random.Range(0.5f, 2.5f), 0f), 0.1f, true);
            fx.Flash(new Color(0.85f, 0.9f, 1f, 0.45f), 0.25f);
            yield return new WaitForSeconds(0.12f);
            fx.Flash(new Color(0.85f, 0.9f, 1f, 0.3f), 0.35f);
            yield return new WaitForSeconds(0.35f);
            fx.Shake(0.07f, 0.35f);   // distant thunder
        }

        public void Celebrate() { StartCoroutine(CelebrateRoutine()); }

        IEnumerator CelebrateRoutine()
        {
            celebrating = true;
            var fx = Level2FX.Instance;
            for (int i = 0; i < 16; i++)
            {
                float x = cam.position.x + Random.Range(-7f, 7f);
                fx.Rocket(new Vector3(x, -3.5f, 0f), new Vector3(x + Random.Range(-1.5f, 1.5f), Random.Range(0.5f, 4f), 0f), palette[Random.Range(0, palette.Length)], false);
                yield return new WaitForSeconds(Random.Range(0.12f, 0.3f));
            }
            celebrating = false;
        }

        ParticleSystem MakeRain()
        {
            var go = new GameObject("Rain"); go.transform.SetParent(cam, false); go.transform.localPosition = new Vector3(2f, 6.5f, 10f);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = true; main.simulationSpace = ParticleSystemSimulationSpace.World; main.startLifetime = 0.9f;
            main.startSpeed = 0f; main.startSize = 0.05f; main.startColor = new Color(0.78f, 0.84f, 1f, 0.35f); main.maxParticles = 2000;
            var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-3.2f, -2.8f); vel.y = new ParticleSystem.MinMaxCurve(-17f, -20f); vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var em = ps.emission; em.rateOverTime = 260f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(26f, 0.1f, 0.1f);
            var r = go.GetComponent<ParticleSystemRenderer>(); r.material = alphaMaterial; r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.035f; r.lengthScale = 1.5f; r.sortingOrder = 15;
            ps.Play();
            return ps;
        }

        ParticleSystem MakeLeaves()
        {
            var go = new GameObject("Leaves"); go.transform.SetParent(cam, false); go.transform.localPosition = new Vector3(3f, 6f, 10f);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = true; main.simulationSpace = ParticleSystemSimulationSpace.World; main.startLifetime = 8f;
            main.startSpeed = 0f; main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.8f, 0.45f, 0.3f, 0.9f), new Color(0.9f, 0.7f, 0.45f, 0.9f));
            var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-1.6f, -0.6f); vel.y = new ParticleSystem.MinMaxCurve(-1.4f, -0.8f); vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var noise = ps.noise; noise.enabled = true; noise.strength = 0.6f; noise.frequency = 0.4f;
            var em = ps.emission; em.rateOverTime = 5f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(24f, 0.1f, 0.1f);
            var r = go.GetComponent<ParticleSystemRenderer>(); r.material = alphaMaterial; r.sortingOrder = 15;
            ps.Play();
            return ps;
        }
    }
}
