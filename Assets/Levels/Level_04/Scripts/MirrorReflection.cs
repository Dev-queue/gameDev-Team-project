using UnityEngine;
using TMPro;

namespace Levels.Level4
{
    public sealed class MirrorReflection : MonoBehaviour
    {
        [SerializeField] private MiraController mira;
        [SerializeField] private SpriteRenderer source, ghost, glimpse;
        [SerializeField] private TMP_Text whisper;
        [SerializeField, TextArea] private string denial;
        [SerializeField] private float lag = .18f;
        [SerializeField] private float linger = 1.4f;
        private Vector2 sample;
        private float until, nextSample;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!mira || other.attachedRigidbody != mira.Body) return;
            until = Time.time + linger;
            nextSample = Time.time + lag;
            sample = mira.Body.position;
            if (whisper) whisper.text = denial;
        }

        private void LateUpdate()
        {
            bool visible = mira && Time.time < until;
            if (ghost) ghost.enabled = visible;
            if (glimpse) glimpse.enabled = visible;
            if (whisper) whisper.enabled = visible;
            if (!visible || !ghost || !source) return;
            if (Time.time >= nextSample)
            {
                ghost.sprite = source.sprite;
                ghost.flipX = !source.flipX;
                sample = mira.Body.position;
                nextSample = Time.time + lag;
            }
            var offset = Mathf.Clamp((sample.x - transform.position.x) * -.38f, -.65f, .65f);
            ghost.transform.localPosition = new Vector3(offset, .6f + (sample.y - mira.GroundClearance) * .3f);
        }

        public void EndExploration()
        {
            until = 0f;
            if (ghost) ghost.enabled = false;
            if (glimpse) glimpse.enabled = false;
            if (whisper) whisper.enabled = false;
            enabled = false;
        }
    }
}
