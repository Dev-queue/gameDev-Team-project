using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Levels.Level5
{
    [DefaultExecutionOrder(100)]
    public class HospitalInteractions : MonoBehaviour
    {
        public enum Scope { Any, Corridor, Room, UnreadEvidence, UnpoweredPanel, UnplayedMusic, UnusedBracelets }

        [Serializable]
        public class Spot
        {
            public BoxCollider2D trigger;
            public Transform anchor;
            public string caption;
            public Scope scope;
            public UnityEvent onInteract = new UnityEvent();
        }

        [SerializeField] private PlayerControl mira;
        [SerializeField] private Camera sceneCamera;
        [SerializeField] private RectTransform canvas;
        [SerializeField] private RectTransform banner;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private ReceptionManager reception;
        [SerializeField] private WardEnding ward;
        [SerializeField] private MusicBoxInteraction musicBox;
        [SerializeField] private BraceletPickup bracelets;
        [SerializeField] private Spot[] spots;
        [SerializeField] private Distorted.SystemUI.GameplayHudPanels sharedHud;

        private Collider2D miraCollider;
        private bool wasLocked;
        private bool hudKeyboardSuppressed;
        private int activationFrame = -1;

        private void Awake()
        {
            miraCollider = mira.GetComponent<Collider2D>();
            banner.gameObject.SetActive(false);
        }

        private void Update()
        {
            ProcessInput(Input.GetKeyDown(KeyCode.E));
        }

        private void ProcessInput(bool pressed)
        {
            bool locked = mira.InputLocked;
            if (pressed && !locked && !wasLocked && activationFrame != Time.frameCount)
            {
                var spot = FindTarget();
                if (spot != null)
                {
                    activationFrame = Time.frameCount;
                    spot.onInteract.Invoke();
                }
            }

            wasLocked = locked || mira.InputLocked;
        }

        private Spot FindTarget()
        {
            if (mira.InputLocked || !miraCollider.enabled) return null;
            Spot nearest = null;
            float distance = float.PositiveInfinity;
            foreach (var spot in spots)
            {
                if (!spot.trigger.isActiveAndEnabled || !InScope(spot.scope) ||
                    !spot.trigger.bounds.Intersects(miraCollider.bounds)) continue;

                float nextDistance = (spot.trigger.bounds.center - miraCollider.bounds.center).sqrMagnitude;
                if (nextDistance >= distance) continue;
                nearest = spot;
                distance = nextDistance;
            }
            return nearest;
        }

        private bool InScope(Scope scope)
        {
            switch (scope)
            {
                case Scope.Corridor: return !ward.RoomEntered;
                case Scope.Room: return ward.RoomEntered;
                case Scope.UnreadEvidence: return ward.RoomEntered && !ward.EvidenceRecorded;
                case Scope.UnpoweredPanel: return !reception.PowerOn;
                case Scope.UnplayedMusic: return !ward.RoomEntered && !musicBox.Played;
                case Scope.UnusedBracelets: return !ward.RoomEntered && !bracelets.Consumed;
                default: return true;
            }
        }

        private void LateUpdate()
        {
            UpdateHudKeyboard();
            var spot = FindTarget();
            if (spot == null)
            {
                banner.gameObject.SetActive(false);
                return;
            }

            if (label.text != spot.caption)
            {
                label.text = spot.caption;
                var preferred = label.GetPreferredValues(spot.caption);
                banner.sizeDelta = preferred + new Vector2(40f, 16f);
            }

            Vector2 screen = sceneCamera.WorldToScreenPoint(spot.anchor.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, screen, null, out Vector2 point);
            Vector2 half = banner.sizeDelta * 0.5f + Vector2.one * 8f;
            banner.anchoredPosition = new Vector2(
                Mathf.Clamp(point.x, canvas.rect.xMin + half.x, canvas.rect.xMax - half.x),
                Mathf.Clamp(point.y, canvas.rect.yMin + half.y, canvas.rect.yMax - half.y));
            banner.gameObject.SetActive(true);
        }

        private void UpdateHudKeyboard()
        {
            if (sharedHud == null) return;
            if (mira.LevelModalOpen && sharedHud.enabled)
            {
                hudKeyboardSuppressed = true;
                sharedHud.enabled = false;
            }
            else if (!mira.LevelModalOpen)
            {
                RestoreHudKeyboard();
            }
        }

        private void OnDisable() => RestoreHudKeyboard();

        private void RestoreHudKeyboard()
        {
            if (!hudKeyboardSuppressed) return;
            hudKeyboardSuppressed = false;
            if (sharedHud != null) sharedHud.enabled = true;
        }

    }
}