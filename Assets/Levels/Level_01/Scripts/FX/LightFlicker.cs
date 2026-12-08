using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class LightFlicker : MonoBehaviour
    {
        public SpriteRenderer target;
        public float baseAlpha = 0.65f;
        public float amplitude = 0.12f;
        public float speed = 3f;
        public float scalePulse = 0.03f;

        private Color baseColor;
        private Vector3 baseScale;
        private float seed;

        private void Awake()
        {
            if (target == null)
                target = GetComponent<SpriteRenderer>();

            if (target != null)
            {
                baseColor = target.color;
                baseScale = target.transform.localScale;
            }

            seed = Random.value * 10f;
        }

        private void Update()
        {
            if (target == null)
                return;

            float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
            Color color = baseColor;
            color.a = Mathf.Clamp01(baseAlpha + noise * amplitude);
            target.color = color;
            target.transform.localScale = baseScale * (1f + noise * scalePulse);
        }
    }
}
