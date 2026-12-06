using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Levels.Level4
{
    public sealed class LevelHud : MonoBehaviour
    {
        [SerializeField] private LevelStateManager level;
        [SerializeField] private MiraInteractor interactor;
        [SerializeField] private Inventory inventory;
        [SerializeField] private PocketWatch watch;
        [SerializeField] private Text objective, prompt, watchLabel, hint;
        [SerializeField] private Image watchIcon, firstFragment, secondFragment, mirror, fragmentPrompt;
        [SerializeField] private Sprite watchReady, watchCooling, watchHalfway;
        [SerializeField] private RectTransform marker, canvas;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Button help;
        [SerializeField] private Font hudFont;
        private TMP_FontAsset sdfFont;
        private bool ownsSdfFont;
        private TMP_Text objectiveText, promptText, cooldownText, hintText;
        private int hintStep;
        private float hintUntil;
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
            float factor = scaler && scaler.referenceResolution.x > 0 ? reference.x / scaler.referenceResolution.x : 1f;
            if (scaler)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = reference;
            }
            foreach (var rect in GetComponentsInChildren<RectTransform>(true))
            {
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
            foreach (var legacy in GetComponentsInChildren<Text>(true))
            {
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
                text.alignment = legacy.alignment == TextAnchor.MiddleLeft ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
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
            foreach (var atlas in sdfFont.atlasTextures)
                if (atlas) Destroy(atlas);
            if (sdfFont.material) Destroy(sdfFont.material);
            Destroy(sdfFont);
        }

        private void OnEnable()
        {
            if (level) level.Updated += RefreshObjective;
            if (inventory) inventory.Changed += RefreshItems;
            if (interactor) interactor.TargetChanged += RefreshPrompt;
            if (help) help.onClick.AddListener(RequestHint);
            RefreshObjective();
            RefreshItems();
            RefreshPrompt(interactor ? interactor.Target : null);
        }

        private void OnDisable()
        {
            if (level) level.Updated -= RefreshObjective;
            if (inventory) inventory.Changed -= RefreshItems;
            if (interactor) interactor.TargetChanged -= RefreshPrompt;
            if (help) help.onClick.RemoveListener(RequestHint);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.H)) RequestHint();
            UpdateWatch();
            UpdateHint();
        }

        public void RequestHint()
        {
            if (!level || !level.HintTarget) return;
            hintStep = hintStep == 0 ? 1 : 2;
            hintUntil = Time.time + 5f;
        }

        private void RefreshObjective()
        {
            string value = level ? level.Objective : string.Empty;
            if (lastObjective != value)
            {
                lastObjective = value;
                hintStep = 0;
                hintUntil = 0;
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
            if (!prompt || !promptText) return;
            prompt.transform.parent.gameObject.SetActive(target);
            promptText.text = target ? target.Prompt : string.Empty;
        }

        private void UpdateWatch()
        {
            bool active = inventory && inventory.Watch && watch;
            if (watchIcon)
            {
                watchIcon.enabled = active;
                if (active) watchIcon.sprite = watch.Ready ? watchReady : watch.Recharge >= .5f ? watchHalfway : watchCooling;
            }
            if (cooldownText) cooldownText.text = !active ? "WATCH" : watch.Frozen ? "FROZEN" : watch.Ready ? "Q  READY" : "COOLDOWN";
        }

        private void UpdateHint()
        {
            bool highlighting = hintStep == 1 && Time.time < hintUntil && level && level.HintTarget;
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
                bool instruction = hintStep == 2 && Time.time < hintUntil && level;
                hint.transform.parent.gameObject.SetActive(instruction);
                if (instruction && hintText) hintText.text = level.Objective;
            }
        }
    }
}
