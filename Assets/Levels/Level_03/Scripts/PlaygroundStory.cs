using System.Collections;
using Distorted.Hints;
using Distorted.SystemUI;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level3
{
    // The Level Manager of the playground (Lab 5). It keeps the current checkpoint and
    // sends Mira back to it, remembers what she has picked up (Lab 7), and runs the
    // story of GDD 5.1.3 Scene 1:
    //   swings start moving and one slows down -> children laugh -> "Don't leave me" ->
    //   the Forgotten appears -> the Echo: "Escape to the school... BUT memorize the number" ->
    //   find the music box, its key and its mechanism (under the seesaw) -> play it on its
    //   stand so the Forgotten retreats -> enter the code written in blood -> into the school.
    public class PlaygroundStory : MonoBehaviour
    {
        public enum Goal { Arrive, FindKey, BalanceSeesaw, PlayMusicBox, EnterCode, EnterSchool }

        [Header("Mira")]
        public Rigidbody2D playerBody;
        public PlayerControl movement;
        public PlayerStats stats;
        public GameObject CurrentCheckpoint;

        [Header("Characters")]
        public ForgottenEnemy forgotten;
        public GameObject echo;
        public SchoolDialogue dialogue;

        [Header("Playground")]
        public PlaygroundObstacle leftSwing;
        public PlaygroundObstacle rightSwing;
        public Transform seesawPlank;
        public GameObject[] placedWeights;
        public GameObject mechanism;
        public GameObject repairedBox;
        public SpriteRenderer doors;
        public Sprite openDoor;
        public Collider2D lockedDoor;
        public CodeLock codeLock;

        [Header("Shared HUD")]
        public DistortedToolHud tools;
        public DistortedHintHud hintHud;

        [Header("E prompts")]
        public InteractionPrompt prompt;
        public Sprite placePrompt, repairPrompt, playPrompt, codePrompt;

        [Header("Screen")]
        public GameObject captionBox;
        public Text caption;
        public Image fade;

        [Header("Sounds")]
        public AudioSource sounds;
        public AudioSource music;
        public AudioClip creak, laughter, whisper, melody, pickup, doorSound;

        // What Mira has found so far (Lab 7 item pickup).
        [HideInInspector] public bool hasKey, hasBox, hasMechanism, boxRepaired, melodyPlayed, doorOpen;
        [HideInInspector] public int weightsCarried, weightsPlaced;
        [HideInInspector] public bool inMud;

        bool introStarted, introDone, entering;
        float normalSpeed, captionUntil;
        PlaygroundSpot[] spots;
        PlaygroundSpot nearby;

        public Goal CurrentGoal
        {
            get
            {
                if (!introDone) return Goal.Arrive;
                if (!hasKey) return Goal.FindKey;
                if (!hasMechanism) return Goal.BalanceSeesaw;
                if (!melodyPlayed) return Goal.PlayMusicBox;
                if (!doorOpen) return Goal.EnterCode;
                return Goal.EnterSchool;
            }
        }

        // True while a conversation, the code lock or a story moment has Mira's controls.
        public bool Busy
        {
            get { return entering || (introStarted && !introDone) || dialogue.IsOpen || codeLock.IsOpen || Time.timeScale == 0f; }
        }

        // A cutscene or a talk is playing (the Skip button is shown): the arrival or a dialogue.
        public bool InCutscene
        {
            get { return (introStarted && !introDone) || dialogue.IsOpen; }
        }

        void Start()
        {
            normalSpeed = movement.movespeed;
            spots = GetComponentsInChildren<PlaygroundSpot>(true);
            captionBox.SetActive(false);
            fade.color = new Color(0f, 0f, 0f, 0f);
            Level3Progress.carried = false;

            // The pocket watch (Q) holds the Forgotten still for 3 seconds.
            tools.readToolKeys = false;
            tools.watchStarted.AddListener(() => forgotten.frozen = true);
            tools.watchEnded.AddListener(() => forgotten.frozen = false);
        }

        void Update()
        {
            if (entering) return;

            // Mud and the Forgotten's aura slow Mira down.
            float speed = normalSpeed;
            if (inMud) speed *= 0.45f;
            if (forgotten.SlowsMira()) speed *= 0.55f;
            movement.movespeed = speed;

            if (playerBody.position.y < -14f) RespawnPlayer();
            if (captionBox.activeSelf && Time.time > captionUntil) captionBox.SetActive(false);

            tools.inputBlocked = Busy || !introDone;
            if (Busy)
            {
                prompt.Hide();
                return;
            }

            // Once the doors are open, standing in the doorway takes Mira inside.
            if (doorOpen)
                foreach (PlaygroundSpot spot in spots)
                    if (spot.kind == PlaygroundSpot.Kind.SchoolDoor && spot.InReach()) { StartCoroutine(EnterSchool()); return; }

            if (Input.GetKeyDown(KeyCode.Q)) tools.UseWatch();
            if (Input.GetKeyDown(KeyCode.F) && tools.hasHeartgun)
                Say("Mira: \"Not now... I should save the heart bullets for whatever is waiting inside.\"", 3f);

            // The closest place where E does something.
            nearby = null;
            float closest = float.MaxValue;
            foreach (PlaygroundSpot spot in spots)
            {
                if (!spot.PressE || !spot.InReach()) continue;
                float distance = Mathf.Abs(spot.transform.position.x - playerBody.position.x);
                if (distance < closest) { closest = distance; nearby = spot; }
            }
            prompt.Show(nearby ? nearby.transform : null, nearby ? PromptFor(nearby) : null);
            if (nearby && Input.GetKeyDown(KeyCode.E)) Use(nearby);
        }

        void LateUpdate()
        {
            // The Echo stays beside Mira while the Watcher's hint is open.
            if (hintHud && hintHud.IsOpen && echo)
                echo.transform.position = playerBody.transform.position + new Vector3(-1.4f, 1.6f, 0f);
        }

        // ---------- Checkpoints and damage (Lab 5 and Lab 6) ----------

        public void RespawnPlayer()
        {
            playerBody.velocity = Vector2.zero;
            playerBody.position = CurrentCheckpoint.transform.position;
            inMud = false;
            forgotten.ResetBehind(CurrentCheckpoint.transform.position.x);
        }

        public void Hurt(string message, bool backToCheckpoint)
        {
            if (entering) return;
            stats.TakeDamage(1);
            if (backToCheckpoint) RespawnPlayer();
            Say(message, 2.5f);
        }

        public void PushAway(float fromX)
        {
            float side = playerBody.position.x < fromX ? -1f : 1f;
            playerBody.velocity = new Vector2(side * 7f, 5f);
        }

        // ---------- Places Mira walks into ----------

        public void Reached(PlaygroundSpot spot)
        {
            switch (spot.kind)
            {
                case PlaygroundSpot.Kind.Swings:
                    if (!introStarted) StartCoroutine(Arrival());
                    break;
                case PlaygroundSpot.Kind.BranchDrop:
                    if (spot.branch) spot.branch.Drop();
                    break;
                case PlaygroundSpot.Kind.Clue:
                    Say("Written in blood on the wall:   19 / 09 / 2016", 6f);
                    break;
                case PlaygroundSpot.Kind.SchoolDoor:
                    if (doorOpen) StartCoroutine(EnterSchool());
                    break;
            }
        }

        // ---------- E interactions ----------

        // The prompt shown above a place, only while pressing E there does something.
        Sprite PromptFor(PlaygroundSpot spot)
        {
            switch (spot.kind)
            {
                case PlaygroundSpot.Kind.Seesaw:
                    return weightsPlaced < placedWeights.Length ? placePrompt : null;
                case PlaygroundSpot.Kind.Stand:
                    if (melodyPlayed) return null;
                    if (boxRepaired) return playPrompt;
                    return HasAllParts ? repairPrompt : null;
                case PlaygroundSpot.Kind.Lock:
                    return doorOpen ? null : codePrompt;
            }
            return null;
        }

        bool HasAllParts { get { return hasBox && hasKey && hasMechanism; } }

        void Use(PlaygroundSpot spot)
        {
            switch (spot.kind)
            {
                case PlaygroundSpot.Kind.Seesaw: UseSeesaw(); break;
                case PlaygroundSpot.Kind.Stand: UseStand(); break;
                case PlaygroundSpot.Kind.Lock: UseLock(); break;
            }
        }

        void UseSeesaw()
        {
            if (weightsPlaced >= placedWeights.Length) { Say("The seesaw is balanced now."); return; }
            if (weightsCarried == 0)
            {
                Say("One side of the seesaw is stuck down, the other is up in the air. Something heavy could balance it.", 4f);
                return;
            }
            weightsCarried--;
            placedWeights[weightsPlaced].SetActive(true);
            weightsPlaced++;
            float angle = 14f * (1f - (float)weightsPlaced / placedWeights.Length);
            StartCoroutine(TiltPlank(angle));
            if (weightsPlaced < placedWeights.Length) Say("Mira puts the heavy object on the raised side. It dips a little.", 3f);
        }

        IEnumerator TiltPlank(float angle)
        {
            Quaternion from = seesawPlank.localRotation;
            Quaternion to = Quaternion.Euler(0f, 0f, angle);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
            {
                seesawPlank.localRotation = Quaternion.Lerp(from, to, t);
                yield return null;
            }
            seesawPlank.localRotation = to;
            if (weightsPlaced == placedWeights.Length)
            {
                mechanism.SetActive(true);
                if (creak) sounds.PlayOneShot(creak, 0.4f);
                Say("The seesaw settles level... and something falls out from under it.", 4f);
            }
        }

        void UseStand()
        {
            if (melodyPlayed) { Say("The music box rests on its stand."); return; }
            if (!hasBox) { Say("An empty wooden stand. Something small belongs here."); return; }
            if (!HasAllParts) { Say("The music box is still broken. It needs its winding key and its mechanism.", 3.5f); return; }
            if (!boxRepaired)
            {
                boxRepaired = true;
                repairedBox.SetActive(true);
                if (pickup) sounds.PlayOneShot(pickup, 0.7f);
                Say("Mira fits the mechanism inside and turns the key. The music box is repaired!", 4f);
                return;
            }
            StartCoroutine(PlayMelody());
        }

        void UseLock()
        {
            if (doorOpen) return;
            if (!melodyPlayed)
            {
                Say("Mira: \"I can't think with it whispering behind me... the music box. Maybe its melody will stop it.\"", 4.5f);
                return;
            }
            codeLock.Open();
        }

        // ---------- Pickups (Lab 7) ----------

        public void Collect(PlaygroundPickup.Kind kind)
        {
            if (pickup) sounds.PlayOneShot(pickup, 0.7f);
            switch (kind)
            {
                case PlaygroundPickup.Kind.MusicBoxKey:
                    hasKey = true;
                    Say("Music Box Key found.");
                    break;
                case PlaygroundPickup.Kind.BrokenMusicBox:
                    hasBox = true;
                    if (hasKey && hasMechanism) Say("A broken music box. Mira has both missing parts!", 3f);
                    else if (hasKey) Say("A broken music box. Mira has its key, but its mechanism is missing.", 4f);
                    else if (hasMechanism) Say("A broken music box. Mira has its mechanism, but its winding key is missing.", 4f);
                    else Say("A broken music box. Its winding key and its mechanism are missing.", 4f);
                    break;
                case PlaygroundPickup.Kind.Mechanism:
                    hasMechanism = true;
                    Say("Music Box Mechanism found.");
                    break;
                case PlaygroundPickup.Kind.HeavyObject:
                    weightsCarried++;
                    Say("Heavy sparkly object   (" + (weightsCarried + weightsPlaced) + " / " + placedWeights.Length + ")");
                    break;
                case PlaygroundPickup.Kind.Heartgun:
                    tools.hasHeartgun = true;
                    Say("Toy Heartgun. It only works with heart bullets.", 3.5f);
                    break;
                case PlaygroundPickup.Kind.HeartBullet:
                    tools.ammo = Mathf.Min(2, tools.ammo + 1);
                    Say("Heart bullet. Only two exist in this place.", 3.5f);
                    break;
                case PlaygroundPickup.Kind.PocketWatch:
                    tools.hasWatch = true;
                    Say("Pocket watch. Press Q to stop time for 3 seconds.", 4f);
                    break;
            }
            if (HasAllParts && !boxRepaired)
                Say("Mira has every missing part. She can repair the music box at its wooden stand.", 5f);
        }

        // ---------- Story moments ----------

        IEnumerator Arrival()
        {
            introStarted = true;
            movement.inputLocked = true;
            playerBody.velocity = new Vector2(0f, playerBody.velocity.y);

            leftSwing.StartSwinging();
            rightSwing.StartSwinging();
            sounds.PlayOneShot(creak, 0.8f);
            Say("The two swings start moving side by side...", 3f);
            yield return new WaitForSeconds(2.2f);
            rightSwing.SlowDown();
            Say("...then one of them slows down.", 2.5f);
            yield return new WaitForSeconds(1.8f);
            sounds.PlayOneShot(laughter, 0.8f);
            Say("Two children are laughing somewhere in the dark.", 3f);
            yield return new WaitForSeconds(3f);
            sounds.PlayOneShot(whisper, 1f);
            Say("\"Don't leave me...\"", 3f);
            yield return new WaitForSeconds(1.5f);
            forgotten.Appear(playerBody.position.x - 7f);
            yield return new WaitForSeconds(1.5f);

            // The Echo passes by with its warning (Lab 9 NPC dialogue).
            echo.SetActive(true);
            Vector3 from = playerBody.transform.position + new Vector3(8f, 2.5f, 0f);
            Vector3 to = playerBody.transform.position + new Vector3(2f, 1.6f, 0f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 1.2f)
            {
                echo.transform.position = Vector3.Lerp(from, to, t);
                yield return null;
            }
            bool talked = false;
            dialogue.Begin(new[]
            {
                "Mira: Who's there?!",
                "The Echo: Escape to the school...",
                "The Echo: BUT... memorize the number.",
            }, () => talked = true);
            while (!talked) yield return null;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 1.2f)
            {
                echo.transform.position = Vector3.Lerp(to, to + new Vector3(9f, 3f, 0f), t);
                yield return null;
            }
            echo.SetActive(false);

            movement.inputLocked = false;
            introDone = true;
            Say("Run right, towards the school.", 3f);
        }

        IEnumerator PlayMelody()
        {
            melodyPlayed = true;
            if (music) music.volume *= 0.3f;
            sounds.PlayOneShot(melody, 1f);
            Say("Mira winds the music box. A familiar melody drifts across the playground...", 5f);
            yield return new WaitForSeconds(1.5f);
            forgotten.Retreat();
            yield return new WaitForSeconds(3.5f);
            Say("The Forgotten covers its ears and fades away. Now, the school.", 4f);
        }

        public void CodeAccepted()
        {
            doorOpen = true;
            lockedDoor.enabled = false;
            SchoolStory.SwapSprite(doors, openDoor);
            sounds.PlayOneShot(doorSound, 0.8f);
            dialogue.Begin(new[]
            {
                "Mira: That! That date!",
                "Mira: ...Why do I know it?",
            }, () => Say("The lock clicks and the school doors swing open.", 3f));
        }

        IEnumerator EnterSchool()
        {
            if (entering) yield break;
            entering = true;
            prompt.Hide();
            movement.inputLocked = true;
            Level3Progress.Save(tools);

            // Mira walks through the doors (Lab 8: change scene when something happens in game).
            MiraMotion motion = playerBody.GetComponent<MiraMotion>();
            if (motion) motion.scripted = true;
            float doorX = doors.bounds.center.x;
            for (float t = 0f; t < 2f && Mathf.Abs(playerBody.position.x - doorX) > 0.15f; t += Time.deltaTime)
            {
                playerBody.velocity = new Vector2(Mathf.Sign(doorX - playerBody.position.x) * 3f, playerBody.velocity.y);
                yield return null;
            }
            playerBody.velocity = Vector2.zero;
            if (motion) motion.scripted = false;
            Say("Mira pushes the heavy doors and runs inside...", 3f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 1.2f)
            {
                fade.color = new Color(0f, 0f, 0f, t);
                if (music) music.volume *= 0.97f;
                yield return null;
            }
            fade.color = Color.black;
            yield return new WaitForSeconds(0.4f);
            Level3Progress.LoadScene(Level3Progress.SchoolScene);
        }

        public void Say(string words, float seconds = 3f)
        {
            caption.text = words;
            captionBox.SetActive(true);
            captionUntil = Time.time + seconds;
        }
    }
}
