using System.Collections;
using UnityEngine;

namespace Levels.Level2
{
    // The Shadow (fear): drifts toward Mira in the dark and lunges when close (with a short warning).
    // It cannot enter lamp light and cannot be defeated. The Toy Heartgun stuns it; the Pocket Watch slows it.
    // If a lit lamp blocks its path after Mira has moved on, it fades away and re-forms in the darkness behind her.
    public class Level2Shadow : MonoBehaviour
    {
        public Level2PlayerMovement player;
        public float speed = 4f;
        public float touchDistance = 0.8f;
        public float appearBehind = 7f;
        public float giveUpAfter = 1.2f;
        public float fadeTime = 0.45f;

        [Header("Lunge")]
        public float lungeRange = 3.2f;
        public float lungeSpeed = 9f;
        public float lungeTime = 0.35f;
        public float telegraphTime = 0.45f;
        public float lungeCooldown = 2.8f;

        public SpriteRenderer body;
        public Sprite[] idleFrames;      // sheet frames 1-4
        public Sprite[] reachFrames;     // sheet frames 5-15
        public Sprite[] blockedFrames;   // sheet frames 19-30
        public float framesPerSecond = 10f;

        public bool IsStunned { get { return stunTimer > 0f; } }

        bool active, fading;
        float animTime, reachTimer, blockedTimer, groundY, alpha = 1f;
        float stunTimer, telegraphTimer, lungeTimer, lungeCd;

        void Awake() { groundY = transform.position.y; }

        public void Activate()
        {
            active = true;
            gameObject.SetActive(true);
            stunTimer = telegraphTimer = lungeTimer = 0f;
            StartCoroutine(Reform());
        }

        public void Deactivate()
        {
            active = false;
            fading = false;
            StopAllCoroutines();
            gameObject.SetActive(false);
        }

        public void PlaceBehindPlayer()
        {
            StopAllCoroutines();
            fading = false;
            stunTimer = telegraphTimer = lungeTimer = 0f;
            lungeCd = lungeCooldown;
            transform.position = new Vector3(FindDarkSpot(), groundY, 0f);
            alpha = 1f;
            blockedTimer = 0f;
        }

        public void Stun(float seconds)
        {
            stunTimer = seconds;
            telegraphTimer = 0f;
            lungeTimer = 0f;
            Level2FX.Instance.Sparkle(transform.position + Vector3.up, new Color(0.7f, 0.85f, 1f), 30);
        }

        float FindDarkSpot()
        {
            float px = player.transform.position.x;
            float x = px - appearBehind;
            while (Level2Streetlamp.AnyContains(x) && px - x > 2.5f) x += 0.5f;
            int guard = 0;
            while (Level2Streetlamp.AnyContains(x) && guard++ < 80) x -= 0.5f;
            return x;
        }

        IEnumerator Reform()
        {
            fading = true;
            for (float t = 0f; t < fadeTime; t += Time.deltaTime) { alpha = 1f - t / fadeTime; yield return null; }
            transform.position = new Vector3(FindDarkSpot(), groundY, 0f);
            Level2FX.Instance.Sparkle(transform.position + Vector3.up, new Color(0.35f, 0.3f, 0.45f), 14);
            for (float t = 0f; t < fadeTime; t += Time.deltaTime) { alpha = t / fadeTime; yield return null; }
            alpha = 1f;
            blockedTimer = 0f;
            lungeCd = lungeCooldown * 0.5f;
            fading = false;
        }

        void Update()
        {
            if (!active || player == null) return;
            float dt = Time.deltaTime * Level2Tools.EnemyTimeScale;
            animTime += dt * framesPerSecond;

            float dx = player.transform.position.x - transform.position.x;
            float dir = Mathf.Sign(dx);
            bool playerInLight = Level2Streetlamp.AnyContains(player.transform.position.x);
            Sprite[] set = idleFrames;
            Color tint = Color.white;

            if (stunTimer > 0f)
            {
                stunTimer -= Time.deltaTime;
                set = blockedFrames;
                tint = Mathf.Repeat(stunTimer, 0.3f) > 0.15f ? new Color(0.65f, 0.8f, 1f) : new Color(0.85f, 0.9f, 1f);
            }
            else if (!fading)
            {
                float currentSpeed = lungeTimer > 0f ? lungeSpeed : speed;
                bool blocked = Level2Streetlamp.AnyContains(transform.position.x + dir * (currentSpeed * dt + 0.6f));

                if (telegraphTimer > 0f)
                {
                    telegraphTimer -= dt;
                    set = reachFrames;
                    tint = new Color(1f, 0.75f, 0.75f);
                    if (telegraphTimer <= 0f) lungeTimer = lungeTime;
                }
                else
                {
                    if (lungeTimer > 0f) lungeTimer -= dt;
                    lungeCd -= dt;
                    if (!blocked)
                    {
                        if (Mathf.Abs(dx) > 0.2f) transform.position += new Vector3(dir * currentSpeed * dt, 0f, 0f);
                        blockedTimer = 0f;
                    }
                    else
                    {
                        lungeTimer = 0f;
                        blockedTimer += dt;
                        bool playerMovedOn = !playerInLight && Mathf.Abs(dx) > 4f;
                        if (blockedTimer > giveUpAfter && playerMovedOn) StartCoroutine(Reform());
                        set = blockedFrames;
                    }
                    if (lungeCd <= 0f && !blocked && !playerInLight && Mathf.Abs(dx) < lungeRange && Mathf.Abs(dx) > 1f)
                    {
                        telegraphTimer = telegraphTime;
                        lungeCd = lungeCooldown;
                        Level2FX.Instance.Sparkle(transform.position + new Vector3(-0.2f * dir, 1.3f, 0f), new Color(1f, 1f, 1f), 6);
                    }
                    if (lungeTimer > 0f) set = reachFrames;
                }

                bool touching = Mathf.Abs(dx) < touchDistance && player.transform.position.y < groundY + 1.5f;
                if (touching && reachTimer <= 0f && !playerInLight)
                {
                    reachTimer = 1.1f;
                    Level2Manager.Instance.PlayerHurt("The Shadow caught Mira...");
                }
            }
            body.flipX = dx > 0f;   // the sheet faces left

            if (reachTimer > 0f) { reachTimer -= Time.deltaTime; set = reachFrames; }
            if (set != null && set.Length > 0) body.sprite = set[(int)animTime % set.Length];
            body.color = new Color(tint.r, tint.g, tint.b, alpha);
        }
    }
}
