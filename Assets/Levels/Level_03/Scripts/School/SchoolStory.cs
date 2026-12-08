using System.Collections;
using Distorted.Hints;
using Distorted.SystemUI;
using UnityEngine;

namespace Levels.Level3
{
    // Level 3, Scene 2: The School (GDD 5.1.3).
    // Mira enters crying -> her locker opens -> she takes the last drawing piece
    // (cutscene "The Drawing") -> a classmate says "Oh, you came alone! That never
    // happened!?" -> Mira screams and the Chaser appears -> she escapes through the exit.
    public class SchoolStory : MonoBehaviour
    {
        public enum Stage { Arrival, Lockers, Drawing, Cutscene, Classroom, Talking, Scream, Chase, Escaped }

        [Header("Mira")]
        public Rigidbody2D playerBody;
        public PlayerControl movement;
        public MiraHealth health;
        public SpriteRenderer miraSprite;

        [Header("School")]
        public SchoolLocker locker;
        public DrawingCutscene cutscene;
        public SchoolDialogue dialogue;
        public ChaserEnemy chaser;
        public SpriteRenderer classmate;
        public Transform chaserEntrance;
        public Collider2D lockerGate;
        public SpriteRenderer exitDoor;
        public Sprite exitDoorOpen;
        public SpriteRenderer entranceDoor;
        public Sprite entranceDoorClosed;
        public GameObject entranceNight;
        public SchoolSpot[] spots;
        public GameObject echo;
        [Tooltip("Scene loaded after the escape. Leave empty to return to the main menu.")]
        public string nextScenePath = "";
        public float fallLimit = -9f;

        [Header("Sound")]
        public AudioSource sounds, chaseHeart;
        public AudioClip sob, doorSound, scream, loseHeart, pickup, shotSound, escapeSound, flickerSound;

        [Header("Shared HUD")]
        public DistortedHintHud hintHud;
        public DistortedToolHud tools;
        public InteractionPrompt prompt;
        public Sprite shotArt;

        Stage stage;
        public Stage CurrentStage { get { return stage; } }
        public bool WatchActive { get; private set; }

        Vector2 checkpoint;
        float normalSpeed, immuneUntil;
        string message = "";
        float messageUntil;
        bool toolsBound, ending;
        SchoolSpot nearby;
        Camera sceneCamera;
        AudioClip heartbeat;

        void Start()
        {
            sceneCamera = Camera.main;
            checkpoint = playerBody.position;
            heartbeat = SchoolSounds.Heartbeat();
            if (!sob) sob = SchoolSounds.Breath();
            if (echo) echo.SetActive(false);
            if (chaser) chaser.gameObject.SetActive(false);
            Level3Progress.Apply(tools);
            BindTools();
            StartCoroutine(Arrival());
        }

        void BindTools()
        {
            if (!tools || toolsBound) return;
            toolsBound = true;
            normalSpeed = movement.movespeed;
            tools.watchStarted.AddListener(() => WatchActive = true);
            tools.watchEnded.AddListener(() => WatchActive = false);
            tools.boostStarted.AddListener(() => movement.movespeed = normalSpeed * 1.45f);
            tools.boostEnded.AddListener(() => { if (movement) movement.movespeed = normalSpeed; });
            tools.fire.AddListener(FireHeart);
        }

        IEnumerator Arrival()
        {
            stage = Stage.Arrival;
            Lock(true);
            if (sob) sounds.PlayOneShot(sob, 0.4f);
            Say("Mira stumbles into the abandoned school, still crying.", 3.4f);
            yield return new WaitForSeconds(1.1f);
            // The door swings shut behind her.
            if (doorSound) sounds.PlayOneShot(doorSound, 0.8f);
            if (entranceDoor && entranceDoorClosed) SwapSprite(entranceDoor, entranceDoorClosed);
            if (entranceNight) entranceNight.SetActive(false);
            yield return new WaitForSeconds(0.5f);
            if (sob) sounds.PlayOneShot(sob, 0.35f);
            yield return new WaitForSeconds(1.6f);
            Lock(false);
            stage = Stage.Lockers;
            Say("The hallway is silent. Rows of old lockers line the wall.", 3f);
        }

        void Update()
        {
            if (playerBody.position.y < fallLimit) Hurt("Mira fell through the broken floor.", true);
            if (tools) tools.inputBlocked = stage != Stage.Lockers && stage != Stage.Drawing && stage != Stage.Classroom && stage != Stage.Chase;
            if (Time.time < immuneUntil) miraSprite.enabled = Mathf.Repeat(Time.time, 0.2f) < 0.1f; // Lab 6 flicker
            else if (!miraSprite.enabled) miraSprite.enabled = true;

            nearby = null;
            float closest = float.MaxValue;
            foreach (SchoolSpot spot in spots)
            {
                if (!spot || spot.ActsOnEnter || !spot.InReach()) continue;
                float distance = Vector2.Distance(playerBody.position, spot.transform.position);
                if (distance < closest) { nearby = spot; closest = distance; }
            }
            if (prompt) prompt.Show(nearby && CanAct ? nearby.transform : null, nearby ? nearby.prompt : null);
            if (nearby && CanAct && Input.GetKeyDown(KeyCode.E)) Interact(nearby);
        }

        // A cutscene or a talk is playing (the Skip button is shown).
        public bool InCutscene
        {
            get
            {
                return stage == Stage.Arrival || stage == Stage.Cutscene || stage == Stage.Talking ||
                    stage == Stage.Scream || stage == Stage.Escaped || (dialogue && dialogue.IsOpen);
            }
        }

        bool CanAct
        {
            get { return Time.timeScale > 0f && !movement.inputLocked && (stage == Stage.Drawing || stage == Stage.Lockers || stage == Stage.Classroom || stage == Stage.Chase); }
        }

        // Areas that react as soon as Mira walks in.
        public void Reached(SchoolSpot spot)
        {
            switch (spot.kind)
            {
                case SchoolSpot.Kind.LockerSight:
                    if (stage == Stage.Lockers) StartCoroutine(TheDrawing());
                    break;
                case SchoolSpot.Kind.Gate:
                    if (stage <= Stage.Drawing) Say("Something in Mira's locker is calling her back.", 2.5f);
                    break;
                case SchoolSpot.Kind.Classmate:
                    if (stage == Stage.Classroom) StartCoroutine(Classmate());
                    break;
                case SchoolSpot.Kind.Checkpoint:
                    if (spot.transform.position.x > checkpoint.x)
                        checkpoint = new Vector2(spot.transform.position.x, spot.transform.position.y);
                    break;
                case SchoolSpot.Kind.Exit:
                    if (stage == Stage.Chase) StartCoroutine(Escape());
                    else if (stage < Stage.Chase) Say("The exit door won't move.", 2f);
                    break;
            }
        }

        void Interact(SchoolSpot spot)
        {
            switch (spot.kind)
            {
                case SchoolSpot.Kind.Drawing:
                    if (!locker.IsOpen) break;
                    spot.gameObject.SetActive(false);
                    locker.TakePiece();
                    StartCoroutine(TheDrawing());
                    break;
                case SchoolSpot.Kind.Item:
                    if (tools)
                    {
                        if (spot.label == "School Heart Bullet") tools.ammo = Mathf.Min(2, tools.ammo + 1);
                        if (spot.label == "Paper Airplane") tools.airplanes++;
                    }
                    if (pickup) sounds.PlayOneShot(pickup);
                    spot.gameObject.SetActive(false);
                    Say("Collected   ·   " + spot.label);
                    break;
            }
        }

        IEnumerator TheDrawing()
        {
            stage = Stage.Cutscene;
            Lock(true);
            if (hintHud) hintHud.gameObject.SetActive(false);
            message = "";
            lockerGate.enabled = false; // she runs on past the classroom at the end of the cutscene
            bool finished = false;
            cutscene.Play(() => finished = true);
            while (!finished) yield return null;
            if (hintHud) hintHud.gameObject.SetActive(true);
            checkpoint = new Vector2(playerBody.position.x, checkpoint.y);
            Lock(false);
            stage = Stage.Classroom;
            Say("Drawing piece 3 found. The drawing is complete.", 3.5f);
        }

        IEnumerator Classmate()
        {
            stage = Stage.Talking;
            // NPC rule: the student only speaks once Mira stands in front of the classroom door.
            Lock(true);
            yield return new WaitForSeconds(0.6f);
            bool finished = false;
            dialogue.Begin(new[]
            {
                "???: Oh, you came alone!",
                "???: That never happened!?"
            }, () => finished = true);
            while (!finished) yield return null;
            StartCoroutine(Scream());
        }

        IEnumerator Scream()
        {
            stage = Stage.Scream;
            Lock(true);
            if (scream) sounds.PlayOneShot(scream);
            Say("Mira screams.", 2f);
            CameraFollow follow = sceneCamera.GetComponent<CameraFollow>();
            if (follow) follow.enabled = false;
            Vector3 home = sceneCamera.transform.position;
            for (float t = 0f; t < 1.3f; t += Time.deltaTime)
            {
                float strength = (1.3f - t) * 0.22f;
                sceneCamera.transform.position = home + (Vector3)(Random.insideUnitCircle * strength);
                Color c = classmate.color;
                classmate.color = new Color(c.r, c.g, c.b, Mathf.Clamp01(1f - t / 1.2f) * (Random.value < 0.2f ? 0.3f : 1f));
                yield return null;
            }
            sceneCamera.transform.position = home;
            classmate.gameObject.SetActive(false);
            if (follow) follow.enabled = true;
            if (flickerSound) sounds.PlayOneShot(flickerSound, 0.7f);
            yield return new WaitForSeconds(0.4f);

            chaser.Begin(chaserEntrance.position);
            checkpoint = new Vector2(playerBody.position.x, checkpoint.y);
            chaseHeart.clip = heartbeat;
            chaseHeart.loop = true;
            chaseHeart.Play();
            Lock(false);
            stage = Stage.Chase;
            Say("Something crawls out of the dark behind her. RUN to the exit!   (F: heartgun   Q: pocket watch)", 4.5f);
        }

        IEnumerator Escape()
        {
            if (ending) yield break;
            ending = true;
            stage = Stage.Escaped;
            Lock(true);
            StartCoroutine(chaser.Vanish());
            chaseHeart.Stop();
            if (doorSound) sounds.PlayOneShot(doorSound);
            if (exitDoorOpen) SwapSprite(exitDoor, exitDoorOpen);
            // Mira throws herself through the door.
            Vector3 start = playerBody.position;
            Vector3 through = new Vector3(exitDoor.bounds.center.x + 0.6f, start.y, 0f);
            playerBody.simulated = false;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.7f)
            {
                playerBody.transform.position = Vector3.Lerp(start, through, t);
                Color c = miraSprite.color;
                miraSprite.color = new Color(c.r, c.g, c.b, 1f - t);
                yield return null;
            }
            if (escapeSound) sounds.PlayOneShot(escapeSound);
            Say("She throws herself through the door, leaving the Chaser behind... When she looks up, the school is gone. A run-down old house stands in front of her.", 8f);
            fade = 0f;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 1.5f) { fade = t; yield return null; }
            fade = 1f;
            yield return new WaitForSeconds(5f);
            Level3Progress.LoadScene(nextScenePath);
        }

        float fade;

        public void Shocked(float wireX)
        {
            if (stage == Stage.Escaped) return;
            bool hurt = Time.time >= immuneUntil;
            Hurt("The falling wires shocked Mira.", false);
            if (hurt) playerBody.velocity = new Vector2(Mathf.Sign(playerBody.position.x - wireX) * 5f, 5f);
        }

        public static void SwapSprite(SpriteRenderer target, Sprite next)
        {
            Bounds before = target.bounds;
            target.sprite = next;
            Vector2 after = target.bounds.size;
            Vector3 scale = target.transform.localScale;
            target.transform.localScale = new Vector3(scale.x * before.size.x / after.x, scale.y * before.size.y / after.y, scale.z);
            target.transform.position += new Vector3(before.center.x - target.bounds.center.x, before.min.y - target.bounds.min.y, 0f);
        }

        public void CaughtByChaser(ChaserEnemy enemy)
        {
            if (stage != Stage.Chase) return;
            Hurt("The Chaser caught Mira.", false);
            // Push Mira forward so she can keep running.
            float away = Mathf.Sign(playerBody.position.x - enemy.transform.position.x);
            playerBody.velocity = new Vector2(away * 6f, 5f);
        }

        public void Hurt(string reason, bool backToCheckpoint)
        {
            if (stage == Stage.Escaped) return;
            if (backToCheckpoint)
            {
                playerBody.position = checkpoint;
                playerBody.velocity = Vector2.zero;
                if (chaser && chaser.IsChasing && chaser.transform.position.x > checkpoint.x - 7f)
                    chaser.Reposition(checkpoint.x - 9f);
            }
            if (Time.time < immuneUntil) return;
            immuneUntil = Time.time + 1.5f;
            if (health) health.TakeDamage(1);
            if (loseHeart) sounds.PlayOneShot(loseHeart, 0.8f);
            Say(reason, 2.5f);
        }

        void FireHeart()
        {
            if (!shotArt) return;
            if (shotSound) sounds.PlayOneShot(shotSound, 0.6f);
            float direction = miraSprite.flipX ? -1f : 1f;
            var shot = new GameObject("Heart Shot");
            shot.transform.position = playerBody.transform.position + new Vector3(direction * 0.9f, 0.2f, 0f);
            shot.transform.localScale = Vector3.one * (0.4f / shotArt.bounds.size.x);
            var sprite = shot.AddComponent<SpriteRenderer>();
            sprite.sprite = shotArt;
            sprite.sortingLayerName = "Characters";
            sprite.sortingOrder = 6;
            var body = shot.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.isKinematic = true;
            body.useFullKinematicContacts = true; // so the trigger also meets the kinematic Chaser
            var trigger = shot.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            var heart = shot.AddComponent<HeartShot>();
            heart.direction = direction;
            heart.shooter = playerBody;
        }

        void Lock(bool locked)
        {
            movement.inputLocked = locked;
            if (locked) playerBody.velocity = new Vector2(0f, playerBody.velocity.y);
        }

        void Say(string words, float seconds = 3f)
        {
            message = words;
            messageUntil = Time.time + seconds;
        }

        void OnGUI()
        {
            if (fade > 0f)
            {
                GUI.color = new Color(0f, 0f, 0f, fade);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
            if (cutscene && cutscene.Playing) return;
            float w = Mathf.Min(620, Screen.width - 24);
            if (Time.time < messageUntil && !string.IsNullOrEmpty(message))
            {
                var style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, wordWrap = true, fontSize = 15 };
                float height = style.CalcHeight(new GUIContent(message), w) + 12;
                // Below the HUD's top-right icon row (and the hint owl), which is 88 units of the
                // 1280x720 GamePlayHUD canvas high.
                float top = 100f * Mathf.Sqrt(Screen.width / 1280f * Screen.height / 720f);
                GUI.Box(new Rect((Screen.width - w) / 2, top, w, height), message, style);
            }
            // The interaction prompt image (InteractionPrompt) is used; this text box is only
            // a fallback for a spot that has no prompt picture.
            if (nearby && CanAct && sceneCamera && (!prompt || !nearby.prompt))
            {
                Vector3 point = sceneCamera.WorldToScreenPoint(nearby.transform.position + Vector3.up * 1.6f);
                if (point.z <= 0) return;
                var style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 15 };
                float width = Mathf.Max(150f, style.CalcSize(new GUIContent(nearby.label)).x + 90f);
                GUI.Box(new Rect(Mathf.Clamp(point.x - width / 2, 8, Screen.width - width - 8),
                    Mathf.Clamp(Screen.height - point.y - 34, 8, Screen.height - 40), width, 30), "Press E   ·   " + nearby.label, style);
            }
        }
    }
}
