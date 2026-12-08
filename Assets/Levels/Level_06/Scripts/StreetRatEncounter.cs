using System;
using System.Collections;
using System.Linq;
using Distorted.SystemUI;
using UnityEngine;

namespace Levels.Level6
{
    [DisallowMultipleComponent]
    public sealed class StreetRatEncounter : MonoBehaviour
    {
        private const float RatSpeed = 2.6f;
        private const float DistortionScale = 1.5f;
        private const int RatCount = 2;
        private const float RatSpawnInterval = 2f;
        private const float RatJumpClearance = .45f;
        private Sprite[] runFrames;
        private MiraHealth mira;
        private BedroomPreviewMovement streetMovement;
        private BoxCollider2D miraHitBox;
        private float nextHit;
        private float roadHeight;
        private float manholeX;
        private float triggerX;
        private bool showStreetHearts;
        private int orbHits;
        private Sprite[] orbFrames;
        private string bossMessage;
        private Texture2D heartsArt;
        private Texture2D bossHeartsArt;
        private const int BossMaxHearts = 3;
        private int bossHearts = BossMaxHearts;
        private SpriteRenderer activeDistortion;
        private bool miraOrbInFlight;
        private float nextMiraShot;
        private Sprite[] miraOrbFrames;
        private AudioSource combatAudio;
        private AudioClip miraShotSound, distortionShotSound, heartLostSound;
        private Texture2D hintOwl, hintBox;
        private Texture2D hintInteractKey;
        private AudioSource hintAudio;
        private AudioClip hintOpenSound, hintCloseSound;
        private Font hintFont;
        private bool streetHintOpen;
        private StreetHintLayout hintLayout;
        private bool arenaStarted;
        private GameplayHudPause sharedPause;
        private RectTransform miraHeartsRect, hudIconsRect;
        private GameObject gameOverOverlay;
        private GameObject pauseOverlay;
        private SpriteRenderer[] bearLights;

        private IEnumerator Start()
        {
            heartsArt = Resources.Load<Texture2D>("Level6/StreetMiraHearts");
            miraOrbFrames = LoadOrbFrames("Level6/StreetMiraOrb");
            combatAudio = gameObject.AddComponent<AudioSource>();
            combatAudio.playOnAwake = false;
            miraShotSound = Resources.Load<AudioClip>("Level6/MiraOrbSound");
            distortionShotSound = Resources.Load<AudioClip>("Level6/DistortionOrbSound");
            heartLostSound = Resources.Load<AudioClip>("Level6/StreetHeartLost");
            bearLights = gameObject.scene.GetRootGameObjects()
                .Where(root => root.name == "Fear_Light_Ring" || root.name.StartsWith("Fear_Light_Ring ("))
                .Select(root => root.GetComponent<SpriteRenderer>())
                .Where(ring => ring != null).ToArray();
            SetBearLights(false);
            bossHeartsArt = Resources.Load<Texture2D>("Level6/StreetBossHearts");
            hintOwl = Resources.Load<Texture2D>("Level6/StreetHintOwl");
            hintBox = Resources.Load<Texture2D>("Level6/StreetHintBox");
            hintInteractKey = Resources.Load<Texture2D>("Level6/StreetHintInteractKey");
            hintFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            hintOpenSound = Resources.Load<AudioClip>("Level6/BedroomHintOpen");
            hintCloseSound = Resources.Load<AudioClip>("Level6/BedroomHintClose");
            hintAudio = gameObject.AddComponent<AudioSource>();
            hintAudio.playOnAwake = false;
            hintLayout = FindObjectOfType<StreetHintLayout>();
            if (hintLayout == null || hintLayout.owlButton == null)
                hintLayout = StreetHintCanvasSetup.CreateCanvas();
            if (UnityEngine.EventSystems.EventSystem.current == null &&
                FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
                new GameObject("Hint EventSystem", typeof(UnityEngine.EventSystems.EventSystem),
                    typeof(UnityEngine.EventSystems.StandaloneInputModule));
            if (hintLayout != null && hintLayout.owlButton != null)
                hintLayout.owlButton.onClick.AddListener(ToggleStreetHint);
            GameObject road = GameObject.Find("Asphalt");
            GameObject[] lamps = gameObject.scene.GetRootGameObjects()
                .Where(root => root.name == "Streetlamp" ||
                    root.name.StartsWith("Streetlamp (", StringComparison.Ordinal))
                .OrderBy(root => root.transform.position.x)
                .ToArray();
            Texture2D covers = Resources.Load<Texture2D>("Level6/StreetManhole");
            Texture2D rats = Resources.Load<Texture2D>("Level6/StreetRatRun");
            if (road == null || lamps.Length < 3 || covers == null || rats == null ||
                !road.TryGetComponent(out BoxCollider2D asphalt))
                yield break;

#if UNITY_EDITOR
            if (!FindMira())
                BedroomPreviewMovement.SpawnStreetPreview(gameObject.scene);
#endif
            Bounds roadBounds = asphalt.bounds;
            roadHeight = roadBounds.max.y;
            GameObject placedDistortion = GameObject.Find("DistortionIdlePreview") ?? GameObject.Find("Distortion");
            SpriteRenderer authoredDistortion = placedDistortion?.GetComponent<SpriteRenderer>();
            GameObject preview = GameObject.Find("Distortion");
            if (authoredDistortion != null && preview != null && preview != placedDistortion)
                preview.SetActive(false);
            SpriteRenderer blueShop = GameObject.Find("Blue_Awning_Shop")?.GetComponent<SpriteRenderer>();
            if (blueShop != null)
                StartCoroutine(ShowDistortion(authoredDistortion, blueShop.bounds.max.x));
            triggerX = lamps[1].transform.position.x;
            manholeX = lamps[2].transform.position.x;

            int coverWidth = covers.width / 2;
            int coverHeight = covers.height / 2;
            Sprite closed = MakeSprite(covers, new Rect(0, coverHeight, coverWidth, coverHeight), 300f);
            Sprite opening = MakeSprite(covers, new Rect(coverWidth, coverHeight, coverWidth, coverHeight), 300f);
            Sprite open = MakeSprite(covers, new Rect(0, 0, coverWidth, coverHeight), 300f);
            SpriteRenderer manhole = GameObject.Find("Street Manhole")?.GetComponent<SpriteRenderer>();
            if (manhole == null)
                manhole = MakeRenderer("Street Manhole", new Vector3(manholeX, roadHeight, 0f), 9);
            manholeX = manhole.transform.position.x;
            manhole.sprite = closed;
            AddManholeBarrier(manholeX);

            runFrames = new Sprite[6];
            int frameWidth = rats.width / runFrames.Length;
            for (int i = 0; i < runFrames.Length; i++)
                runFrames[i] = MakeSprite(rats, new Rect(i * frameWidth, 0, frameWidth, rats.height), 130f,
                    new Vector2(.5f, .1f));

            yield return new WaitUntil(() => FindMira() && mira.transform.position.x >= triggerX);
            manhole.sprite = opening;
            yield return new WaitForSeconds(.45f);
            manhole.sprite = open;
            yield return new WaitForSeconds(.4f);

            for (int i = 0; i < RatCount; i++)
            {
                if (i > 0)
                    yield return new WaitForSeconds(RatSpawnInterval);
                StartCoroutine(RunRat(i + 1));
            }
        }

        private void AddManholeBarrier(float x)
        {
            GameObject barrier = new GameObject("Manhole Jump Barrier", typeof(BoxCollider2D));
            barrier.transform.SetParent(transform, false);
            barrier.transform.position = new Vector3(x, roadHeight + .27f, 0f);
            barrier.GetComponent<BoxCollider2D>().size = new Vector2(.85f, .54f);
        }

        private IEnumerator ShowDistortion(SpriteRenderer distortion, float bossX)
        {
            if (distortion != null)
                distortion.enabled = false;
            orbFrames = LoadOrbFrames("Level6/StreetVioletOrb");
            Texture2D texture = Resources.Load<Texture2D>("Level6/StreetDistortion");
            if (texture == null)
                yield break;

            StreetItemPlacement items = GetComponent<StreetItemPlacement>();
            if (items == null)
                yield break;

            yield return new WaitUntil(() => items.AnyBearPlaced);

            Vector3 bossPosition = new Vector3(bossX, roadHeight, 0f);
            if (distortion == null)
            {
                distortion = MakeRenderer("Distortion", bossPosition, 14);
                distortion.transform.localScale = Vector3.one * DistortionScale;
            }
            else
            {
                distortion.enabled = true;
            }
            float pixelsPerUnit = distortion.sprite != null ? distortion.sprite.pixelsPerUnit : 55f;
            Sprite[] idle = ReadDistortionFrames(texture, 4, 1, 4, pixelsPerUnit);
            Texture2D attackTexture = Resources.Load<Texture2D>("Level6/StreetDistortionAttack");
            Sprite[] attack = attackTexture != null ? ReadDistortionFrames(attackTexture, 6, 6, 32, pixelsPerUnit) : null;
            FitDistortionCollider(distortion);
            WaitForSeconds idleFrameDelay = new WaitForSeconds(1f / 8f);
            WaitForSeconds attackFrameDelay = new WaitForSeconds(1f / 15f);
            arenaStarted = true;
            activeDistortion = distortion;
            bossMessage = "Hold F to fire";
            while (FindMira() && mira.Hearts > 0 && bossHearts > 0)
            {
                SetBearLights(items.BearsPlaced);
                Collider2D playerBody = mira.GetComponent<Collider2D>();
                if (playerBody == null)
                    yield break;

                for (int frame = 0; frame < 5 && attack != null; frame++)
                {
                    distortion.sprite = attack[frame];
                    yield return attackFrameDelay;
                }

                Vector3 origin = distortion.bounds.center;
                Vector3 aim = playerBody.bounds.center;
                SpriteRenderer pulse = MakeRenderer("Distortion Energy", origin, 18);
                PlayCombatSound(distortionShotSound, .65f);
                Sprite fallback = orbFrames == null ? MakeEffectSprite(Texture2D.whiteTexture, .22f) : null;
                pulse.sprite = fallback;
                Vector3 previous = origin;
                bool contacted = false;
                for (int frame = 1; frame <= 12 && bossHearts > 0; frame++)
                {
                    Vector3 current = Vector3.Lerp(origin, aim, frame / 12f);
                    pulse.transform.position = current;
                    if (orbFrames != null)
                        pulse.sprite = orbFrames[(frame - 1) * orbFrames.Length / 12];

                    Bounds body = playerBody.bounds;
                    body.Expand(new Vector3(.55f, .55f, 1f));
                    Vector3 travel = current - previous;
                    if (body.Contains(current) || (travel.sqrMagnitude > 0f &&
                        body.IntersectRay(new Ray(previous, travel.normalized), out float distance) &&
                        distance <= travel.magnitude))
                    {
                        contacted = true;
                        break;
                    }
                    previous = current;
                    yield return attackFrameDelay;
                }

                Destroy(pulse.gameObject);
                if (fallback != null)
                    Destroy(fallback);
                if (contacted && bossHearts > 0 && mira.Hearts > 0 && !MiraIsInBearLight())
                {
                    streetMovement.ShowStreetHit();
                    if (++orbHits == 2)
                    {
                        orbHits = 0;
                        mira.TakeDamage(1);
                        PlayCombatSound(heartLostSound, .25f);
                    }
                }

                for (int frame = 0; frame < 9 && bossHearts > 0 && mira.Hearts > 0; frame++)
                {
                    distortion.sprite = idle[frame % idle.Length];
                    yield return idleFrameDelay;
                }
            }
            if (bossHearts == 0)
            {
                activeDistortion = null;
                bossMessage = "Distortion defeated";
                SetBearLights(false);
                for (int step = 1; step <= 12; step++)
                {
                    Color color = distortion.color;
                    color.a = 1f - step / 12f;
                    distortion.color = color;
                    yield return new WaitForSeconds(.045f);
                }
                Destroy(distortion.gameObject);
            }
        }

        private void Update()
        {
            if (activeDistortion == null || bossHearts <= 0 || miraOrbInFlight ||
                mira == null || mira.Hearts == 0 || streetMovement.IsHudOpen ||
                Time.timeScale <= 0f || Time.time < nextMiraShot || !Input.GetKey(KeyCode.F))
                return;

            nextMiraShot = Time.time + .5f;
            StartCoroutine(PlayMiraOrbHit(activeDistortion));
        }

        private void SetBearLights(bool visible)
        {
            foreach (SpriteRenderer ring in bearLights)
                ring.enabled = visible;
        }

        private bool MiraIsInBearLight()
        {
            if (mira == null || streetMovement.HeightAboveStreet > .35f)
                return false;

            float x = mira.transform.position.x;
            foreach (SpriteRenderer ring in bearLights)
            {
                if (ring == null || !ring.enabled || !ring.gameObject.activeInHierarchy)
                    continue;
                Bounds bounds = ring.bounds;
                if (x >= bounds.min.x && x <= bounds.max.x)
                    return true;
            }
            return false;
        }

        private IEnumerator PlayMiraOrbHit(SpriteRenderer target)
        {
            PlayCombatSound(miraShotSound, .55f);
            miraOrbInFlight = true;
            SpriteRenderer artwork = streetMovement.StreetArtwork;
            Vector3 start = artwork != null ? artwork.bounds.center : mira.transform.position;
            Vector3 end = target.bounds.center;
            SpriteRenderer shot = MakeRenderer("Mira Protective Orb", start, 19);
            shot.flipX = end.x > start.x;
            Sprite fallback = miraOrbFrames == null ? MakeEffectSprite(Texture2D.whiteTexture, .22f) : null;
            WaitForSeconds delay = new WaitForSeconds(.055f);
            for (int frame = 0; frame < 8; frame++)
            {
                shot.sprite = miraOrbFrames != null ? miraOrbFrames[frame] : fallback;
                shot.transform.position = Vector3.Lerp(start, end, Mathf.Clamp01((frame - 2) / 5f));
                yield return delay;
            }
            if (fallback != null)
                Destroy(fallback);
            Destroy(shot.gameObject);
            bossHearts--;
            if (bossHearts > 0)
            {
                target.color = new Color(1f, .34f, .42f);
                yield return new WaitForSeconds(.08f);
                target.color = Color.white;
            }
            miraOrbInFlight = false;
        }

        private void PlayCombatSound(AudioClip clip, float volume)
        {
            if (clip != null && PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                combatAudio.PlayOneShot(clip, volume);
        }

        private static Sprite[] LoadOrbFrames(string path)
        {
            Texture2D sheet = Resources.Load<Texture2D>(path);
            if (sheet == null)
                return null;

            Sprite[] frames = new Sprite[8];
            int width = sheet.width / 4;
            int height = sheet.height / 2;
            for (int i = 0; i < frames.Length; i++)
                frames[i] = MakeSprite(sheet,
                    new Rect(i % 4 * width, (1 - i / 4) * height, width, height), width / .85f);
            return frames;
        }

        private static Sprite MakeEffectSprite(Texture2D texture, float width)
        {
            return MakeSprite(texture, new Rect(0, 0, texture.width, texture.height), texture.width / width);
        }

        private static Sprite[] ReadDistortionFrames(Texture2D texture, int columns, int rows, int count, float pixelsPerUnit)
        {
            Sprite[] frames = new Sprite[count];
            float width = (float)texture.width / columns;
            float height = (float)texture.height / rows;
            for (int i = 0; i < count; i++)
            {
                Rect rect = new Rect(i % columns * width, (rows - 1 - i / columns) * height, width, height);
                frames[i] = MakeSprite(texture, rect, height / (336f / pixelsPerUnit), new Vector2(.5f, 91f / 336f));
            }
            return frames;
        }

        internal static void FitDistortionCollider(SpriteRenderer distortion)
        {
            if (!distortion.TryGetComponent(out BoxCollider2D box))
                box = distortion.gameObject.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.offset = new Vector2(-3f / 55f, 75f / 55f);
            box.size = new Vector2(81f / 55f, 150f / 55f);
        }

        private bool FindMira()
        {
            if (mira == null)
            {
                foreach (MiraHealth candidate in FindObjectsOfType<MiraHealth>())
                {
                    if (candidate.gameObject.scene != gameObject.scene ||
                        !candidate.TryGetComponent(out BedroomPreviewMovement movement))
                        continue;
                    mira = candidate;
                    streetMovement = movement;
                    if (movement.StreetArtwork != null)
                        miraHitBox = AddArtworkHitBox(movement.StreetArtwork);
                    GameplayHudPanels panels = AccidentStreetAudio.GetSharedHud(gameObject.scene);
                    sharedPause = panels != null ? panels.GetComponent<GameplayHudPause>() : null;
                    if (sharedPause != null)
                        foreach (Transform panel in panels.GetComponentsInChildren<Transform>(true))
                        {
                            if (panel.name == "Game Over Overlay")
                                gameOverOverlay = panel.gameObject;
                            else if (panel.name == "Pause Overlay")
                                pauseOverlay = panel.gameObject;
                        }
                    streetMovement.UseSharedHud(panels);
                    GetComponent<AccidentStreetAudio>().UseHudMusic();
                    MiraHearts hearts = panels != null ? panels.GetComponentInChildren<MiraHearts>(true) : null;
                    showStreetHearts = hearts == null;
                    miraHeartsRect = hearts != null ? hearts.GetComponent<RectTransform>() : null;
                    if (panels != null)
                        foreach (RectTransform rect in panels.GetComponentsInChildren<RectTransform>(true))
                            if (rect.name == "Top Right Icons")
                            {
                                hudIconsRect = rect;
                                break;
                            }
                    if (hearts != null && hearts.isActiveAndEnabled)
                    {
                        hearts.enabled = false;
                        hearts.enabled = true;
                    }
                    mira.HeartsChanged += ShowGameOver;
                    ShowGameOver(mira.Hearts);
                    break;
                }
            }

            return streetMovement != null;
        }

        private void ShowGameOver(int hearts)
        {
            if (hearts != 0 || gameOverOverlay == null || gameOverOverlay.activeSelf)
                return;

            if (Time.timeScale > 0f)
                sharedPause.TogglePause();
            if (pauseOverlay != null)
                pauseOverlay.SetActive(false);
            gameOverOverlay.SetActive(true);
        }

        private void OnDestroy()
        {
            if (mira != null)
                mira.HeartsChanged -= ShowGameOver;
        }

        private void OnGUI()
        {
            DrawStreetHint();
            DrawBossHearts();
            if (showStreetHearts && mira != null)
            {
                if (heartsArt != null)
                    GUI.DrawTextureWithTexCoords(new Rect(14f, 14f, 144f, 45f), heartsArt,
                        MiraHearts.GetArtworkRect(mira.Hearts));
            }
            if (gameOverOverlay == null && mira != null && mira.Hearts == 0 &&
                GUI.Button(new Rect(14f, 65f, 110f, 30f), "Retry"))
                {
                    string path = gameObject.scene.path;
                    if (Application.CanStreamedLevelBeLoaded(path))
                        UnityEngine.SceneManagement.SceneManager.LoadScene(path);
#if UNITY_EDITOR
                    else
                        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path,
                            new UnityEngine.SceneManagement.LoadSceneParameters(
                                UnityEngine.SceneManagement.LoadSceneMode.Single));
#endif
                }
        }

        private IEnumerator RunRat(int number)
        {
            Vector3 exit = new Vector3(manholeX - .15f, roadHeight, 0f);
            SpriteRenderer rat = MakeRenderer("Street Rat " + number, exit, 13);
            BoxCollider2D ratHitBox = AddArtworkHitBox(rat);
            rat.flipX = true;
            bool hitPlayer = false;
            float age = 0f;
            float runTime = (manholeX - triggerX + 12f) / RatSpeed;
            const float climbTime = .22f;
            Vector3 position = exit;

            while (age < climbTime + runTime)
            {
                float climb = Mathf.Clamp01(age / climbTime);
                if (mira == null)
                    break;

                position.x = exit.x - Mathf.Max(0f, age - climbTime) * RatSpeed;
                position.y = exit.y + Mathf.Lerp(-.32f, 0f, climb);
                rat.transform.position = position;
                rat.sprite = runFrames[(int)(age * 7f) % runFrames.Length];
                if (!hitPlayer && mira.Hearts > 0 && climb >= 1f &&
                    streetMovement.HeightAboveStreet < RatJumpClearance &&
                    Time.time >= nextHit && RatTouchesMira(rat, ratHitBox))
                {
                    mira.TakeDamage(1);
                    streetMovement.ShowStreetHit();
                    hitPlayer = true;
                    nextHit = Time.time + 1.1f;
                }
                yield return null;
                age += Time.deltaTime;
            }

            Destroy(rat.gameObject);
        }

        private void DrawStreetHint()
        {
            if (hintLayout != null && hintLayout.owlButton != null)
                return;
            if (mira == null || mira.Hearts == 0 || streetMovement.IsHudOpen)
                return;

            StreetItemPlacement items = GetComponent<StreetItemPlacement>();
            string message =
                items != null && items.PlacementHint != null ? items.PlacementHint : bossMessage;
            if (string.IsNullOrEmpty(message))
                message = "Approach a blue mark to place an item.";
            if (hintOwl == null)
                return;

            float unit = Screen.height * .01f;
            float owlSize = unit * (hintLayout != null ? hintLayout.owlSize : 15f);
            float height = unit * (hintLayout != null ? hintLayout.paperHeight : 15f);
            float right = unit * (hintLayout != null ? hintLayout.rightMargin : 3.5f);
            float bottom = unit * (hintLayout != null ? hintLayout.bottomMargin : 7f);
            Rect icon = new Rect(Screen.width - owlSize - right, Screen.height - owlSize - bottom, owlSize, owlSize);
            float width = Mathf.Clamp(unit * (hintLayout != null ? hintLayout.paperWidth : 53f), 1f,
                Mathf.Max(1f, icon.xMin));
            Rect box = new Rect(icon.xMin - width + owlSize * .05f, icon.center.y - height * .5f, width, height);
            GUI.DrawTexture(icon, hintOwl, ScaleMode.ScaleToFit);
            if (GUI.Button(icon, GUIContent.none, GUIStyle.none))
                ToggleStreetHint();
            if (!streetHintOpen)
                return;

            if (hintBox != null)
                GUI.DrawTexture(box, hintBox, ScaleMode.StretchToFill);
            else
                GUI.Box(box, GUIContent.none);
            GUI.DrawTexture(icon, hintOwl, ScaleMode.ScaleToFit);
            Texture2D tool = null;
            if (tool == null && message.StartsWith("Press E ") && hintInteractKey != null)
            {
                tool = hintInteractKey;
                message = "Press " + message.Substring("Press E ".Length);
            }
            float padding = height * .16f;
            if (tool != null)
            {
                GUI.DrawTexture(new Rect(box.x + padding, box.y + height * .22f, height * .6f, height * .56f),
                    tool, ScaleMode.ScaleToFit);
            }
            float textLeft = padding + (tool != null ? height * .66f : 0f);
            GUIStyle textStyle = new GUIStyle(GUI.skin.label)
            {
                font = hintFont,
                fontStyle = FontStyle.Bold,
                fontSize = Mathf.Max(8, Mathf.RoundToInt((hintLayout != null ? hintLayout.fontSize : 47) * Screen.height / 1080f)),
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter
            };
            textStyle.normal.textColor = hintBox != null ? new Color(.22f, .12f, .07f) : Color.white;
            Rect textArea = new Rect(box.x + textLeft, box.y, box.width - textLeft - padding, box.height);
            GUIContent text = new GUIContent(message);
            while (textStyle.fontSize > 8 && textStyle.CalcHeight(text, textArea.width) > box.height * .78f)
                textStyle.fontSize--;
            GUI.Label(textArea, text, textStyle);
        }

        private void ToggleStreetHint()
        {
            streetHintOpen = !streetHintOpen;
            AudioClip sound = streetHintOpen ? hintOpenSound : hintCloseSound;
            if (sound != null && PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                hintAudio.PlayOneShot(sound);
        }

        private void LateUpdate()
        {
            if (hintLayout == null || hintLayout.owlButton == null || hintLayout.paper == null ||
                hintLayout.hintText == null || hintLayout.toolImage == null)
                return;

            bool visible = mira != null && mira.Hearts > 0 && !streetMovement.IsHudOpen && Time.timeScale > 0f;
            hintLayout.owlButton.gameObject.SetActive(visible);
            hintLayout.paper.gameObject.SetActive(visible && streetHintOpen);
            if (!visible || !streetHintOpen)
                return;

            StreetItemPlacement items = GetComponent<StreetItemPlacement>();
            string message =  items?.PlacementHint ?? bossMessage;
            if (string.IsNullOrEmpty(message))
                message = "Press E to place an item";
            Texture2D tool = null;
            if (tool == null && message != null && message.StartsWith("Press E "))
            {
                tool = hintInteractKey;
                message = "Press " + message.Substring("Press E ".Length);
            }
            hintLayout.toolImage.texture = tool;
            hintLayout.toolImage.enabled = tool != null;
            RectTransform paper = hintLayout.paper.rectTransform;
            RectTransform owl = (RectTransform)hintLayout.owlButton.transform;
            RectTransform text = hintLayout.hintText.rectTransform;
            float owlLeft = paper.InverseTransformPoint(owl.TransformPoint(owl.rect.min)).x;
            Vector2 inset = text.offsetMax;
            inset.x = Mathf.Min(inset.x, owlLeft - paper.rect.xMax - 12f);
            text.offsetMax = inset;
            hintLayout.hintText.text = message;
        }

        private void DrawBossHearts()
        {
            if (!arenaStarted || bossHeartsArt == null || mira == null ||
                mira.Hearts == 0 || streetMovement.IsHudOpen)
                return;

            Rect row = miraHeartsRect != null ? ScreenRect(miraHeartsRect) : new Rect(14f, 14f, 144f, 45f);
            float right = hudIconsRect != null ? ScreenRect(hudIconsRect).xMin : Screen.width - 14f;
            row.x = right - row.width - 8f;
            GUI.DrawTextureWithTexCoords(row, bossHeartsArt, MiraHearts.GetArtworkRect(bossHearts));
        }

        private static Rect ScreenRect(RectTransform rect)
        {
            Vector3[] corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return new Rect(corners[0].x, Screen.height - corners[1].y,
                corners[2].x - corners[0].x, corners[1].y - corners[0].y);
        }

        private static BoxCollider2D AddArtworkHitBox(SpriteRenderer artwork)
        {
            GameObject hitBoxObject = new GameObject("Artwork Hit Box", typeof(BoxCollider2D));
            hitBoxObject.transform.SetParent(artwork.transform, false);
            BoxCollider2D hitBox = hitBoxObject.GetComponent<BoxCollider2D>();
            hitBox.isTrigger = true;
            return hitBox;
        }

        private bool RatTouchesMira(SpriteRenderer rat, BoxCollider2D ratHitBox)
        {
            if (miraHitBox == null || streetMovement.StreetArtwork.sprite == null)
                return false;

            FitArtworkHitBox(streetMovement.StreetArtwork, miraHitBox, new Vector2(.58f, .88f));
            FitArtworkHitBox(rat, ratHitBox, new Vector2(.72f, .74f));
            Bounds playerBody = ArtworkHitBounds(miraHitBox);
            Bounds ratBody = ArtworkHitBounds(ratHitBox);
            return ratBody.min.x < playerBody.max.x && ratBody.max.x > playerBody.min.x &&
                ratBody.min.y < playerBody.max.y && ratBody.max.y > playerBody.min.y;
        }

        private static void FitArtworkHitBox(SpriteRenderer artwork, BoxCollider2D hitBox, Vector2 fit)
        {
            Bounds frame = artwork.sprite.bounds;
            hitBox.size = Vector2.Scale(frame.size, fit);
            hitBox.offset = new Vector2(artwork.flipX ? -frame.center.x : frame.center.x, frame.center.y);
        }

        private static Bounds ArtworkHitBounds(BoxCollider2D hitBox)
        {
            Transform shape = hitBox.transform;
            Vector2 scale = new Vector2(Mathf.Abs(shape.lossyScale.x), Mathf.Abs(shape.lossyScale.y));
            return new Bounds(shape.TransformPoint(hitBox.offset), Vector2.Scale(hitBox.size, scale));
        }

        private SpriteRenderer MakeRenderer(string objectName, Vector3 position, int order)
        {
            GameObject item = new GameObject(objectName);
            item.transform.SetParent(transform, false);
            item.transform.position = position;
            SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = order;
            return renderer;
        }

        private static Sprite MakeSprite(Texture2D texture, Rect rect, float pixelsPerUnit,
            Vector2? pivot = null)
        {
            return Sprite.Create(texture, rect, pivot ?? new Vector2(.5f, .5f), pixelsPerUnit,
                0, SpriteMeshType.FullRect);
        }
    }
}
