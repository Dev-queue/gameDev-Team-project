using UnityEngine;

namespace Levels.Level4
{
    public sealed class HandMirrorAimer : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private Inventory inventory;
        [SerializeField] private Transform reticle;
        private MirrorSlot[] slots;
        private int selected, real;
        private Vector3 lastMouse;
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
            RefreshGlint();
        }

        private void RefreshGlint()
        {
            if (slots == null) return;
            if (reticle) reticle.position = slots[selected].transform.position + Vector3.up * 1.85f;
            for (int i = 0; i < slots.Length; i++) slots[i].ShowGlint(i == real && i == selected && AimedAtReal);
        }

        public void End()
        {
            if (slots == null) return;
            foreach (var slot in slots) slot.ShowGlint(false);
            if (reticle) reticle.gameObject.SetActive(false);
            slots = null;
        }
    }
}
