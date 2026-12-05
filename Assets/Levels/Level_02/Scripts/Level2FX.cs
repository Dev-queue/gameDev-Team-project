using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level2
{
    // All the "juice" in one place: sparkles, dust, debris, fireworks, lightning bolts, screen flash and camera shake.
    public class Level2FX : MonoBehaviour
    {
        public static Level2FX Instance;

        public Material additiveMaterial;   // glowing particles
        public Material alphaMaterial;      // dust / debris
        public Material lineMaterial;       // lightning core
        public Level2CameraFollow cameraFollow;
        public Image flashImage;

        ParticleSystem glow, fireworks, fireworksFar, debris;

        void Awake()
        {
            Instance = this;
            glow = Make("Glow", additiveMaterial, 0f, 30);
            fireworks = Make("Fireworks", additiveMaterial, 0.35f, 30);
            fireworksFar = Make("FireworksFar", additiveMaterial, 0.25f, -50);
            debris = Make("Debris", alphaMaterial, 1.4f, 25);
        }

        ParticleSystem Make(string n, Material mat, float gravity, int sorting)
        {
            var go = new GameObject("FX_" + n);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = gravity; main.maxParticles = 5000; main.startSpeed = 0f;
            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.55f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.25f));
            var r = go.GetComponent<ParticleSystemRenderer>(); r.material = mat; r.sortingOrder = sorting;
            ps.Play();
            return ps;
        }

        void Emit(ParticleSystem ps, Vector3 pos, Vector2 vel, Color c, float size, float life)
        {
            var ep = new ParticleSystem.EmitParams { position = pos, velocity = vel, startColor = c, startSize = size, startLifetime = life };
            ps.Emit(ep, 1);
        }

        public void Sparkle(Vector3 pos, Color c, int count = 18)
        {
            for (int i = 0; i < count; i++)
                Emit(glow, pos, Random.insideUnitCircle * Random.Range(1f, 4f), c, Random.Range(0.12f, 0.32f), Random.Range(0.35f, 0.9f));
            Emit(glow, pos, Vector2.zero, new Color(c.r, c.g, c.b, 0.55f), 1.8f, 0.3f);
        }

        public void Dust(Vector3 pos)
        {
            for (int i = 0; i < 9; i++)
                Emit(debris, pos + new Vector3(Random.Range(-0.3f, 0.3f), 0.05f, 0f), new Vector2(Random.Range(-1.6f, 1.6f), Random.Range(0.4f, 1.4f)),
                     new Color(0.86f, 0.8f, 0.72f, 0.55f), Random.Range(0.25f, 0.5f), Random.Range(0.3f, 0.55f));
        }

        public void Debris(Vector3 pos, Color c, int count)
        {
            for (int i = 0; i < count; i++)
                Emit(debris, pos, new Vector2(Random.Range(-3.5f, 3.5f), Random.Range(1.5f, 6f)), c, Random.Range(0.1f, 0.25f), Random.Range(0.6f, 1.1f));
        }

        public void Firework(Vector3 pos, Color c, int count = 70, float power = 4.2f, bool far = false)
        {
            var ps = far ? fireworksFar : fireworks;
            float scale = far ? 0.6f : 1f;
            for (int i = 0; i < count; i++)
            {
                float a = i * Mathf.PI * 2f / count + Random.Range(-0.05f, 0.05f);
                Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * power * scale * Random.Range(0.8f, 1.05f);
                Color cc = Random.value < 0.25f ? Color.white : c;
                Emit(ps, pos, v, cc, Random.Range(0.1f, 0.2f) * scale, Random.Range(1.0f, 1.7f));
            }
            Emit(ps, pos, Vector2.zero, new Color(c.r, c.g, c.b, 0.7f), 3.5f * scale, 0.25f);
        }

        public void Rocket(Vector3 from, Vector3 to, Color c, bool far = false) { StartCoroutine(RocketRoutine(from, to, c, far)); }

        IEnumerator RocketRoutine(Vector3 from, Vector3 to, Color c, bool far)
        {
            var ps = far ? fireworksFar : fireworks;
            float t = 0f, dur = Random.Range(0.6f, 0.9f);
            while (t < dur)
            {
                t += Time.deltaTime;
                Vector3 p = Vector3.Lerp(from, to, 1f - (1f - t / dur) * (1f - t / dur));
                Emit(ps, p, new Vector2(Random.Range(-0.3f, 0.3f), -0.5f), new Color(1f, 0.85f, 0.6f, 0.9f), far ? 0.07f : 0.12f, 0.4f);
                yield return null;
            }
            Firework(to, c, far ? 50 : 80, far ? 3.2f : 4.5f, far);
        }

        public void Shake(float amount, float time) { if (cameraFollow != null) cameraFollow.Shake(amount, time); }

        public void Flash(Color c, float time) { if (flashImage != null) StartCoroutine(FlashRoutine(c, time)); }

        IEnumerator FlashRoutine(Color c, float time)
        {
            for (float t = 0f; t < time; t += Time.unscaledDeltaTime)
            {
                flashImage.color = new Color(c.r, c.g, c.b, c.a * (1f - t / time));
                yield return null;
            }
            flashImage.color = new Color(0f, 0f, 0f, 0f);
        }

        // Jagged lightning bolt with a soft glow, fades out quickly.
        public void Bolt(Vector3 top, Vector3 bottom, float width = 0.16f, bool far = false) { StartCoroutine(BoltRoutine(top, bottom, width, far)); }

        IEnumerator BoltRoutine(Vector3 top, Vector3 bottom, float width, bool far)
        {
            int n = 14;
            var pts = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                float k = i / (float)(n - 1);
                Vector3 p = Vector3.Lerp(top, bottom, k);
                if (i > 0 && i < n - 1) p.x += Random.Range(-0.7f, 0.7f) * (1f - k * 0.5f);
                pts[i] = p;
            }
            var go = new GameObject("LightningBolt");
            var core = MakeLine(go.transform, lineMaterial, width, new Color(1f, 1f, 1f, 1f), far ? -40 : 28, pts);
            var halo = MakeLine(go.transform, additiveMaterial, width * 6f, new Color(0.6f, 0.75f, 1f, 0.8f), far ? -41 : 27, pts);
            for (float t = 0f; t < 0.35f; t += Time.deltaTime)
            {
                float a = (1f - t / 0.35f) * (Random.value > 0.25f ? 1f : 0.3f);
                core.startColor = core.endColor = new Color(1f, 1f, 1f, a);
                halo.startColor = halo.endColor = new Color(0.6f, 0.75f, 1f, 0.8f * a);
                yield return null;
            }
            Destroy(go);
        }

        LineRenderer MakeLine(Transform parent, Material m, float w, Color c, int sorting, Vector3[] pts)
        {
            var g = new GameObject("Line"); g.transform.SetParent(parent, false);
            var lr = g.AddComponent<LineRenderer>();
            lr.material = m; lr.positionCount = pts.Length; lr.SetPositions(pts);
            lr.startWidth = w; lr.endWidth = w * 0.4f; lr.startColor = lr.endColor = c; lr.sortingOrder = sorting;
            lr.numCornerVertices = 2; lr.numCapVertices = 2;
            return lr;
        }
    }
}
