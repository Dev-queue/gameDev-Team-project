using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Distorted.LevelOne
{
    
    [DefaultExecutionOrder(-50)]
    public sealed class TutorialManager : MonoBehaviour
    {
        public GameObject tutorialCanvas;
        public CanvasGroup dimmerGroup;
        public CanvasGroup spotlightGroup;
        public RectTransform keycapBadgeRect;
        public Text keycapText;
        public Text actionLabel;
        public float fadeDuration = 0.25f;
        public float requiredHoldTime = 0.5f;
        public float sprintTimerRequirement = 0.5f;

        private static TutorialManager instance;

        private sealed class Step
        {
            public string keycap;
            public string label;

            public Step(string keycap, string label)
            {
                this.keycap = keycap;
                this.label = label;
            }
        }

        private readonly Step[] steps =
        {
            new Step("[A] / [D]", "Move"),
            new Step("[Shift]", "Run"),
            new Step("[Space]", "Jump"),
            new Step("[E]", "Interact"),
            new Step("[H]", "Hint")
        };

        private int currentStep;
        private float activeTimer;
        private bool transitioning;
        private bool closing;

        public static bool IsOpen
        {
            get { return instance != null && instance.IsTutorialOpen; }
        }

        public bool IsTutorialOpen
        {
            get { return tutorialCanvas != null && tutorialCanvas.activeSelf; }
        }

        public int CurrentStep { get { return currentStep; } }
        public int StepCount { get { return steps.Length; } }

        private void Awake()
        {
            instance = this;

            if (tutorialCanvas == null)
                tutorialCanvas = gameObject;
        }

        private void Start()
        {
            currentStep = 0;
            activeTimer = 0f;
            transitioning = false;
            closing = false;

            tutorialCanvas.SetActive(true);
            RenderStep();

            if (dimmerGroup != null) dimmerGroup.alpha = 0f;
            if (spotlightGroup != null) spotlightGroup.alpha = 0f;

            StartCoroutine(FadeOpeningRoutine());
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        private void Update()
        {
            if (!IsTutorialOpen || transitioning || closing)
                return;

            CheckRequiredInput();
            PulseKeycap();
        }

        private bool MovementPressed()
        {
            return
                Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) ||
                Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow) ||
                Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f;
        }

        private void CheckRequiredInput()
        {
            bool performed = false;
            bool needsHold = false;
            float holdTarget = requiredHoldTime;

            switch (currentStep)
            {
                case 0: 
                    performed = MovementPressed();
                    needsHold = true;
                    break;

                case 1: 
                    performed = Input.GetKey(KeyCode.LeftShift) && MovementPressed();
                    needsHold = true;
                    holdTarget = sprintTimerRequirement;
                    break;

                case 2: 
                    performed = Input.GetKeyDown(KeyCode.Space);
                    break;

                case 3: 
                    performed = Input.GetKeyDown(KeyCode.E);
                    break;

                case 4: 
                    performed = Input.GetKeyDown(KeyCode.H);
                    break;
            }

            if (!needsHold)
            {
                if (performed)
                    CompleteStep();
                return;
            }

            if (performed)
            {
                activeTimer += Time.unscaledDeltaTime;
                if (activeTimer >= holdTarget)
                    CompleteStep();
            }
            else
            {
                activeTimer = 0f;
            }
        }

        private void PulseKeycap()
        {
            if (keycapBadgeRect == null)
                return;

            float pulse = 1f + Mathf.Sin(Time.unscaledTime * 3f) * 0.025f;
            keycapBadgeRect.localScale = Vector3.one * pulse;
        }

        private void RenderStep()
        {
            if (steps.Length == 0)
                return;

            currentStep = Mathf.Clamp(currentStep, 0, steps.Length - 1);
            Step step = steps[currentStep];

            if (keycapText != null)
                keycapText.text = step.keycap;
            if (actionLabel != null)
                actionLabel.text = step.label;
            if (keycapBadgeRect != null)
                keycapBadgeRect.localScale = Vector3.one;
        }

        public void CompleteStep()
        {
            if (!IsTutorialOpen || transitioning || closing)
                return;

            activeTimer = 0f;

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayUiClick(); 

            if (currentStep >= steps.Length - 1)
            {
                closing = true;
                StartCoroutine(FinishRoutine());
                return;
            }

            transitioning = true;
            StartCoroutine(AdvanceRoutine());
        }

        private IEnumerator AdvanceRoutine()
        {
            yield return FadeCard(0f);

            currentStep++;
            RenderStep();

            yield return FadeCard(1f);
            transitioning = false;
        }

        private IEnumerator FadeCard(float targetAlpha)
        {
            if (spotlightGroup == null)
                yield break;

            float startAlpha = spotlightGroup.alpha;
            float timer = 0f;
            float duration = Mathf.Max(0.01f, fadeDuration * 0.5f);

            while (timer < duration)
            {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(timer / duration);
                spotlightGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
                yield return null;
            }

            spotlightGroup.alpha = targetAlpha;
        }

        private IEnumerator FadeOpeningRoutine()
        {
            float timer = 0f;
            float duration = Mathf.Max(0.01f, fadeDuration);
            float startDimmer = dimmerGroup != null ? dimmerGroup.alpha : 0f;
            float startSpotlight = spotlightGroup != null ? spotlightGroup.alpha : 0f;

            while (timer < duration)
            {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(timer / duration);
                if (dimmerGroup != null)
                    dimmerGroup.alpha = Mathf.Lerp(startDimmer, 0.65f, t); 
                if (spotlightGroup != null)
                    spotlightGroup.alpha = Mathf.Lerp(startSpotlight, 1f, t);
                yield return null;
            }

            if (dimmerGroup != null) dimmerGroup.alpha = 0.65f;
            if (spotlightGroup != null) spotlightGroup.alpha = 1f;
        }

        private IEnumerator FinishRoutine()
        {
            yield return FadeCard(0f);

            float timer = 0f;
            float duration = Mathf.Max(0.01f, fadeDuration);
            float startDimmer = dimmerGroup != null ? dimmerGroup.alpha : 0f;

            while (timer < duration)
            {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(timer / duration);
                if (dimmerGroup != null)
                    dimmerGroup.alpha = Mathf.Lerp(startDimmer, 0f, t);
                yield return null;
            }

            Close();
        }

        public void Close()
        {
            StopAllCoroutines();
            closing = false;
            transitioning = false;
            activeTimer = 0f;

            if (tutorialCanvas != null)
                tutorialCanvas.SetActive(false);
            if (dimmerGroup != null) dimmerGroup.alpha = 0f;
            if (spotlightGroup != null) spotlightGroup.alpha = 0f;
            if (keycapBadgeRect != null) keycapBadgeRect.localScale = Vector3.one;
        }

        public static void CloseCurrent()
        {
            if (instance != null)
                instance.Close();
        }

        public static void ReplayCurrent()
        {
            if (instance == null)
                return;

            instance.StopAllCoroutines();
            instance.currentStep = 0;
            instance.activeTimer = 0f;
            instance.transitioning = false;
            instance.closing = false;
            instance.tutorialCanvas.SetActive(true);
            instance.RenderStep();
            instance.StartCoroutine(instance.FadeOpeningRoutine());
        }
    }
}
