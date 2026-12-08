using System.Collections;
using UnityEngine;

namespace Levels.Level3
{
    // Mira's locker: stays closed until she sees it, then opens slowly and never
    // closes again. The last drawing piece waits inside until she takes it.
    public class SchoolLocker : MonoBehaviour
    {
        public SpriteRenderer closedDoor, openDoor, drawingPiece, glow;
        public AudioSource creak;
        public float openSeconds = 2.2f;
        public bool IsOpen { get; private set; }
        bool opening;

        void Start()
        {
            SetAlpha(closedDoor, 1f);
            SetAlpha(openDoor, 0f);
            drawingPiece.gameObject.SetActive(false);
            glow.gameObject.SetActive(false);
        }

        public void OpenSlowly()
        {
            if (opening || IsOpen) return;
            StartCoroutine(Open());
        }

        IEnumerator Open()
        {
            opening = true;
            if (creak) creak.Play();
            // A small shiver before it gives way.
            Vector3 home = closedDoor.transform.localPosition;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                closedDoor.transform.localPosition = home + new Vector3(Mathf.Sin(t * 70f) * 0.015f, 0f, 0f);
                yield return null;
            }
            closedDoor.transform.localPosition = home;

            drawingPiece.gameObject.SetActive(true);
            glow.gameObject.SetActive(true);
            for (float t = 0f; t < 1f; t += Time.deltaTime / openSeconds)
            {
                float eased = t * t * (3f - 2f * t);
                SetAlpha(closedDoor, 1f - eased);
                SetAlpha(openDoor, eased);
                SetAlpha(drawingPiece, eased);
                yield return null;
            }
            SetAlpha(closedDoor, 0f);
            SetAlpha(openDoor, 1f);
            SetAlpha(drawingPiece, 1f);
            IsOpen = true;
        }

        void Update()
        {
            if (glow && glow.gameObject.activeSelf)
                SetAlpha(glow, 0.35f + 0.25f * Mathf.Sin(Time.time * 3f));
        }

        public void TakePiece()
        {
            drawingPiece.gameObject.SetActive(false);
            glow.gameObject.SetActive(false);
        }

        static void SetAlpha(SpriteRenderer sprite, float alpha)
        {
            if (!sprite) return;
            Color c = sprite.color;
            sprite.color = new Color(c.r, c.g, c.b, alpha);
        }
    }
}
