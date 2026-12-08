using System;
using UnityEngine;
using TMPro;

namespace Levels.Level4
{
    public sealed class QTEBar : MonoBehaviour
    {
        public GameObject panel;
        public RectTransform track, marker, perfect;
        public TMP_Text label;
        [SerializeField] private GameObject disruptionArtwork;
        [Range(0f, 1f)] public float zoneStart = .72f, zoneEnd = .9f;
        [Range(0f, .2f)] public float zoneEdgePadding = .08f;
        public float mashInterval = .32f, breakSeconds = .85f;

        private float lastPress = float.NegativeInfinity;
        private float brokenUntil, started, duration, activeZoneStart, activeZoneEnd;
        private bool running;

        public event Action<bool> Resolved;

        public float Progress
        {
            get
            {
                if (!running) return 0f;
                return Mathf.Clamp01((Time.time - started) / duration);
            }
        }

        public bool Accepting => Time.time >= brokenUntil;

        public void Show()
        {
            panel.SetActive(true);
            enabled = true;
            Prepare(0);
        }

        public void Prepare(int round)
        {
            float width = Mathf.Clamp(zoneEnd - zoneStart, .01f, 1f);
            float padding = Mathf.Min(zoneEdgePadding, (1f - width) * .5f);
            float travel = 1f - width - 2f * padding;

            activeZoneStart = Mathf.Clamp(zoneStart, padding, padding + travel);
            if (round > 0 && travel > 0f)
            {
                float initialPosition = (activeZoneStart - padding) / travel;
                float position = Mathf.Repeat(initialPosition + round * .618034f, 1f);
                activeZoneStart = padding + position * travel;
            }
            activeZoneEnd = activeZoneStart + width;

            perfect.anchorMin = new Vector2(activeZoneStart, 0f);
            perfect.anchorMax = new Vector2(activeZoneEnd, 1f);
            if (disruptionArtwork) disruptionArtwork.SetActive(false);
            label.text = "Get ready";
            Position(0f);
        }

        public void Begin(float seconds)
        {
            started = Time.time;
            duration = seconds;
            running = true;
            if (disruptionArtwork) disruptionArtwork.SetActive(false);
            label.text = "SPACE  Reflect";
            Position(0f);
        }

        private void Update()
        {
            if (!Accepting) return;
            if (brokenUntil > 0f)
            {
                brokenUntil = 0f;
                if (disruptionArtwork) disruptionArtwork.SetActive(false);
                if (!running) label.text = "Get ready";
            }

            if (Input.GetKeyDown(KeyCode.Space)) Press();
            if (!running) return;

            float progress = Progress;
            Position(progress);
            if (progress >= 1f) Resolve(false);
        }

        private void Press()
        {
            if (!Accepting) return;

            bool mashed = Time.time - lastPress < mashInterval;
            lastPress = Time.time;
            if (mashed)
            {
                brokenUntil = Time.time + breakSeconds;
                bool interrupted = running;
                running = false;
                label.text = "Mirror disrupted";
                if (disruptionArtwork) disruptionArtwork.SetActive(true);
                if (interrupted) Resolved?.Invoke(false);
                return;
            }

            if (running)
            {
                float progress = Progress;
                Resolve(progress >= activeZoneStart && progress <= activeZoneEnd);
            }
        }

        public void Disarm()
        {
            running = false;
            brokenUntil = 0f;
            if (disruptionArtwork) disruptionArtwork.SetActive(false);
            panel.SetActive(false);
            enabled = false;
        }

        private void Position(float fraction)
        {
            var anchor = new Vector2(fraction, .5f);
            marker.anchorMin = marker.anchorMax = anchor;
        }

        private void Resolve(bool perfectTiming)
        {
            running = false;
            label.text = "Get ready";
            Resolved?.Invoke(perfectTiming);
        }
    }
}
