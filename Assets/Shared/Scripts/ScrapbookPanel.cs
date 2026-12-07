using System;
using UnityEngine;
using UnityEngine.UI;

namespace Distorted.SystemUI
{
    public sealed class ScrapbookPanel : MonoBehaviour
    {
        [Serializable]
        public sealed class Entry
        {
            public string title;
            public string chapter;
            public Sprite image;
            public Sprite description;
        }

        public Sprite book, card, close, previous, next;
        public Sprite[] tabs, selectedTabs;
        public Entry[] journal, inventory, characters;

        [SerializeField] private RectTransform scrapbookOverlay;
        [SerializeField] private RectTransform bookFrame;
        [SerializeField] private RectTransform[] inventoryPages;
        [SerializeField] private Button[] inventoryButtons;

        [SerializeField] private RectTransform journalPage, charactersPage;
        [SerializeField] private Button[] journalButtons, characterButtons;

        [SerializeField] private AudioClip pageTurn;

        private GameplayUiAudio uiAudio;
        private readonly Color ink = new Color32(89, 48, 40, 255);
        private GameObject overlay;
        private RectTransform page;
        private Font font;
        private int tab, sheet, selected = -1;

        public bool IsOpen => overlay != null && overlay.activeSelf;

        private void Awake() => scrapbookOverlay.gameObject.SetActive(false);

        public void Toggle()
        {
            if (IsOpen)
            {
                Close();
                return;
            }

            if (overlay == null)
                Build();
            overlay.SetActive(true);
            ResizeBook();
        }

        public void Close()
        {
            if (overlay != null)
                overlay.SetActive(false);
        }

        private void Build()
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            overlay = scrapbookOverlay.gameObject;
            uiAudio = GetComponent<GameplayUiAudio>();
            Bind(journalButtons, journal);
            Bind(inventoryButtons, inventory);
            Bind(characterButtons, characters);
            // Keep the authored offsets and font sizes in the same space as the book art.
            var fit = bookFrame.GetComponent<AspectRatioFitter>();
            float aspect = fit.aspectRatio;
            fit.enabled = false;
            const float referenceHeight = 567.32f;
            bookFrame.anchorMin = bookFrame.anchorMax = bookFrame.pivot = new Vector2(.5f, .5f);
            bookFrame.anchoredPosition = Vector2.zero;
            bookFrame.sizeDelta = new Vector2(referenceHeight * aspect, referenceHeight);
            BuildPage(bookFrame);
        }

        private void Bind(Button[] buttons, Entry[] entries)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i;
                buttons[i].onClick.AddListener(() =>
                {
                    selected = index;
                    ShowDetails(entries);
                });
            }
        }

        private void LateUpdate()
        {
            if (IsOpen)
                ResizeBook();
        }

        private void ResizeBook()
        {
            var area = (RectTransform)bookFrame.parent;
            Vector2 available = area.rect.size;
            if (available.x <= 0f || available.y <= 0f)
                return;

            Vector2 design = bookFrame.sizeDelta;
            float scale = Mathf.Min(available.x / design.x, available.y / design.y);
            bookFrame.localScale = new Vector3(scale, scale, 1f);
        }

        private void BuildPage(RectTransform frame)
        {
            if (page != null)
            {
                page.gameObject.SetActive(false);
                Destroy(page.gameObject);
            }

            page = Make("Page contents", frame, 0, 0, 1, 1);
            for (int i = 0; i < tabs.Length; i++)
            {
                int choice = i;
                float x = .13f + .24f * i;
                ButtonAt(page, "Tab " + tabs[i].name, i == tab ? selectedTabs[i] : tabs[i],
                    x, .89f, x + .23f, 1.02f, () => { tab = choice; sheet = 0; selected = -1; BuildPage(frame); });
            }
            ButtonAt(page, "Close", close, .91f, .86f, .97f, .96f, Close);

            Entry[] entries = tab == 0 ? journal : tab == 1 ? inventory : characters;
            int pageSize = tab == 1 ? (inventory.Length + 1) / 2 : entries.Length;
            journalPage.gameObject.SetActive(tab == 0);
            charactersPage.gameObject.SetActive(tab == 2);
            for (int i = 0; i < inventoryPages.Length; i++)
                inventoryPages[i].gameObject.SetActive(tab == 1 && sheet == i);

            if (tab == 1 && inventory.Length > pageSize)
            {
                if (sheet > 0)
                    ButtonAt(page, "Previous page", previous, .09f, .065f, .18f, .14f,
                        () => { sheet--; selected = -1; BuildPage(frame); });
                if (sheet == 0)
                    ButtonAt(page, "Next page", next, .34f, .065f, .43f, .14f,
                        () => { sheet++; selected = -1; BuildPage(frame); });
                Label(Make("Page number", page, .18f, .063f, .34f, .14f), (sheet + 1) + " / 2", 20);
            }
            ShowDetails(entries);
        }

        private RectTransform details;
        private void ShowDetails(Entry[] entries)
        {
            if (details != null)
            {
                details.gameObject.SetActive(false);
                Destroy(details.gameObject);
            }
            details = Make("Selected entry", page, .54f, .16f, .93f, .85f);
            if (selected < 0)
            {
                Label(Make("Selection prompt", details, 0, .4f, 1, .6f), "Select an entry", 26);
                return;
            }

            Entry entry = entries[selected];
            Label(Make("Title", details, 0, .85f, 1, 1), entry.title, 32);
            Sprite sprite = tab == 0 ? journalButtons[selected].image.sprite :
                tab == 1 ? inventoryButtons[selected].image.sprite :
                characterButtons[selected].transform.Find("Card layout/Portrait").GetComponent<Image>().sprite;
            Art(Make("Selected image", details, .1f, .33f, .9f, .83f), sprite);
            Label(Make("Description", details, .06f, 0, .94f, .31f),
                ScrapbookDescriptions.Get(tab, entry.title), 28);
        }

        private RectTransform ButtonAt(Transform parent, string name, Sprite sprite,
            float left, float bottom, float right, float top, UnityEngine.Events.UnityAction click)
        {
            var rect = Make(name, parent, left, bottom, right, top);
            var image = Art(rect, sprite);
            image.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() =>
            {
                if (uiAudio != null)
                {
                    if (click == (UnityEngine.Events.UnityAction)Close)
                        uiAudio.PlayClick();
                    else
                        uiAudio.PlayEffect(pageTurn);
                }
                click.Invoke();
            });
            return rect;
        }

        private static RectTransform Make(string name, Transform parent, float left, float bottom, float right, float top)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(left, bottom);
            rect.anchorMax = new Vector2(right, top);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Image Art(RectTransform rect, Sprite sprite)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.enabled = sprite != null;
            return image;
        }

        private void Label(RectTransform rect, string value, int maxSize)
        {
            var label = rect.gameObject.AddComponent<Text>();
            label.font = font;
            label.text = value;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = ink;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 8;
            label.resizeTextMaxSize = maxSize;
            label.raycastTarget = false;
        }
    }
}
