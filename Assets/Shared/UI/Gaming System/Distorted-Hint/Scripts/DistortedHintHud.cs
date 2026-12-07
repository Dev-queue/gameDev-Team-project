using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Distorted.Hints
{
    public class DistortedHintHud : MonoBehaviour
    {
        public Button owl, next, close;
        public Sprite activeOwl, disabledOwl;
        public GameObject parchment;
        public Text hintLabel;
        [Tooltip("Optional scene character shown while a hint is open.")]
        public GameObject echo;
        public bool IsOpen { get { return parchment.activeSelf; } }
        DistortedHintArea nearby, reading;
        int page;

        void Awake()
        {
            owl.onClick.AddListener(Open);
            next.onClick.AddListener(Next);
            close.onClick.AddListener(Close);
            parchment.SetActive(false);
            ShowOwl(false);
        }

        void Start()
        {
            if (!EventSystem.current && !FindObjectOfType<EventSystem>())
                new GameObject("Hint Event System", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        void Update()
        {
            float nearest = float.PositiveInfinity;
            DistortedHintArea selected = null;
            foreach (var area in DistortedHintArea.Areas)
            {
                if (area.gameObject.scene != gameObject.scene) continue;
                float distance = area.DistanceToPlayer();
                if (distance < nearest) { nearest = distance; selected = area; }
            }
            nearby = selected;
            if (owl.interactable != (nearby != null)) ShowOwl(nearby != null);
            if (IsOpen && (!reading || !reading.isActiveAndEnabled)) Close();
        }

        void ShowOwl(bool active)
        {
            owl.interactable = active;
            owl.image.sprite = active ? activeOwl : disabledOwl;
        }

        public void Open()
        {
            if (!nearby || float.IsInfinity(nearby.DistanceToPlayer())) return;
            reading = nearby;
            page = 0;
            parchment.SetActive(true);
            if (echo) echo.SetActive(true);
            DisplayPage();
        }

        void Next()
        {
            if (!reading || page >= reading.additionalPages.Length) { Close(); return; }
            page++;
            DisplayPage();
        }

        void DisplayPage()
        {
            hintLabel.text = page == 0 ? reading.hintText : reading.additionalPages[page - 1];
            next.gameObject.SetActive(true);
        }

        public void Close()
        {
            parchment.SetActive(false);
            if (echo) echo.SetActive(false);
            reading = null;
        }

        void OnDisable() { if (parchment) Close(); }
    }
}
