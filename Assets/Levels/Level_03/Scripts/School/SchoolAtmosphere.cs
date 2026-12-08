using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level3
{
    // Makes the abandoned school dark and uneasy without a lighting package:
    // weak flickering lantern glows, pale moonlight from the windows, a dark vignette
    // around the screen, slow dust, and every few seconds the lights stutter.
    public class SchoolAtmosphere : MonoBehaviour
    {
        public Sprite glow;
        public Transform[] lanterns;
        public Transform[] windows;
        public Image vignette, blackout;
        public AudioSource flickerSource;
        public float nextFlickerMin = 6f, nextFlickerMax = 14f;

        SpriteRenderer[] lanternGlows;
        float[] seeds;
        float nextFlicker, flickerUntil;
        AudioClip buzz;

        void Start()
        {
            buzz = SchoolSounds.Zap(0.35f, 3);
            lanternGlows = new SpriteRenderer[lanterns.Length];
            seeds = new float[lanterns.Length];
            for (int i = 0; i < lanterns.Length; i++)
            {
                lanternGlows[i] = Light(lanterns[i], "Lantern Glow", new Color(1f, 0.72f, 0.38f, 0.3f), new Vector2(3.2f, 3.2f), Vector2.zero);
                seeds[i] = Random.value * 10f;
            }
            foreach (Transform window in windows)
            {
                // A soft slanted beam reaching down to the floor.
                SpriteRenderer beam = Light(window, "Moonlight", new Color(0.55f, 0.68f, 1f, 0.13f), new Vector2(2.4f, 5.5f), new Vector2(0.9f, -2.6f));
                beam.transform.localEulerAngles = new Vector3(0f, 0f, 18f);
            }
            if (vignette) vignette.sprite = Sprite.Create(VignetteTexture(), new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
            Dust();
            nextFlicker = Time.time + Random.Range(nextFlickerMin, nextFlickerMax);
        }

        SpriteRenderer Light(Transform owner, string name, Color color, Vector2 size, Vector2 offset)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(transform, false);
            obj.transform.position = owner.position + (Vector3)offset;
            obj.transform.localScale = new Vector3(size.x / glow.bounds.size.x, size.y / glow.bounds.size.y, 1f);
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = glow;
            sr.color = color;
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder = -5;
            return sr;
        }

        void Update()
        {
            bool stutter = Time.time < flickerUntil && Mathf.Repeat(Time.time * 17f, 1f) < 0.55f;
            for (int i = 0; i < lanternGlows.Length; i++)
            {
                float n = Mathf.PerlinNoise(seeds[i], Time.time * 2.3f);
                float alpha = stutter ? 0.02f : Mathf.Lerp(0.16f, 0.36f, n);
                Color c = lanternGlows[i].color;
                lanternGlows[i].color = new Color(c.r, c.g, c.b, alpha);
            }
            if (blackout) blackout.color = new Color(0f, 0f, 0f, stutter ? 0.35f : 0f);

            if (Time.time >= nextFlicker)
            {
                flickerUntil = Time.time + Random.Range(0.25f, 0.6f);
                nextFlicker = Time.time + Random.Range(nextFlickerMin, nextFlickerMax);
                if (flickerSource && buzz && Time.timeScale > 0f) flickerSource.PlayOneShot(buzz, 0.25f);
            }
        }

        void Dust()
        {
            Camera cam = Camera.main;
            if (!cam) return;
            var obj = new GameObject("Dust");
            obj.transform.SetParent(cam.transform, false);
            obj.transform.localPosition = new Vector3(0f, 0f, 10f);
            var ps = obj.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 9f;
            main.startSpeed = 0.08f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);
            main.startColor = new Color(0.85f, 0.82f, 0.75f, 0.35f);
            main.maxParticles = 120;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = 10f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(18f, 9f, 0.1f);
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.15f;
            noise.frequency = 0.3f;
            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default")) { mainTexture = glow.texture };
            renderer.sortingLayerName = "Foreground";
            renderer.sortingOrder = 20;
            ps.Play();
        }

        static Texture2D VignetteTexture()
        {
            var texture = new Texture2D(128, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    float dx = (x - 63.5f) / 63.5f, dy = (y - 63.5f) / 63.5f;
                    float d = Mathf.Sqrt(dx * dx * 0.8f + dy * dy);
                    float a = Mathf.Clamp01((d - 0.45f) / 0.65f);
                    texture.SetPixel(x, y, new Color(0f, 0f, 0.02f, a * a * 0.92f));
                }
            texture.Apply();
            return texture;
        }
    }
}
