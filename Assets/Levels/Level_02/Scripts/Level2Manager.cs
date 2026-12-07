using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;   // needed to load the next level scene

namespace Levels.Level2
{
    // the brain of the level: day -> night, hearts and respawning, pickups, messages and the ending
    public class Level2Manager : MonoBehaviour
    {
        // static so any script can reach the manager by Level2Manager.Instance
        public static Level2Manager Instance;

        [Header("References")]
        public Level2PlayerMovement player;
        public Level2Tools tools;
        public Level2CameraFollow cameraFollow;
        public Level2Shadow shadow;
        public Level2Ambient ambient;
        public GameObject dayBackground;      // the whole DAY group
        public GameObject nightBackground;    // the whole NIGHT group
        public Level2Streetlamp[] lamps;      // all 18 lamps
        public Level2Awning[] awnings;
        public Level2FallingPot[] pots;
        public Level2Trigger[] resettables;   // pickups that come back when the level restarts

        [Header("Areas")]
        public Transform dayStart;            // where mira starts in the day
        public Transform nightStart;          // where mira appears at night
        public Vector2 dayCameraBounds;       // x = left edge, y = right edge of the camera in the day
        public Vector2 nightCameraBounds;     // same for night

        [Header("UI")]
        public CanvasGroup fader;             // the black screen for fade in / fade out
        public Text messageText;              // the message at the bottom
        public GameObject completePanel;      // the end screen
        public Text completeText;             // text on the end screen

        [Header("Next level")]
        // name of the level 3 scene (it has to be in build settings). empty = just show the end screen
        public string nextSceneName = "";

        [Header("Memory fragments")]
        public int totalFragments = 6;
        [HideInInspector] public int fragments;   // how many she found

        [TextArea] public string introMessage = "Mira: Where am I...? This street feels familiar.   (Press X for a hint)";

        [HideInInspector] public bool isNight;    // the lightning traps check this
        bool busy;        // true while fading / respawning so two things dont start at once
        bool complete;    // true after the level is done
        float messageTimer;   // how long the message stays

        void Awake()
        {
            Instance = this;   // i am the manager
        }

        void Start()
        {
            completePanel.SetActive(false);                                       // hide the end screen
            SetNight(false);                                                      // start in the day
            player.SetCheckpoint(dayStart.position);                              // first checkpoint
            cameraFollow.SetBounds(dayCameraBounds.x, dayCameraBounds.y, true);   // camera edges for the day

            // start black then fade in
            fader.alpha = 1f;
            StartCoroutine(Fade(0f, 1f));
            ShowMessage(introMessage, 4.5f);
        }

        void Update()
        {
            // hide the message when its time is over
            if (messageTimer > 0f)
            {
                messageTimer -= Time.deltaTime;
                if (messageTimer <= 0f) messageText.text = "";
            }

            // keys on the end screen: R = play again, ENTER = next level
            if (complete && Input.GetKeyDown(KeyCode.R)) StartCoroutine(RestartLevel());
            if (complete && HasNextScene() && Input.GetKeyDown(KeyCode.Return)) SceneManager.LoadScene(nextSceneName);
        }

        // shows text at the bottom for some seconds
        public void ShowMessage(string text, float seconds)
        {
            if (text == "") return;   // nothing to show
            messageText.text = text;
            messageTimer = seconds;
        }

        // ---------------- pickups ----------------

        // bracelet / paper airplane: hide it and bring it back after 8 sec
        public void Collected(Level2Trigger pickup)
        {
            Level2FX.Instance.Sparkle(pickup.transform.position, new Color(1f, 0.9f, 0.6f), 24);
            pickup.gameObject.SetActive(false);
            StartCoroutine(BringBackPickup(pickup));
        }

        IEnumerator BringBackPickup(Level2Trigger pickup)
        {
            yield return new WaitForSeconds(8f);
            if (!complete) pickup.ResetTrigger();   // back again (unless the level is over)
        }

        // memory fragment found: +1, sound, firework, hide it
        public void FragmentFound(Level2Trigger fragment)
        {
            fragments++;
            Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.fragment);
            Level2FX.Instance.Firework(fragment.transform.position, new Color(1f, 0.65f, 0.8f), 50, 3f, false);
            Level2FX.Instance.Sparkle(fragment.transform.position, new Color(1f, 0.85f, 0.9f), 30);
            fragment.gameObject.SetActive(false);
            ShowMessage("A memory fragment glows in Mira's hands...  (" + fragments + "/" + totalFragments + ")", 3f);
        }

        // toy heartgun / pocket watch found: big colorful burst
        public void Claim(Level2Trigger item, string message, Color color)
        {
            Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.fragment);
            Level2FX.Instance.Firework(item.transform.position, color, 60, 3.5f, false);
            Level2FX.Instance.Flash(new Color(color.r, color.g, color.b, 0.3f), 0.4f);
            item.gameObject.SetActive(false);
            ShowMessage(message, 5f);
        }

        // ---------------- getting hurt ----------------

        // every danger calls this (shadow, fall, pot, lightning)
        public void PlayerHurt(string reason)
        {
            if (busy || complete) return;   // already respawning or level done = ignore

            Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.hurt);
            Level2FX.Instance.Flash(new Color(0.8f, 0.1f, 0.15f, 0.45f), 0.45f);   // red flash
            Level2FX.Instance.Shake(0.3f, 0.3f);                                    // camera shake

            bool stillAlive = player.LoseHeart();
            if (stillAlive) StartCoroutine(Respawn(reason));   // hearts left = back to checkpoint
            else StartCoroutine(GameOver());                   // no hearts = start the level again
        }

        IEnumerator Respawn(string reason)
        {
            busy = true;
            player.frozen = true;
            ShowMessage(reason, 2f);
            yield return new WaitForSeconds(0.25f);
            yield return Fade(1f, 0.35f);              // go black

            player.RespawnAtCheckpoint();              // move her to the checkpoint while its black
            if (isNight) shadow.PlaceBehindPlayer();   // and the shadow behind her

            yield return Fade(0f, 0.35f);              // back from black
            player.frozen = false;
            busy = false;
        }

        IEnumerator GameOver()
        {
            busy = true;
            player.frozen = true;
            ShowMessage("Mira lost all her hearts... starting the street again.", 3f);
            yield return new WaitForSeconds(1f);
            yield return RestartLevel();
        }

        // puts everything back like the start of the level
        IEnumerator RestartLevel()
        {
            busy = true;
            yield return Fade(1f, 0.6f);   // go black first

            complete = false;
            completePanel.SetActive(false);
            SetNight(false);                                                         // back to day
            for (int i = 0; i < awnings.Length; i++) awnings[i].ResetAwning();       // awnings back up
            for (int i = 0; i < pots.Length; i++) pots[i].ResetPot();                // pots back
            for (int i = 0; i < resettables.Length; i++) resettables[i].ResetTrigger();   // pickups back
            fragments = 0;
            tools.ResetTools();                                                      // no gun no watch
            player.ResetForNewAttempt(dayStart.position);                            // full hearts, at the start
            cameraFollow.SetBounds(dayCameraBounds.x, dayCameraBounds.y, true);

            yield return Fade(0f, 0.6f);
            ShowMessage(introMessage, 3f);
            player.frozen = false;
            busy = false;
        }

        // ---------------- day -> night ----------------

        // the trigger at the overturned car calls this
        public void StartNight(string carMessage)
        {
            StartCoroutine(NightRoutine(carMessage));
        }

        IEnumerator NightRoutine(string carMessage)
        {
            busy = true;
            player.frozen = true;
            ShowMessage(carMessage, 3f);
            yield return new WaitForSeconds(2.5f);

            // the crash: white flash, shake, fade to black
            Level2FX.Instance.Flash(new Color(1f, 1f, 1f, 0.6f), 0.5f);
            Level2FX.Instance.Shake(0.25f, 0.6f);
            yield return Fade(1f, 1.2f);

            // while its black: switch to night, move mira to the night street, change camera edges
            SetNight(true);
            player.SetCheckpoint(nightStart.position);
            player.RespawnAtCheckpoint();
            cameraFollow.SetBounds(nightCameraBounds.x, nightCameraBounds.y, true);

            yield return Fade(0f, 1.2f);
            ShowMessage("Echo: Fear cannot step into the light. Stay close to the lamps.", 4f);

            // lamps switch on one by one
            for (int i = 0; i < lamps.Length; i++)
            {
                lamps[i].SetOn(true);
                if (lamps[i].works) Level2FX.Instance.Sparkle(lamps[i].transform.position + new Vector3(0f, 0.6f, 0f), new Color(1f, 0.85f, 0.55f), 8);
                yield return new WaitForSeconds(0.2f);
            }

            player.frozen = false;
            busy = false;
            yield return new WaitForSeconds(1.5f);
            shadow.Activate();   // here comes the shadow
            ShowMessage("Something is following you...", 2.5f);
        }

        // one switch for the whole mood: backgrounds, weather, music, lamps, shadow
        void SetNight(bool night)
        {
            isNight = night;
            dayBackground.SetActive(!night);
            nightBackground.SetActive(night);
            ambient.SetNight(night);   // rain at night, leaves in the day

            if (night)
            {
                Level2AudioManager.Instance.PlayMusic(Level2AudioManager.Instance.nightMusic);
            }
            else
            {
                Level2AudioManager.Instance.PlayMusic(Level2AudioManager.Instance.dayMusic);
                for (int i = 0; i < lamps.Length; i++) lamps[i].SetOn(false);
                shadow.Deactivate();
            }
        }

        // ---------------- the end ----------------

        // the drawing piece calls this
        public void LevelComplete(string memory)
        {
            StartCoroutine(CompleteRoutine(memory));
        }

        IEnumerator CompleteRoutine(string memory)
        {
            complete = true;
            player.frozen = true;
            shadow.Deactivate();
            Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.complete);
            Level2FX.Instance.Flash(new Color(1f, 0.95f, 0.85f, 0.6f), 0.8f);
            ambient.Celebrate();   // fireworks show
            ShowMessage(memory, 4f);
            yield return new WaitForSeconds(3.5f);

            // different line depending on how many fragments she found
            string rating = "Most memories are still lost in the street...";
            if (fragments >= totalFragments / 2) rating = "Some memories are still hidden in the street...";
            if (fragments >= totalFragments) rating = "Every memory found. Mira remembers him clearly now...";

            completeText.text = memory + "\n\nMemory fragments: " + fragments + " / " + totalFragments + "\n" + rating;
            if (HasNextScene()) completeText.text += "\n\nPress ENTER to continue";
            completePanel.SetActive(true);
        }

        // is there a next level scene we can load?
        bool HasNextScene()
        {
            return nextSceneName != "" && Application.CanStreamedLevelBeLoaded(nextSceneName);
        }

        // fades the black screen to "to" (0 = clear, 1 = black) over some seconds
        IEnumerator Fade(float to, float seconds)
        {
            float from = fader.alpha;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                fader.alpha = Mathf.Lerp(from, to, t / seconds);
                yield return null;   // wait one frame
            }
            fader.alpha = to;
        }
    }
}
