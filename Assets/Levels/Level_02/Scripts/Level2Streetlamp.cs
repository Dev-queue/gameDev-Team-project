using System.Collections.Generic;
using UnityEngine;

namespace Levels.Level2
{
    // A streetlamp. When it is on, its light is a safe zone the Shadow cannot enter.
    public class Level2Streetlamp : MonoBehaviour
    {
        public static readonly List<Level2Streetlamp> All = new List<Level2Streetlamp>();

        public bool works = true;          // broken lamps never turn on (dark stretches)
        public float lightRadius = 1.8f;   // half-width of the safe zone
        public SpriteRenderer lampSprite;
        public Sprite onSprite;
        public Sprite offSprite;
        public GameObject lightVisual;     // glow + cone

        public bool flickers;              // unreliable lamp: on, flickers, then goes dark for a moment
        public bool IsOn { get; private set; }
        bool powered;
        float flickerT;

        void OnEnable() { All.Add(this); }
        void OnDisable() { All.Remove(this); }

        public void SetOn(bool on)
        {
            powered = on && works;
            flickerT = Random.Range(0f, 2f);
            Apply(powered);
        }

        void Apply(bool lit)
        {
            IsOn = lit;
            lampSprite.sprite = IsOn ? onSprite : offSprite;
            if (lightVisual != null) lightVisual.SetActive(IsOn);
        }

        void Update()
        {
            if (!powered || !flickers) return;
            flickerT += Time.deltaTime;
            float c = flickerT % 6.5f;
            bool lit = c < 3.8f || (c < 4.8f && Random.value > 0.45f);   // 3.8s on, 1s flicker, 1.7s dark
            if (lit != IsOn) Apply(lit);
        }

        public bool Contains(float x) { return IsOn && Mathf.Abs(x - transform.position.x) <= lightRadius; }

        public static bool AnyContains(float x)
        {
            foreach (var l in All) if (l.Contains(x)) return true;
            return false;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var p = other.GetComponent<Level2PlayerMovement>();
            if (p != null) p.lightCount++;
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var p = other.GetComponent<Level2PlayerMovement>();
            if (p != null) p.lightCount = Mathf.Max(0, p.lightCount - 1);
        }
    }
}
