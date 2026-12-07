using System.Collections;
using Distorted.Hints;
using Distorted.SystemUI;
using UnityEngine;

namespace Levels.Level3
{
    public class PlaygroundStory : MonoBehaviour
    {
        public Rigidbody2D playerBody;
        public PlayerControl movement;
        public Animator rightSwing;
        public GameObject forgotten, echo, mechanism, birthdayClue, repairedBox;
        public Transform plank;
        public SpriteRenderer doors;
        public Sprite openDoor;
        public BoxCollider2D gate;
        public AudioSource sounds;
        public AudioClip creak, laughter, whisper, melody;
        public PlaygroundSpot[] spots;
        public Transform[] weightSlots;

        public enum Stage { Arrival, Intro, Explore, Balance, Mechanism, Repair, Stand, Playing, Clue, Code, Open }
        Stage stage;
        public Stage CurrentStage { get { return stage; } }
        public DistortedHintHud hintHud;
        public DistortedToolHud tools;
        public Sprite shotArt;
        public Texture2D repairPrompt, playPrompt, interactionKey;
        bool watchActive;
        float normalSpeed;
        int weights;
        string message = "";
        float messageUntil;
        [Min(1f)] public float hintSeconds = 9f;
        void LateUpdate()
        {
            if (sceneCamera)
            {
                float size = keypad ? normalCameraSize * 0.88f : normalCameraSize;
                sceneCamera.orthographicSize = Mathf.MoveTowards(sceneCamera.orthographicSize, size, 1.6f * Time.deltaTime);
            }
            if (hintHud && hintHud.IsOpen)
                echo.transform.position = playerBody.transform.position + new Vector3(-1.6f, 1.4f, 0);
        }
        Camera sceneCamera;
        float normalCameraSize;
        bool keypad;
        bool focusBirthday;
        string digits = "";
        string lockMessage;
        Vector3 spawn;
        public float StartX { get; private set; }
        SpriteRenderer spiritSprite;
        float retryAfter;
        PlaygroundSpot nearby;

        void Start()
        {
            echo.transform.localScale *= 1.35f;
            sceneCamera = Camera.main;
            if (sceneCamera) normalCameraSize = sceneCamera.orthographicSize;
            spawn = playerBody.position;
            StartX = spawn.x;
            BindTools();
            spiritSprite = forgotten.GetComponent<SpriteRenderer>();
        }

        bool toolsBound;

        public void BindTools()
        {
            if (!Application.isPlaying || !tools || toolsBound) return;
            toolsBound = true;
            normalSpeed = movement.movespeed;
            tools.watchStarted.AddListener(() => watchActive = true);
            tools.watchEnded.AddListener(() => watchActive = false);
            tools.boostStarted.AddListener(() => movement.movespeed = normalSpeed * 1.45f);
            tools.boostEnded.AddListener(() => { if (movement) movement.movespeed = normalSpeed; });
            tools.fire.AddListener(() => StartCoroutine(FireHeart()));
        }

        void Update()
        {
            if (playerBody.position.y < -12f)
            {
                Retry("Mira missed the landing.");
            }

            if (stage >= Stage.Explore && stage <= Stage.Stand && forgotten.activeSelf)
            {
                float distance = playerBody.position.x - forgotten.transform.position.x;
                if (Mathf.Abs(distance) > 0.12f) spiritSprite.flipX = distance > 0;
                if (!watchActive && Mathf.Abs(distance) > 4f)
                {
                    Vector3 target = forgotten.transform.position;
                    target.x = playerBody.position.x - Mathf.Sign(distance) * 4f;
                    forgotten.transform.position = Vector3.MoveTowards(forgotten.transform.position, target, 4f * Time.deltaTime);
                }
            }

            nearby = null;
            float closest = float.MaxValue;
            foreach (PlaygroundSpot spot in spots)
            {
                if (!spot || !spot.InReach() || spot.kind == PlaygroundSpot.Kind.Arrival) continue;
                float distance = Vector2.Distance(playerBody.position, spot.transform.position);
                if (distance < closest) { nearby = spot; closest = distance; }
            }

            if (tools)
            {
                tools.inputBlocked = keypad || stage < Stage.Explore || stage == Stage.Playing;
            }
            if (keypad)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) CloseLock();
                return;
            }
            if (nearby && stage >= Stage.Explore && stage != Stage.Playing && Input.GetKeyDown(KeyCode.E))
                Interact(nearby);
        }

        public void SetCheckpoint(Vector2 point)
        {
            spawn = point;
        }

        public void Retry(string reason)
        {
            if (Time.time < retryAfter) return;
            retryAfter = Time.time + 0.4f;
            playerBody.position = spawn;
            playerBody.velocity = Vector2.zero;
            Say(reason, 2f);
        }

        public void BeginArrival()
        {
            if (stage == Stage.Arrival) StartCoroutine(Arrival());
        }

        IEnumerator Arrival()
        {
            stage = Stage.Intro;
            rightSwing.enabled = true;
            sounds.PlayOneShot(creak, 0.55f);
            yield return new WaitForSeconds(1.1f);
            sounds.clip = laughter;
            sounds.Play();
            yield return new WaitForSeconds(Mathf.Min(3f, laughter.length));
            sounds.Stop();
            Say("“Don’t leave me.”", 3f);
            sounds.PlayOneShot(whisper);
            yield return new WaitForSeconds(Mathf.Min(2.5f, whisper.length));
            Vector3 appearance = forgotten.transform.position;
            appearance.x = playerBody.position.x + 3.5f;
            forgotten.transform.position = appearance;
            spiritSprite.flipX = playerBody.position.x > forgotten.transform.position.x;
            forgotten.SetActive(true);
            yield return new WaitForSeconds(1.4f);

            stage = Stage.Explore;
        }

        void Interact(PlaygroundSpot spot)
        {
            switch (spot.kind)
            {
                case PlaygroundSpot.Kind.Key:
                    spot.gameObject.SetActive(false);
                    stage = Stage.Balance;
                    Say("Music Box Key collected.");
                    break;
                case PlaygroundSpot.Kind.Weight:
                    if (stage != Stage.Balance) { Say("The winding key is missing."); break; }
                    weights++;
                    spot.gameObject.SetActive(false);
                    Say("Heavy objects collected   " + weights + " / 2");
                    break;
                case PlaygroundSpot.Kind.Seesaw:
                    if (stage >= Stage.Mechanism) { Say("The seesaw is balanced."); break; }
                    if (weights < 2) { Say("The plank is still unbalanced."); break; }
                    foreach (Transform weight in weightSlots) weight.gameObject.SetActive(true);
                    stage = Stage.Mechanism;
                    StartCoroutine(BalancePlank());
                    break;
                case PlaygroundSpot.Kind.Mechanism:
                    spot.gameObject.SetActive(false);
                    stage = Stage.Repair;
                    Say("Music Box Mechanism collected.");
                    break;
                case PlaygroundSpot.Kind.Box:
                    if (stage != Stage.Repair) { Say("The music box is still broken."); break; }
                    spot.gameObject.SetActive(false);
                    stage = Stage.Stand;
                    Say("Mira fits the mechanism and turns the key. The music box is repaired.");
                    break;
                case PlaygroundSpot.Kind.Stand:
                    if (stage == Stage.Stand) StartCoroutine(PlayMelody());
                    else if (stage < Stage.Stand) Say("The stand is empty."); else Say("The music box rests on its stand.");
                    break;
                case PlaygroundSpot.Kind.Clue:
                    stage = stage == Stage.Open ? Stage.Open : Stage.Code;
                    Say("Written in blood   ·   19/09/2016", hintSeconds);
                    break;
                case PlaygroundSpot.Kind.Lock:
                    if (stage == Stage.Open)
                    {
                        // Carry the tools into Scene 2 and walk into the school.
                        Level3Progress.Save(tools);
                        Level3Progress.LoadScene(Level3Progress.SchoolScene);
                        break;
                    }
                    if (stage != Stage.Code) { Say("The school door is locked."); break; }
                    digits = "";
                    lockMessage = "Enter the twins’ birthday";
                    keypad = true;
                    if (hintHud) hintHud.gameObject.SetActive(false);
                    movement.inputLocked = true;
                    playerBody.velocity = new Vector2(0, playerBody.velocity.y);
                    focusBirthday = true;
                    break;
                case PlaygroundSpot.Kind.Item:
                    if (tools)
                    {
                        if (spot.label == "Toy Heartgun") tools.hasHeartgun = true;
                        if (spot.label == "Pocket Watch") tools.hasWatch = true;
                        if (spot.label == "Playground Heart Bullet") tools.ammo = Mathf.Min(2, tools.ammo + 1);
                        if (spot.label == "Paper Airplane") tools.airplanes++;
                    }
                    spot.gameObject.SetActive(false);
                    Say("Collected   ·   " + spot.label);
                    break;
            }
        }

        IEnumerator FireHeart()
        {
            if (!shotArt) yield break;
            float direction = movement.GetComponent<SpriteRenderer>().flipX ? -1f : 1f;
            var shot = new GameObject("Heart Shot");
            shot.transform.position = playerBody.transform.position + Vector3.right * direction;
            shot.transform.localScale = Vector3.one * (0.32f / shotArt.bounds.size.x);
            var sprite = shot.AddComponent<SpriteRenderer>();
            sprite.sprite = shotArt;
            sprite.sortingLayerName = "Characters";
            sprite.sortingOrder = 5;
            Destroy(shot, 0.4f);
            for (float elapsed = 0; elapsed < 0.4f && shot; elapsed += Time.deltaTime)
            {
                shot.transform.position += Vector3.right * (direction * 14f * Time.deltaTime);
                yield return null;
            }
        }

        IEnumerator BalancePlank()
        {
            Quaternion tilted = plank.localRotation;
            for (float t = 0; t < 1f; t += Time.deltaTime)
            {
                plank.localRotation = Quaternion.Lerp(tilted, Quaternion.identity, t);
                yield return null;
            }
            plank.localRotation = Quaternion.identity;
            mechanism.SetActive(true);
            Say("The plank settles. A music box mechanism slips out.");
        }

        IEnumerator PlayMelody()
        {
            stage = Stage.Playing;

            repairedBox.SetActive(true);
            sounds.PlayOneShot(melody);
            Say("Mira winds the box. A familiar melody drifts across the playground.", melody.length);
            Vector3 edge = playerBody.transform.position + new Vector3(-4, 0.1f, 0);
            Vector3 start = forgotten.transform.position;
            for (float elapsed = 0; elapsed < melody.length; elapsed += Time.deltaTime)
            {
                forgotten.transform.position = Vector3.Lerp(start, edge, elapsed / melody.length);
                yield return null;
            }
            // The spirit follows Mira to the stand as the melody plays.
            forgotten.transform.position = edge;
            spiritSprite.flipX = false;
            Animator animator = forgotten.GetComponent<Animator>();
            animator.Play("TheForgottenWithdraw");
            SpriteRenderer spirit = forgotten.GetComponent<SpriteRenderer>();
            for (float t = 0; t < 1f; t += Time.deltaTime / 2f)
            {
                forgotten.transform.Translate(Vector3.left * Time.deltaTime);
                spirit.color = new Color(1, 1, 1, 1 - t);
                yield return null;
            }
            forgotten.SetActive(false);
            birthdayClue.SetActive(true);
            stage = Stage.Clue;

            Say("The Forgotten retreats.");
        }

        void Say(string words, float seconds = 3f)
        {
            message = words;
            messageUntil = Time.time + seconds;
        }

        void CloseLock()
        {
            keypad = false;
            if (hintHud) hintHud.gameObject.SetActive(true);
            movement.inputLocked = false;

        }

        void SubmitCode()
        {
            if (digits != "19/09/2016")
            {
                lockMessage = "The lock stays shut. Try again.";
                focusBirthday = true;
                digits = "";
                return;
            }
            stage = Stage.Open;
            gate.enabled = false;
            Vector2 size = doors.bounds.size;
            doors.sprite = openDoor;
            Vector2 next = doors.bounds.size;
            Vector3 scale = doors.transform.localScale;
            doors.transform.localScale = new Vector3(scale.x * size.x / next.x, scale.y * size.y / next.y, scale.z);
            CloseLock();
            Say("The lock clicks. The school entrance is open.", 6f);
        }

        void OnGUI()
        {
            if (keypad)
            {
                Event key = Event.current;
                bool submit = key.type == EventType.KeyDown &&
                    (key.keyCode == KeyCode.Return || key.keyCode == KeyCode.KeypadEnter);
                if (submit) key.Use();
                GUILayout.BeginArea(new Rect((Screen.width - 300) / 2f, (Screen.height - 150) / 2f, 300, 150), GUI.skin.box);
                GUILayout.Label(lockMessage);
                GUILayout.Label("Day / Month / Year");
                GUI.SetNextControlName("Birthday");
                digits = GUILayout.TextField(digits, 10);
                if (focusBirthday && Event.current.type == EventType.Repaint)
                {
                    GUI.FocusControl("Birthday");
                    focusBirthday = false;
                }
                bool unlock = GUILayout.Button("Unlock");
                bool back = GUILayout.Button("Back");
                GUILayout.EndArea();
                if (submit || unlock) SubmitCode();
                else if (back) CloseLock();
                return;
            }
            float w = Mathf.Min(580, Screen.width - 24);
            float captionY = 16f;
            if (Time.time < messageUntil)
                            {
                GUIStyle style = new GUIStyle(GUI.skin.box);
                style.alignment = TextAnchor.MiddleCenter;
                style.wordWrap = true;
                style.fontSize = 15;
                float height = style.CalcHeight(new GUIContent(message), w) + 12;
                GUI.Box(new Rect((Screen.width - w) / 2, captionY, w, height), message, style);
            }
            if (nearby && nearby.InReach() && stage >= Stage.Explore &&
                stage != Stage.Playing && Time.timeScale > 0f)
                DrawInteractionPrompt();
        }

        void DrawInteractionPrompt()
        {
            if (!sceneCamera) return;
            Vector3 point = sceneCamera.WorldToScreenPoint(nearby.transform.position + Vector3.up * 1.45f);
            if (point.z <= 0 || point.x < 0 || point.x > Screen.width || point.y < 0 || point.y > Screen.height) return;

            Texture2D art = null;
            if (nearby.kind == PlaygroundSpot.Kind.Box && stage == Stage.Repair) art = repairPrompt;
            if (nearby.kind == PlaygroundSpot.Kind.Stand && stage == Stage.Stand) art = playPrompt;
            float height = Mathf.Clamp(Screen.height * 0.075f, 32f, 58f);
            float width = art ? height * art.width / art.height : Mathf.Max(130f, nearby.label.Length * 7f + 50f);
            width = Mathf.Min(width, Screen.width - 16f);
            var rect = new Rect(Mathf.Clamp(point.x - width * 0.5f, 8f, Screen.width - width - 8f),
                Mathf.Clamp(Screen.height - point.y - height, 8f, Screen.height - height - 8f), width, height);
            if (art)
            {
                GUI.DrawTexture(rect, art, ScaleMode.ScaleToFit);
                return;
            }
            if (!interactionKey)
            {
                GUI.Box(rect, "E   " + nearby.label);
                return;
            }
            var key = new Rect(rect.x, rect.y + rect.height * 0.12f, 34f, rect.height * 0.76f);
            GUI.DrawTexture(key, interactionKey, ScaleMode.ScaleToFit);
            GUI.Box(new Rect(rect.x + key.width, rect.y + rect.height * 0.15f,
                rect.width - key.width, rect.height * 0.7f), nearby.label);
        }
    }
}
