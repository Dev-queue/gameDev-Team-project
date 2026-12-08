using System.Collections;
using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class ChaseLightingController : MonoBehaviour
    {
        public LightFlicker[] lights;
        public SpriteRenderer[] godRays;
        public Transform[] leafShadows;
        public PostFxVignette vignette;

        [Header("Chase flicker")]
        public float flickerDuration = 2.4f;
        public float flickerSpeed = 18f;

        private Color[] lightColors;
        private Vector3[] lightScales;
        private float[] rayAlphas;
        private float[] leafAngles;
        private bool chaseStarted;
        private float leafSeed;

        private void Awake()
        {
            CacheSceneReferences();
        }

        private void CacheSceneReferences()
        {
            if (lights == null || lights.Length == 0)
                lights = FindObjectsOfType<LightFlicker>();

            if (godRays == null)
                godRays = new SpriteRenderer[0];

            if (leafShadows == null)
                leafShadows = new Transform[0];

            lightColors = new Color[lights.Length];
            lightScales = new Vector3[lights.Length];
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] == null || lights[i].target == null)
                    continue;

                lightColors[i] = lights[i].target.color;
                lightScales[i] = lights[i].target.transform.localScale;
            }

            rayAlphas = new float[godRays.Length];
            for (int i = 0; i < godRays.Length; i++)
            {
                if (godRays[i] != null)
                    rayAlphas[i] = godRays[i].color.a;
            }

            leafAngles = new float[leafShadows.Length];
            for (int i = 0; i < leafShadows.Length; i++)
            {
                if (leafShadows[i] != null)
                {
                    leafAngles[i] = leafShadows[i].localEulerAngles.z;
                    if (leafAngles[i] > 180f)
                        leafAngles[i] -= 360f;
                }
            }

            leafSeed = Random.value * 10f;
        }

        public void BeginChase()
        {
            if (chaseStarted)
                return;

            chaseStarted = true;

            if (vignette != null)
            {
                vignette.SetChaseIntensity(1f);
                vignette.pulse = 0.45f;
            }

            StartCoroutine(FlickerRoutine());
        }

        public void Pulse()
        {
            if (vignette != null)
                vignette.pulse = 0.85f;

            StartCoroutine(ShortSurge());
        }

        private IEnumerator FlickerRoutine()
        {
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null)
                    lights[i].enabled = false;
            }

            float timer = 0f;
            while (timer < flickerDuration)
            {
                timer += Time.unscaledDeltaTime;
                float t = timer / flickerDuration;

                float blackout = (timer > 0.35f && timer < 0.62f) ? 0.04f : 1f;
                float noise = Mathf.PerlinNoise(Time.unscaledTime * flickerSpeed, 4.7f);
                float intensity = Mathf.Lerp(0.05f, 1.2f, noise) * blackout;

                SetLightIntensity(intensity);
                yield return null;
            }

            SetLightIntensity(1f);

            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null)
                    lights[i].enabled = true;
            }
        }

        private IEnumerator ShortSurge()
        {
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null)
                    lights[i].enabled = false;
            }

            float timer = 0f;
            while (timer < 0.55f)
            {
                timer += Time.unscaledDeltaTime;
                float noise = Mathf.PerlinNoise(Time.unscaledTime * 28f, 9.1f);
                SetLightIntensity(Mathf.Lerp(0.1f, 1.15f, noise));
                yield return null;
            }

            SetLightIntensity(1f);

            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null)
                    lights[i].enabled = true;
            }
        }

        private void SetLightIntensity(float intensity)
        {
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] == null || lights[i].target == null)
                    continue;

                Color color = lightColors[i];
                color.a = lightColors[i].a * intensity;
                lights[i].target.color = color;
                lights[i].target.transform.localScale = lightScales[i] * (1f + (intensity - 1f) * 0.035f);
            }
        }

        private void Update()
        {
            DriftGodRays();
            SwayLeafShadows();
        }

        private void DriftGodRays()
        {
            for (int i = 0; i < godRays.Length; i++)
            {
                SpriteRenderer ray = godRays[i];
                if (ray == null)
                    continue;

                Color color = ray.color;
                float drift = Mathf.PerlinNoise(Time.time * 0.14f + i * 3.1f, 1.3f) - 0.5f;
                color.a = Mathf.Clamp01(rayAlphas[i] + drift * 0.045f);
                ray.color = color;

                Vector3 euler = ray.transform.localEulerAngles;
                euler.z += Mathf.Sin(Time.time * 0.08f + i) * 0.004f;
                ray.transform.localEulerAngles = euler;
            }
        }

        private void SwayLeafShadows()
        {
            for (int i = 0; i < leafShadows.Length; i++)
            {
                Transform leaf = leafShadows[i];
                if (leaf == null)
                    continue;

                float sway = Mathf.Sin(Time.time * 0.35f + leafSeed + i * 1.7f) * 1.6f;
                Vector3 euler = leaf.localEulerAngles;
                euler.z = leafAngles[i] + sway;
                leaf.localEulerAngles = euler;
            }
        }
    }
}
