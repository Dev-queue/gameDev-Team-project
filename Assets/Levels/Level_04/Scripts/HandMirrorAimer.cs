using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class HandMirrorAimer : MonoBehaviour
    {
        public Camera view;
        public Inventory inventory;
        public Transform reticle;
        private MirrorSlot[] slots;
        private int selected, real;
        private Vector3 lastMouse;

        public int SelectedMirror => selected;
        public event Action SelectionChanged;
        public bool AimedAtReal => slots != null && selected == real && inventory && inventory.Has(LevelItem.HandMirror);

        public void Begin(MirrorSlot[] positions)
        {
            slots = positions;
            selected = 0;
            lastMouse = Input.mousePosition;
            if (reticle) reticle.gameObject.SetActive(true);
        }

        public void Identify(int realIndex)
        {
            real = realIndex;
            RefreshGlint();
        }

        private void Update()
        {
            if (slots == null || slots.Length == 0) return;
            int previousSelection = selected;
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) selected = (selected + slots.Length - 1) % slots.Length;
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) selected = (selected + 1) % slots.Length;
            Vector3 mouse = Input.mousePosition;
            if (view && (mouse - lastMouse).sqrMagnitude > 4f)
            {
                float x = view.ScreenToWorldPoint(mouse).x;
                for (int i = 0; i < slots.Length; i++)
                    if (Mathf.Abs(slots[i].transform.position.x - x) < Mathf.Abs(slots[selected].transform.position.x - x))
                        selected = i;
            }
            lastMouse = mouse;
            if (selected == previousSelection) return;

            RefreshGlint();
            SelectionChanged?.Invoke();
        }

        private void RefreshGlint()
        {
            if (slots == null) return;
            if (reticle)
            {
                reticle.position = slots[selected].transform.position + Vector3.up * 2.13f;
                if (reticle.TryGetComponent(out SpriteRenderer pointer))
                {
                    pointer.size = new Vector2(.62f, .14f);
                    pointer.sortingLayerName = "UI";
                    pointer.sortingOrder = 5;
                    if (AimedAtReal) pointer.color = new Color(.42f, 1f, .55f);
                    else pointer.color = Color.white;
                }
            }

            for (int i = 0; i < slots.Length; i++)
                slots[i].ShowGlint(i == real);
        }

        public void End()
        {
            if (slots == null) return;
            for (int i = 0; i < slots.Length; i++)
                slots[i].ShowGlint(false);
            if (reticle) reticle.gameObject.SetActive(false);
            slots = null;
        }
    }
}
