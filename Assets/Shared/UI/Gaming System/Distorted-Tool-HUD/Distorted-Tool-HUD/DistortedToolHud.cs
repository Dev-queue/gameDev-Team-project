using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Distorted.SystemUI
{
    public class DistortedToolHud : MonoBehaviour
    {
        public Image heartgun, watch, airplane;
        public Sprite[] ammoArt, watchArt, airplaneArt;
        [Min(0.1f)] public float watchDuration = 3f, watchCooldown = 10f, boostDuration = 5f;
        public bool hasHeartgun, hasWatch;
        [Range(0, 2)] public int ammo;
        [Min(0)] public int airplanes;
        public UnityEvent fire = new UnityEvent();
        public UnityEvent watchStarted = new UnityEvent();
        public UnityEvent watchEnded = new UnityEvent();
        public UnityEvent boostStarted = new UnityEvent();
        public UnityEvent boostEnded = new UnityEvent();
        [Tooltip("Turn off when the level routes tool keys through the shared HUD events.")]
        public bool readToolKeys = true;
        public bool inputBlocked;
        float watchUntil, readyAt, boostUntil;
        bool watching, boosting;
        Camera sceneCamera;
        Canvas canvas;
        Transform interaction;
        string actionLabel;

        void Start() { sceneCamera = Camera.main; canvas = GetComponent<Canvas>(); }

        void Update()
        {
            canvas.scaleFactor = Mathf.Min(Screen.width / 1600f, Screen.height / 900f);
            if (watching && Time.time >= watchUntil) { watching = false; watchEnded.Invoke(); }
            if (boosting && Time.time >= boostUntil) { boosting = false; boostEnded.Invoke(); }

            if (readToolKeys && !inputBlocked && Time.timeScale > 0)
            {
                if (Input.GetKeyDown(KeyCode.F)) UseHeartgun();
                if (Input.GetKeyDown(KeyCode.Q)) UseWatch();
                if (Input.GetKeyDown(KeyCode.T)) UseAirplane();
            }

            heartgun.gameObject.SetActive(hasHeartgun);
            heartgun.sprite = ammoArt[Mathf.Clamp(ammo, 0, 2)];
            watch.gameObject.SetActive(hasWatch);
            watch.sprite = watchArt[Time.time >= readyAt ? 0 : readyAt - Time.time > watchCooldown / 2f ? 1 : 2];
            airplane.gameObject.SetActive(airplanes > 0 || boosting);
            airplane.sprite = airplaneArt[boosting ? Mathf.Clamp(Mathf.CeilToInt(boostUntil - Time.time), 0, 5) : airplanes > 0 ? 5 : 0];
        }

        public void UseHeartgun()
        {
            if (inputBlocked || Time.timeScale == 0 || !hasHeartgun || ammo <= 0) return;
            ammo--;
            fire.Invoke();
        }

        public void UseWatch()
        {
            if (inputBlocked || Time.timeScale == 0 || !hasWatch || Time.time < readyAt) return;
            watching = true;
            watchUntil = Time.time + watchDuration;
            readyAt = Time.time + Mathf.Max(watchDuration, watchCooldown);
            watchStarted.Invoke();
        }

        public void UseAirplane()
        {
            if (inputBlocked || Time.timeScale == 0 || boosting || airplanes <= 0) return;
            airplanes--;
            boosting = true;
            boostUntil = Time.time + boostDuration;
            boostStarted.Invoke();
        }

        void OnDisable()
        {
            if (watching) { watching = false; watchEnded.Invoke(); }
            if (boosting) { boosting = false; boostEnded.Invoke(); }
        }

        public void ShowInteraction(Transform target, string label)
        {
            interaction = target;
            actionLabel = label;
        }

        void OnGUI()
        {
            if (!interaction || !interaction.gameObject.activeInHierarchy || inputBlocked || !sceneCamera) return;
            Vector3 position = sceneCamera.WorldToScreenPoint(interaction.position + Vector3.up * 1.45f);
            if (position.z <= 0 || position.x < 0 || position.x > Screen.width || position.y < 0 || position.y > Screen.height) return;
            var style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 15, wordWrap = true };
            float width = Mathf.Min(Screen.width - 16, Mathf.Max(120, style.CalcSize(new GUIContent(actionLabel)).x + 80));
            var rect = new Rect(Mathf.Clamp(position.x - width / 2, 8, Screen.width - width - 8),
                Mathf.Clamp(Screen.height - position.y - 34, 8, Screen.height - 38), width, 30);
            GUI.Box(rect, "Press E   ·   " + actionLabel, style);
        }
    }
}
