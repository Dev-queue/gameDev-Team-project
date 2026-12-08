using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Distorted.LevelOne
{
    
    public sealed class PuzzlePanelUI : MonoBehaviour
    {
        public GameObject root;
        public Image[] slots = new Image[3];
        public Sprite[] symbolSprites = new Sprite[4];
        public Text feedback;
        public DeskDrawerPuzzle puzzle;
        public RectTransform shakeTarget;
        public Image flashOverlay;
        public Image successGlow;

        private readonly List<int> entered = new List<int>();
        private bool checking;
        private Vector2 shakeStart;
        private Color feedbackStartColor = new Color(0.95f, 0.9f, 0.8f, 1f);
        private static readonly Color ErrorColor = new Color(1f, 0.34f, 0.3f, 1f);
        private static readonly Color SuccessColor = new Color(1f, 0.86f, 0.48f, 1f);

        public bool IsOpen { get { return root != null && root.activeSelf; } }

        private void Awake()
        {
            if (shakeTarget == null)
                shakeTarget = GetComponent<RectTransform>();
            if (shakeTarget != null)
                shakeStart = shakeTarget.anchoredPosition;
        }

        public void Open(DeskDrawerPuzzle target)
        {
            puzzle = target;
            root.SetActive(true);
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            ClearSlots();

            if (shakeTarget != null)
            {
                shakeTarget.anchoredPosition = shakeStart;
                shakeTarget.localScale = Vector3.one;
            }

            if (flashOverlay != null)
                flashOverlay.color = new Color(0.8f, 0.05f, 0.05f, 0f);
            if (successGlow != null)
                successGlow.color = new Color(1f, 0.82f, 0.4f, 0f);

            if (feedback != null)
            {
                feedback.color = feedbackStartColor;
                feedback.text = "Three symbols. Moon, star, flower...";
            }

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayUiClick();
        }

        public void Close()
        {
            StopAllCoroutines();
            checking = false;

            if (root != null)
                root.SetActive(false);

            Time.timeScale = 1f;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Confined;

            if (shakeTarget != null)
            {
                shakeTarget.anchoredPosition = shakeStart;
                shakeTarget.localScale = Vector3.one;
            }
            if (flashOverlay != null)
                flashOverlay.color = new Color(0.8f, 0.05f, 0.05f, 0f);
            if (successGlow != null)
            {
                successGlow.color = new Color(1f, 0.82f, 0.4f, 0f);
                successGlow.rectTransform.localScale = Vector3.one;
            }

            ClearSlots();
        }

        public void AddSymbol(int symbolIndex)
        {
            if (checking || symbolIndex < 0 || symbolIndex >= symbolSprites.Length || entered.Count >= slots.Length)
                return;

            entered.Add(symbolIndex);
            UpdateSlot(entered.Count - 1, symbolIndex);

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayPuzzleSwap();

            if (entered.Count == slots.Length)
                StartCoroutine(CheckRoutine());
        }

        private void UpdateSlot(int index, int symbolIndex)
        {
            if (index < 0 || index >= slots.Length || slots[index] == null)
                return;

            slots[index].enabled = true;
            slots[index].sprite = symbolSprites[symbolIndex];
        }

        private void ClearSlots()
        {
            entered.Clear();
            checking = false;
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null)
                {
                    slots[i].sprite = null;
                    slots[i].enabled = false;
                }
            }
        }

        private IEnumerator CheckRoutine()
        {
            checking = true;
            yield return new WaitForSecondsRealtime(0.35f);

            if (puzzle != null && puzzle.IsCorrect(entered))
            {
                if (feedback != null)
                {
                    feedback.color = SuccessColor;
                    feedback.text = "The lock clicks.";
                }

                if (LevelOneAudio.Instance != null)
                    LevelOneAudio.Instance.PlayPuzzleComplete();

                yield return StartCoroutine(SuccessRoutine());

                puzzle.OnSolved();
                Close();
            }
            else
            {
                if (feedback != null)
                {
                    feedback.color = ErrorColor;
                    feedback.text = "Wrong order. The symbols reset.";
                }

                if (LevelOneAudio.Instance != null)
                    LevelOneAudio.Instance.PlayPuzzleError();

                yield return StartCoroutine(WrongRoutine());

                ClearSlots();
                if (feedback != null)
                {
                    feedback.color = feedbackStartColor;
                    feedback.text = "Moon, star, flower...";
                }
            }
        }

        private IEnumerator WrongRoutine()
        {
            if (flashOverlay != null)
            {
                flashOverlay.color = new Color(0.82f, 0.03f, 0.04f, 0.38f);
            }

            float timer = 0f;
            while (timer < 0.42f)
            {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(timer / 0.42f);

                if (flashOverlay != null)
                {
                    Color flash = flashOverlay.color;
                    flash.a = Mathf.Lerp(0.38f, 0f, t);
                    flashOverlay.color = flash;
                }

                if (shakeTarget != null)
                {
                    float strength = Mathf.Lerp(14f, 0f, t);
                    shakeTarget.anchoredPosition = shakeStart + Random.insideUnitCircle * strength;
                }

                yield return null;
            }

            if (shakeTarget != null)
                shakeTarget.anchoredPosition = shakeStart;
            if (flashOverlay != null)
                flashOverlay.color = new Color(0.82f, 0.03f, 0.04f, 0f);
        }

        private IEnumerator SuccessRoutine()
        {
            if (successGlow != null)
            {
                successGlow.gameObject.SetActive(true);
                successGlow.color = new Color(1f, 0.82f, 0.4f, 0f);
            }

            float timer = 0f;
            while (timer < 0.8f)
            {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(timer / 0.8f);

                if (successGlow != null)
                {
                    Color glow = successGlow.color;
                    glow.a = Mathf.Sin(t * Mathf.PI) * 0.78f;
                    successGlow.color = glow;
                    successGlow.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.92f, 1.3f, t);
                }

                if (shakeTarget != null)
                {
                    float pulse = Mathf.Sin(t * Mathf.PI) * 0.012f;
                    shakeTarget.localScale = Vector3.one * (1f + pulse);
                }

                yield return null;
            }

            if (successGlow != null)
            {
                successGlow.color = new Color(1f, 0.82f, 0.4f, 0f);
                successGlow.rectTransform.localScale = Vector3.one;
            }
            if (shakeTarget != null)
                shakeTarget.localScale = Vector3.one;
        }
    }
}
