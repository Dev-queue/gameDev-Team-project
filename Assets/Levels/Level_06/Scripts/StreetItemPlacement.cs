using Distorted.SystemUI;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level6
{
    [DisallowMultipleComponent]
    public sealed class StreetItemPlacement : MonoBehaviour
    {
        private static readonly string[] ItemNames = { "Teddy-Bear-I", "Teddy-Bear-II", "Music-Box" };
        private static readonly string[] HintNames =
            { "Teddy_Left_Blue_Hint", "Teddy_Right_Blue_Hint", "Music_Box_Blue_Hint" };
        private const float PlacementRange = 2f;
        private readonly SpriteRenderer[] targets = new SpriteRenderer[3];
        private readonly Image[] icons = new Image[3];
        private readonly bool[] placed = new bool[3];
        private readonly GameObject[] props = new GameObject[3];
        internal bool AnyBearPlaced => placed[0] || placed[1];
        internal bool BearsPlaced => placed[0] && placed[1];
        internal bool MusicBoxPlaced => placed[2];
        internal bool HasBossStations => targets[0] != null && targets[1] != null && targets[2] != null;
        internal float BearStationX => (targets[0].transform.position.x + targets[1].transform.position.x) / 2f;
        internal float MusicStationX => targets[2].transform.position.x;
        private BedroomPreviewMovement player;
        private MiraHealth health;
        private Transform itemBar;
        private AudioSource effects;
        private AudioClip placeSound;
        private AudioClip musicBoxSound;
        private int remaining;
        private int nearbyItem = -1;
        internal string PlacementHint => nearbyItem >= 0 && health != null && health.Hearts > 0
            ? "Press E to place " + ItemNames[nearbyItem].Replace('-', ' ')
            : null;

        internal void AdvancePlacementPhase(int phase)
        {
            int first = phase == 1 ? 0 : 2;
            int last = phase == 1 ? 1 : 2;
            for (int i = first; i <= last; i++)
            {
                if (!placed[i])
                    continue;
                Destroy(props[i]);
                targets[i].enabled = false;
            }
        }

        private void Start()
        {
            GameObject canvasObject = new GameObject("Street Placement Items", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject bar = new GameObject("Items", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            RectTransform barRect = bar.GetComponent<RectTransform>();
            barRect.SetParent(canvas.transform, false);
            barRect.anchorMin = barRect.anchorMax = barRect.pivot = new Vector2(.5f, 0f);
            barRect.anchoredPosition = new Vector2(0f, 24f);
            barRect.sizeDelta = new Vector2(284f, 86f);
            itemBar = barRect;
            HorizontalLayoutGroup layout = bar.GetComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 12f;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            for (int i = 0; i < ItemNames.Length; i++)
            {
                Texture2D texture = Resources.Load<Texture2D>("Level6/StreetItems/" + ItemNames[i]);
                targets[i] = GameObject.Find(HintNames[i])?.GetComponent<SpriteRenderer>();
                if (texture == null || targets[i] == null)
                    continue;

                GameObject icon = new GameObject(ItemNames[i], typeof(RectTransform), typeof(Image),
                    typeof(LayoutElement));
                icon.transform.SetParent(barRect, false);
                icons[i] = icon.GetComponent<Image>();
                icons[i].sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                    new Vector2(.5f, .5f), 100f);
                icons[i].preserveAspect = true;
                icons[i].raycastTarget = false;
                LayoutElement size = icon.GetComponent<LayoutElement>();
                size.preferredWidth = size.preferredHeight = 84f;
                remaining++;
            }

            placeSound = Resources.Load<AudioClip>("Level6/CollectItem");
            musicBoxSound = Resources.Load<AudioClip>("Level6/StreetMusicBox");
            effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            if (remaining == 0)
                canvasObject.SetActive(false);
        }

        private void Update()
        {
            nearbyItem = -1;
            if (remaining == 0 || Time.timeScale == 0f)
                return;

            if (player == null)
            {
                foreach (MiraHealth candidate in FindObjectsOfType<MiraHealth>())
                {
                    if (candidate.gameObject.scene != gameObject.scene ||
                        !candidate.TryGetComponent(out BedroomPreviewMovement movement))
                        continue;
                    player = movement;
                    health = candidate;
                    break;
                }
            }

            if (player == null || player.IsHudOpen)
                return;

            int nearest = -1;
            float distance = PlacementRange;
            for (int i = 0; i < targets.Length; i++)
            {
                if (placed[i] || icons[i] == null)
                    continue;
                float gap = Mathf.Abs(targets[i].bounds.center.x - player.transform.position.x);
                if (gap > distance)
                    continue;
                distance = gap;
                nearest = i;
            }

            nearbyItem = nearest;
            if (nearest >= 0 && health.Hearts > 0 && Input.GetKeyDown(KeyCode.E))
            {
                PlaceItem(nearest);
                nearbyItem = -1;
            }
        }

        private void PlaceItem(int index)
        {
            SpriteRenderer target = targets[index];
            Sprite item = icons[index].sprite;
            Bounds slot = target.bounds;
            GameObject prop = new GameObject(ItemNames[index], typeof(SpriteRenderer));
            props[index] = prop;
            prop.transform.SetParent(transform, false);
            float scale = Mathf.Min(slot.size.x / item.bounds.size.x, slot.size.y / item.bounds.size.y);
            prop.transform.localScale = Vector3.one * scale;
            prop.transform.position = new Vector3(slot.center.x,
                slot.min.y + item.bounds.extents.y * scale, slot.center.z);
            SpriteRenderer renderer = prop.GetComponent<SpriteRenderer>();
            renderer.sprite = item;
            renderer.sortingLayerID = target.sortingLayerID;
            renderer.sortingOrder = Mathf.Min(13, target.sortingOrder);

            target.enabled = false;
            icons[index].gameObject.SetActive(false);
            placed[index] = true;
            remaining--;
            if (remaining == 0)
                itemBar.gameObject.SetActive(false);
            if (placeSound != null && PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                effects.PlayOneShot(placeSound, .45f);
            if (index == 2 && musicBoxSound != null)
                StartCoroutine(PlayMusicBox());
        }

        private System.Collections.IEnumerator PlayMusicBox()
        {
            AudioSource melody = gameObject.AddComponent<AudioSource>();
            melody.playOnAwake = false;
            melody.clip = musicBoxSound;
            melody.volume = .5f;
            melody.Play();
            float stopAt = Time.unscaledTime + 4f;
            while (Time.unscaledTime < stopAt && melody.isPlaying)
            {
                melody.mute = PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 0;
                yield return null;
            }
            Destroy(melody);
        }
    }
}
