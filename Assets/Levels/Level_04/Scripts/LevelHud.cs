using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Levels.Level4
{
    public sealed class LevelHud : MonoBehaviour
    {
        public LevelStateManager level;
        public MiraInteractor interactor;
        public Inventory inventory;
        public PocketWatch watch;
        public Text objective, prompt, watchLabel, hint;
        public Image watchIcon, firstFragment, secondFragment, mirror, fragmentPrompt;
        public Sprite watchReady, watchCooling, watchHalfway;
        public RectTransform marker, canvas;
        public Camera worldCamera;
        public Button help;
        [SerializeField] private Button nextHint, closeHint;
        public bool showHints;
        public Font hudFont;
        private TMP_FontAsset sdfFont;
        private bool ownsSdfFont;
        private TMP_Text objectiveText, promptText, cooldownText, hintText;
        private int hintStep;
        private float echoHintUntil;
        private const string CageHint = "Echo: What else could you leave on the plate to hold it down?";
        private string lastObjective;

        private void Awake()
        {
            if (!enabled) return;
            var scaler = GetComponent<CanvasScaler>();
            var overlay = GetComponent<Canvas>();
            if (overlay)
            {
                overlay.renderMode = RenderMode.ScreenSpaceOverlay;
                overlay.pixelPerfect = true;
            }
            Vector2 reference = new Vector2(1920, 1080);
            float factor = 1f;
            if (scaler && scaler.referenceResolution.x > 0)
                factor = reference.x / scaler.referenceResolution.x;
            if (scaler)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = reference;
            }
            var uiRects = GetComponentsInChildren<RectTransform>(true);
            for (int i = 0; i < uiRects.Length; i++)
            {
                var rect = uiRects[i];
                if (rect == transform) continue;
                rect.anchoredPosition = Round(rect.anchoredPosition * factor);
                rect.sizeDelta = Round(rect.sizeDelta * factor);
                rect.localScale = Vector3.one;
            }

            if (hudFont)
            {
                sdfFont = TMP_FontAsset.CreateFontAsset(hudFont);
                ownsSdfFont = sdfFont;
            }
            if (!sdfFont) sdfFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            var legacyLabels = GetComponentsInChildren<Text>(true);
            for (int i = 0; i < legacyLabels.Length; i++)
            {
                var legacy = legacyLabels[i];
                var go = new GameObject(legacy.name + " SDF", typeof(RectTransform));
                go.SetActive(false);
                var rect = (RectTransform)go.transform;
                rect.SetParent(legacy.rectTransform, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                var text = go.AddComponent<TextMeshProUGUI>();
                if (sdfFont) text.font = sdfFont;
                text.text = legacy.text;
                text.fontSize = Mathf.Round(legacy.fontSize * factor);
                text.alignment = TextAlignmentOptions.Center;
                if (legacy.alignment == TextAnchor.MiddleLeft)
                    text.alignment = TextAlignmentOptions.MidlineLeft;
                text.color = legacy.color;
                text.raycastTarget = false;
                legacy.enabled = false;
                go.SetActive(true);
                if (legacy == objective) objectiveText = text;
                if (legacy == prompt) promptText = text;
                if (legacy == watchLabel) cooldownText = text;
                if (legacy == hint) hintText = text;
            }
            if (fragmentPrompt) fragmentPrompt.gameObject.SetActive(false);
        }

        private static Vector2 Round(Vector2 value) => new Vector2(Mathf.Round(value.x), Mathf.Round(value.y));

        private void OnDestroy()
        {
            if (!ownsSdfFont || !sdfFont) return;
            var atlases = sdfFont.atlasTextures;
            for (int i = 0; i < atlases.Length; i++)
            {
                if (atlases[i]) Destroy(atlases[i]);
            }
            if (sdfFont.material) Destroy(sdfFont.material);
            Destroy(sdfFont);
        }

        private void OnEnable()
        {
            if (level)
            {
                level.Updated += RefreshObjective;
                level.CageHintRequested += ShowCageHint;
            }
            if (inventory) inventory.Changed += RefreshItems;
            if (interactor) interactor.TargetChanged += RefreshPrompt;
            if (showHints && help) help.onClick.AddListener(RequestHint);
            if (nextHint) nextHint.onClick.AddListener(RequestHint);
            if (closeHint) closeHint.onClick.AddListener(CloseHint);
            RefreshObjective();
            RefreshItems();
            if (interactor) RefreshPrompt(interactor.Target);
            else RefreshPrompt(null);
        }

        private void OnDisable()
        {
            if (level)
            {
                level.Updated -= RefreshObjective;
                level.CageHintRequested -= ShowCageHint;
            }
            if (inventory) inventory.Changed -= RefreshItems;
            if (interactor) interactor.TargetChanged -= RefreshPrompt;
            if (help) help.onClick.RemoveListener(RequestHint);
            if (nextHint) nextHint.onClick.RemoveListener(RequestHint);
            if (closeHint) closeHint.onClick.RemoveListener(CloseHint);
        }

        private void Update()
        {
            UpdateWatch();
            if (showHints && Input.GetKeyDown(KeyCode.H)) RequestHint();
            UpdateHint();
        }

        private void ShowCageHint() => echoHintUntil = Time.time + 5f;

        public void RequestHint()
        {
            if (!showHints || !level || !level.HintTarget) return;
            hintStep = hintStep == 0 ? 1 : 2;
        }

        private void CloseHint()
        {
            hintStep = 0;
            echoHintUntil = 0f;
        }

        private void RefreshObjective()
        {
            string value = string.Empty;
            if (level) value = level.Objective;
            if (lastObjective != value)
            {
                lastObjective = value;
                CloseHint();
            }
            if (objectiveText) objectiveText.text = value;
        }

        private void RefreshItems()
        {
            if (firstFragment) firstFragment.enabled = inventory && inventory.Has(LevelItem.FragmentOne);
            if (secondFragment) secondFragment.enabled = inventory && inventory.Has(LevelItem.FragmentTwo);
            if (mirror) mirror.enabled = inventory && inventory.Has(LevelItem.HandMirror);
        }

        private void RefreshPrompt(LevelInteractable target)
        {
            bool isFragmentPrompt = target is DoorSlot && fragmentPrompt && fragmentPrompt.sprite;
            if (fragmentPrompt) fragmentPrompt.gameObject.SetActive(isFragmentPrompt);
            if (!prompt || !promptText) return;
            prompt.transform.parent.gameObject.SetActive(target && !isFragmentPrompt);
            if (target) promptText.text = target.Prompt;
            else promptText.text = string.Empty;
        }

        private void UpdateWatch()
        {
            bool active = inventory && inventory.Watch && watch;
            if (watchIcon)
            {
                watchIcon.enabled = active;
                if (active)
                {
                    if (watch.Ready) watchIcon.sprite = watchReady;
                    else if (watch.Recharge >= .5f) watchIcon.sprite = watchHalfway;
                    else watchIcon.sprite = watchCooling;
                }
            }
            if (!cooldownText) return;
            if (!active) cooldownText.text = "WATCH";
            else if (watch.Frozen) cooldownText.text = "FROZEN";
            else if (watch.Ready) cooldownText.text = "Q  READY";
            else cooldownText.text = "COOLDOWN";
        }

        private void UpdateHint()
        {
            bool echoSpeaking = Time.time < echoHintUntil;
            bool manualHint = showHints && hintStep > 0 && level;
            bool highlighting = manualHint && hintStep == 1 && !echoSpeaking && level.HintTarget;
            if (marker)
            {
                bool visible = false;
                if (highlighting && worldCamera && canvas)
                {
                    var point = worldCamera.WorldToScreenPoint(level.HintTarget.position + Vector3.up);
                    visible = point.z > 0;
                    point.x = Mathf.Clamp(point.x, 26f, Mathf.Max(26f, Screen.width - 26f));
                    point.y = Mathf.Clamp(point.y, 64f, Mathf.Max(64f, Screen.height - 54f));
                    if (visible && RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas,point,null,out Vector2 relative))
                        marker.anchoredPosition = Round(relative);
                }
                marker.gameObject.SetActive(visible);
            }
            if (hint)
            {
                hint.transform.parent.gameObject.SetActive(echoSpeaking || manualHint);
                if (nextHint) nextHint.gameObject.SetActive(manualHint && hintStep == 1 && !echoSpeaking);
                if (hintText && (echoSpeaking || manualHint))
                {
                    if (echoSpeaking) hintText.text = CageHint;
                    else hintText.text = hintStep == 1 ? "Follow the marker to your next objective." : level.Objective;
                }
            }
        }
    }
}
