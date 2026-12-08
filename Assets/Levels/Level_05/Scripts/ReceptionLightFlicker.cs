using UnityEngine;

namespace Levels.Level5
{
    public sealed class ReceptionLightFlicker : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer fixture;
        [SerializeField] private Sprite litSprite;
        [SerializeField] private Sprite offSprite;
        [SerializeField] private SpriteRenderer glow;
        [SerializeField] private ReceptionManager powerSource;
        [SerializeField, Min(0.2f)] private float cycleSeconds = 3.2f;
        [SerializeField, Min(0f)] private float phaseSeconds;
        [SerializeField, Min(0.01f)] private float offSeconds = 0.1f;

        private void OnEnable() => UpdateFrame();
        private void Update() => UpdateFrame();

        private void UpdateFrame()
        {
            bool hasPower = powerSource == null || powerSource.PowerOn;
            float phase = Mathf.Repeat(Time.time + phaseSeconds, cycleSeconds);
            bool lit = hasPower && phase < cycleSeconds - offSeconds;
            fixture.sprite = lit ? litSprite : offSprite;
            if (glow != null) glow.enabled = lit;
        }
    }
}