using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level2
{
    // Runs the Street level: day -> night, hearts and respawns, collectibles, tools, traps, effects and the ending.
    public class Level2Manager : MonoBehaviour
    {
        public static Level2Manager Instance;

        [Header("References")]
        public Level2PlayerMovement player;
        public Level2Tools tools;
        public Level2CameraFollow cameraFollow;
        public Level2Shadow shadow;
        public Level2Ambient ambient;
        public GameObject dayBackground;
        public GameObject nightBackground;
        public Level2Streetlamp[] lamps;
        public Level2Awning[] awnings;
        public Level2FallingPot[] pots;
        public Level2Trigger[] resettables;

        [Header("Areas")]
        public Transform dayStart;
        public Transform nightStart;
        public Vector2 dayCameraBounds;
        public Vector2 nightCameraBounds;

        [Header("UI")]
        public CanvasGroup fader;
        public Text messageText;
        public GameObject completePanel;
        public Text completeText;

        [Header("Collectibles")]
        public int totalFragments = 6;
        public int Fragments { get; private set; }

        [TextArea] public string introMessage = "Mira: Where am I...? This street feels familiar.   (Press X for a hint)";

        public bool IsNight { get { return isNight; } }

        bool busy, isNight, complete;
        float messageTimer;

        void Awake() { Instance = this; }

        void Start()
        {
            completePanel.SetActive(false);
            SetNight(false);
            player.SetCheckpoint(dayStart.position);
            cameraFollow.SetBounds(dayCameraBounds.x, dayCameraBounds.y, true);
            fader.alpha = 1f;
            StartCoroutine(Fade(0f, 1f));
            ShowMessage(introMessage, 4.5f);
        }

        void Update()
        {
            if (messageTimer > 0f)
            {
                messageTimer -= Time.deltaTime;
                if (messageTimer <= 0f) messageText.text = "";
            }
            if (complete && Input.GetKeyDown(KeyCode.R)) StartCoroutine(RestartLevel());
        }

        public void ShowMessage(string text, float seconds)
        {
            if (string.IsNullOrEmpty(text)) return;
            messageText.text = text;
            messageTimer = seconds;
        }

        public void Collected(Level2Trigger pickup)
        {
            Level2FX.Instance.Sparkle(pickup.transform.position, new Color(1f, 0.9f, 0.6f), 24);
            pickup.gameObject.SetActive(false);
            StartCoroutine(RespawnPickup(pickup, 8f));   // comes back so a retry is still possible
        }

        IEnumerator RespawnPickup(Level2Trigger pickup, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!complete) pickup.ResetTrigger();
        }

        public void FragmentFound(Level2Trigger fragment)
        {
            Fragments++;
            Vector3 p = fragment.transform.position;
            Level2FX.Instance.Firework(p, new Color(1f, 0.65f, 0.8f), 50, 3f);
            Level2FX.Instance.Sparkle(p, new Color(1f, 0.85f, 0.9f), 30);
            fragment.gameObject.SetActive(false);
            ShowMessage("A memory fragment glows in Mira's hands...  (" + Fragments + "/" + totalFragments + ")", 3f);
        }

        public void Claim(Level2Trigger item, string message, Color color)
        {
            Level2FX.Instance.Firework(item.transform.position, color, 60, 3.5f);
            Level2FX.Instance.Flash(new Color(color.r, color.g, color.b, 0.3f), 0.4f);
            item.gameObject.SetActive(false);
            ShowMessage(message, 5f);
        }

        public void PlayerHurt(string reason)
        {
            if (busy || complete) return;
            Level2FX.Instance.Flash(new Color(0.8f, 0.1f, 0.15f, 0.45f), 0.45f);
            Level2FX.Instance.Shake(0.3f, 0.3f);
            bool alive = player.LoseHeart();
            if (alive) StartCoroutine(RespawnRoutine(reason));
            else StartCoroutine(GameOverRoutine());
        }

        IEnumerator RespawnRoutine(string reason)
        {
            busy = true;
            player.frozen = true;
            ShowMessage(reason, 2f);
            yield return new WaitForSeconds(0.25f);
            yield return Fade(1f, 0.35f);
            player.RespawnAtCheckpoint();
            if (isNight) shadow.PlaceBehindPlayer();
            yield return Fade(0f, 0.35f);
            player.frozen = false;
            busy = false;
        }

        IEnumerator GameOverRoutine()
        {
            busy = true;
            player.frozen = true;
            ShowMessage("Mira lost all her hearts... starting the street again.", 3f);
            yield return new WaitForSeconds(1f);
            yield return RestartLevel();
        }

        IEnumerator RestartLevel()
        {
            busy = true;
            yield return Fade(1f, 0.6f);
            complete = false;
            completePanel.SetActive(false);
            SetNight(false);
            foreach (var a in awnings) a.ResetAwning();
            foreach (var p in pots) p.ResetPot();
            foreach (var t in resettables) t.ResetTrigger();
            Fragments = 0;
            tools.ResetTools();
            player.ResetForNewAttempt(dayStart.position);
            cameraFollow.SetBounds(dayCameraBounds.x, dayCameraBounds.y, true);
            yield return Fade(0f, 0.6f);
            ShowMessage(introMessage, 3f);
            player.frozen = false;
            busy = false;
        }

        public void StartNight(string carMessage) { StartCoroutine(NightRoutine(carMessage)); }

        IEnumerator NightRoutine(string carMessage)
        {
            busy = true;
            player.frozen = true;
            ShowMessage(carMessage, 3f);
            yield return new WaitForSeconds(2.5f);
            Level2FX.Instance.Flash(new Color(1f, 1f, 1f, 0.6f), 0.5f);
            Level2FX.Instance.Shake(0.25f, 0.6f);
            yield return Fade(1f, 1.2f);
            SetNight(true);
            player.SetCheckpoint(nightStart.position);
            player.RespawnAtCheckpoint();
            cameraFollow.SetBounds(nightCameraBounds.x, nightCameraBounds.y, true);
            yield return Fade(0f, 1.2f);
            ShowMessage("Echo: Fear cannot step into the light. Stay close to the lamps.", 4f);
            foreach (var l in lamps)
            {
                l.SetOn(true);
                if (l.works) Level2FX.Instance.Sparkle(l.transform.position + new Vector3(0f, 0.6f, 0f), new Color(1f, 0.85f, 0.55f), 8);
                yield return new WaitForSeconds(0.2f);
            }
            player.frozen = false;
            busy = false;
            yield return new WaitForSeconds(1.5f);
            shadow.Activate();
            ShowMessage("Something is following you...", 2.5f);
        }

        void SetNight(bool night)
        {
            isNight = night;
            dayBackground.SetActive(!night);
            nightBackground.SetActive(night);
            if (ambient != null) ambient.SetNight(night);
            if (!night)
            {
                foreach (var l in lamps) l.SetOn(false);
                shadow.Deactivate();
            }
        }

        public void LevelComplete(string memory) { StartCoroutine(CompleteRoutine(memory)); }

        IEnumerator CompleteRoutine(string memory)
        {
            complete = true;
            player.frozen = true;
            shadow.Deactivate();
            Level2FX.Instance.Flash(new Color(1f, 0.95f, 0.85f, 0.6f), 0.8f);
            ambient.Celebrate();
            ShowMessage(memory, 4f);
            yield return new WaitForSeconds(3.5f);
            string rating = Fragments >= totalFragments ? "Every memory found. Mira remembers him clearly now..."
                          : Fragments >= totalFragments / 2 ? "Some memories are still hidden in the street..."
                          : "Most memories are still lost in the street...";
            completeText.text = memory + "\n\nMemory fragments: " + Fragments + " / " + totalFragments + "\n" + rating;
            completePanel.SetActive(true);
        }

        IEnumerator Fade(float to, float seconds)
        {
            float from = fader.alpha, t = 0f;
            while (t < seconds)
            {
                t += Time.deltaTime;
                fader.alpha = Mathf.Lerp(from, to, t / seconds);
                yield return null;
            }
            fader.alpha = to;
        }
    }
}
