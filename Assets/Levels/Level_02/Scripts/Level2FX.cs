using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level2
{
    // all the special effects in one place: sparkles, dust, fireworks, lightning, screen flash and camera shake
    // the particle systems are children of "FX" in the scene (click them to change colors / sizes)
    public class Level2FX : MonoBehaviour
    {
        // static so any script can do Level2FX.Instance.Sparkle(...)
        public static Level2FX Instance;

        [Header("Particle systems (children of FX)")]
        public ParticleSystem glow;           // glowing dots: sparkles
        public ParticleSystem fireworks;      // fireworks in front of the street
        public ParticleSystem fireworksFar;   // small fireworks far behind the buildings
        public ParticleSystem debris;         // dust and broken pieces (these fall down)

        [Header("Other")]
        public GameObject boltPrefab;         // lightning bolt prefab (2 line renderers: Core + Glow)
        public Level2CameraFollow cameraFollow;
        public Image flashImage;              // the full screen image used for the color flash

        void Awake()
        {
            Instance = this;   // i am the FX
        }

        // makes ONE particle right now: where, how fast, what color, how big, how long it lives
        // (the particle systems have emission off, so they only make particles when we call this)
        void Emit(ParticleSystem ps, Vector3 position, Vector2 velocity, Color color, float size, float lifetime)
        {
            ParticleSystem.EmitParams p = new ParticleSystem.EmitParams();   // the settings for this one particle
            p.position = position;
            p.velocity = velocity;
            p.startColor = color;
            p.startSize = size;
            p.startLifetime = lifetime;
            ps.Emit(p, 1);   // make it
        }

        // small glowing dots flying out in random directions
        public void Sparkle(Vector3 position, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Random.insideUnitCircle * Random.Range(1f, 4f);   // random direction and speed
                Emit(glow, position, velocity, color, Random.Range(0.12f, 0.32f), Random.Range(0.35f, 0.9f));
            }
            // one big soft glow in the middle
            Emit(glow, position, Vector2.zero, new Color(color.r, color.g, color.b, 0.55f), 1.8f, 0.3f);
        }

        // a puff of dust at mira's feet
        public void Dust(Vector3 position)
        {
            for (int i = 0; i < 9; i++)
            {
                Vector3 pos = position + new Vector3(Random.Range(-0.3f, 0.3f), 0.05f, 0f);
                Vector2 velocity = new Vector2(Random.Range(-1.6f, 1.6f), Random.Range(0.4f, 1.4f));   // sideways and a bit up
                Emit(debris, pos, velocity, new Color(0.86f, 0.8f, 0.72f, 0.55f), Random.Range(0.25f, 0.5f), Random.Range(0.3f, 0.55f));
            }
        }

        // broken pieces jumping up then falling (flower pot, lightning hit)
        public void Debris(Vector3 position, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = new Vector2(Random.Range(-3.5f, 3.5f), Random.Range(1.5f, 6f));
                Emit(debris, position, velocity, color, Random.Range(0.1f, 0.25f), Random.Range(0.6f, 1.1f));
            }
        }

        // a circle of dots exploding outwards
        public void Firework(Vector3 position, Color color, int count, float power, bool far)
        {
            ParticleSystem ps = fireworks;
            float scale = 1f;
            if (far)
            {
                ps = fireworksFar;
                scale = 0.6f;   // far fireworks are smaller
            }

            for (int i = 0; i < count; i++)
            {
                // spread the dots evenly around a circle (cos and sin of the angle = a direction)
                float angle = i * Mathf.PI * 2f / count;
                Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * power * scale * Random.Range(0.8f, 1.05f);

                Color dotColor = color;
                if (Random.value < 0.25f) dotColor = Color.white;   // some white dots look nicer
                Emit(ps, position, velocity, dotColor, Random.Range(0.1f, 0.2f) * scale, Random.Range(1f, 1.7f));
            }
            Emit(ps, position, Vector2.zero, new Color(color.r, color.g, color.b, 0.7f), 3.5f * scale, 0.25f);   // big flash in the middle
        }

        // a rocket flies up then explodes into a firework
        public void Rocket(Vector3 from, Vector3 to, Color color, bool far)
        {
            StartCoroutine(RocketRoutine(from, to, color, far));
        }

        IEnumerator RocketRoutine(Vector3 from, Vector3 to, Color color, bool far)
        {
            ParticleSystem ps = fireworks;
            float size = 0.12f;
            if (far)
            {
                ps = fireworksFar;
                size = 0.07f;
            }

            float flyTime = Random.Range(0.6f, 0.9f);
            for (float t = 0f; t < flyTime; t += Time.deltaTime)
            {
                Vector3 pos = Vector3.Lerp(from, to, t / flyTime);   // moving from the bottom to the top
                Emit(ps, pos, new Vector2(0f, -0.5f), new Color(1f, 0.85f, 0.6f, 0.9f), size, 0.4f);   // the trail
                yield return null;
            }

            // reached the top = boom
            if (far) Firework(to, color, 50, 3.2f, true);
            else Firework(to, color, 80, 4.5f, false);
        }

        // asks the camera to shake
        public void Shake(float amount, float time)
        {
            cameraFollow.Shake(amount, time);
        }

        // the whole screen flashes a color and fades back
        public void Flash(Color color, float time)
        {
            StartCoroutine(FlashRoutine(color, time));
        }

        IEnumerator FlashRoutine(Color color, float time)
        {
            for (float t = 0f; t < time; t += Time.deltaTime)
            {
                float alpha = color.a * (1f - t / time);   // fades out
                flashImage.color = new Color(color.r, color.g, color.b, alpha);
                yield return null;
            }
            flashImage.color = Color.clear;   // fully invisible again
        }

        // a zig zag lightning bolt from top to bottom that fades out fast
        public void Bolt(Vector3 top, Vector3 bottom, float width, bool far)
        {
            StartCoroutine(BoltRoutine(top, bottom, width, far));
        }

        IEnumerator BoltRoutine(Vector3 top, Vector3 bottom, float width, bool far)
        {
            // 14 points from top to bottom, the middle ones moved left/right randomly = zig zag
            Vector3[] points = new Vector3[14];
            for (int i = 0; i < points.Length; i++)
            {
                float k = i / 13f;
                points[i] = Vector3.Lerp(top, bottom, k);
                if (i > 0 && i < 13) points[i].x += Random.Range(-0.7f, 0.7f);
            }

            GameObject bolt = Instantiate(boltPrefab);   // make a copy of the bolt prefab
            LineRenderer core = bolt.transform.Find("Core").GetComponent<LineRenderer>();   // thin white line
            LineRenderer halo = bolt.transform.Find("Glow").GetComponent<LineRenderer>();   // wide blue glow

            // put the zig zag points in both lines
            core.positionCount = points.Length;
            core.SetPositions(points);
            core.startWidth = width;
            core.endWidth = width * 0.4f;

            halo.positionCount = points.Length;
            halo.SetPositions(points);
            halo.startWidth = width * 6f;
            halo.endWidth = width * 2.4f;

            // far lightning is drawn behind the buildings
            if (far)
            {
                core.sortingOrder = -40;
                halo.sortingOrder = -41;
            }

            // fade out over 0.35 sec with a little flicker
            for (float t = 0f; t < 0.35f; t += Time.deltaTime)
            {
                float alpha = 1f - t / 0.35f;
                if (Random.value < 0.25f) alpha *= 0.3f;   // random flicker
                core.startColor = new Color(1f, 1f, 1f, alpha);
                core.endColor = core.startColor;
                halo.startColor = new Color(0.6f, 0.75f, 1f, 0.8f * alpha);
                halo.endColor = halo.startColor;
                yield return null;
            }
            Destroy(bolt);   // delete the bolt
        }
    }
}
