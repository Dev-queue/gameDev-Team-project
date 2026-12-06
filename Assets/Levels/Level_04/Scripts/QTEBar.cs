using System;
using UnityEngine;
using TMPro;

namespace Levels.Level4
{
    public sealed class QTEBar : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform track, marker, perfect;
        [SerializeField] private TMP_Text label;
        [SerializeField, Range(0, 1)] private float zoneStart = .72f, zoneEnd = .9f;
        [SerializeField] private float mashInterval = .32f, breakSeconds = .85f;
        private float lastPress = float.NegativeInfinity, brokenUntil, started, duration;
        private bool running;
        public event Action<bool> Resolved;
        public float Progress => running ? Mathf.Clamp01((Time.time - started) / duration) : 0f;
        public bool Accepting => Time.time >= brokenUntil;

        public void Begin(float seconds)
        {
            started = Time.time;
            duration = seconds;
            running = true;
            panel.SetActive(true);
            perfect.anchorMin = new Vector2(zoneStart, 0f);
            perfect.anchorMax = new Vector2(zoneEnd, 1f);
            label.text = "SPACE  Reflect";
            Position(0f);
        }

        private void Update()
        {
            if (!Accepting) return;
            if (!running && panel.activeSelf) panel.SetActive(false);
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
                panel.SetActive(true);
                label.text = "Mirror disrupted";
                if (interrupted) Resolved?.Invoke(false);
                return;
            }
            if (running) Resolve(Progress >= zoneStart && Progress <= zoneEnd);
        }
        public void Disarm()
        {
            running = false;
            brokenUntil = 0f;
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
            panel.SetActive(false);
            Resolved?.Invoke(perfectTiming);
        }
    }
}
