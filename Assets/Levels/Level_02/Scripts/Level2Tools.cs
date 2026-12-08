using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level2
{
    // mira's two tools:
    // toy heartgun (C) shoots a heart that stuns the shadow. 2 shots that come back slowly
    // pocket watch (Z) slows the shadow, cars and traps for a few seconds, then it recharges
    public class Level2Tools : MonoBehaviour
    {
        // 1 = normal speed, 0.3 = slow motion. the shadow, cars and traps multiply their speed by this
        // static so every script can read it without needing a reference
        public static float EnemyTimeScale = 1f;

        public bool hasGun;     // did she find the gun
        public bool hasWatch;   // did she find the watch

        [Header("Toy Heartgun")]
        public int maxAmmo = 2;
        public float reloadTime = 5f;    // one heart comes back every 5 sec
        public GameObject heartPrefab;   // the heart bullet prefab

        [Header("Pocket Watch")]
        public float watchDuration = 3.5f;   // how long the slow motion lasts
        public float watchCooldown = 10f;    // how long it takes to recharge
        public Image slowTint;               // golden screen tint while time is slow

        [HideInInspector] public int ammo;              // the HUD reads these
        [HideInInspector] public float watchTimer;      // above 0 = slow motion is on
        [HideInInspector] public float cooldownTimer;   // above 0 = watch is recharging

        Level2PlayerMovement player;
        float reloadTimer;

        void Awake()
        {
            player = GetComponent<Level2PlayerMovement>();   // mira's movement script (same object)
            ammo = maxAmmo;
            EnemyTimeScale = 1f;
        }

        void Update()
        {
            // ---------- watch timers ----------
            if (watchTimer > 0f)
            {
                watchTimer -= Time.deltaTime;
                if (watchTimer <= 0f) EnemyTimeScale = 1f;   // slow motion over, back to normal
            }
            else if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;             // recharging
            }

            // golden tint fades in while slow motion is on and fades out after
            Color tint = slowTint.color;
            float targetAlpha = 0f;
            if (watchTimer > 0f) targetAlpha = 0.25f;
            tint.a = Mathf.MoveTowards(tint.a, targetAlpha, Time.deltaTime * 1.5f);
            slowTint.color = tint;

            if (player.frozen) return;   // no tools during cutscenes

            // ---------- toy heartgun ----------
            if (hasGun)
            {
                // reload one heart every 5 sec
                if (ammo < maxAmmo)
                {
                    reloadTimer += Time.deltaTime;
                    if (reloadTimer >= reloadTime)
                    {
                        ammo++;
                        reloadTimer = 0f;
                    }
                }
                if (Input.GetKeyDown(KeyCode.C) && ammo > 0) Shoot();   // C = shoot if theres ammo
            }

            // ---------- pocket watch ----------
            // Z = slow motion, only if she has it, its not on already and its charged
            if (hasWatch && Input.GetKeyDown(KeyCode.Z) && watchTimer <= 0f && cooldownTimer <= 0f)
            {
                watchTimer = watchDuration;
                cooldownTimer = watchCooldown;
                EnemyTimeScale = 0.3f;   // everything else goes slow
                Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.watch);
                Level2FX.Instance.Flash(new Color(1f, 0.85f, 0.5f, 0.35f), 0.5f);
                Level2FX.Instance.Sparkle(transform.position + Vector3.up, new Color(1f, 0.82f, 0.4f), 36);
                Level2Manager.Instance.ShowMessage("Tick... tock... time slows down.", 2f);
            }
        }

        void Shoot()
        {
            ammo--;
            Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.shoot);

            // shoot the way mira is facing
            float dir = 1f;
            if (player.body.flipX) dir = -1f;

            Vector3 spawnPos = transform.position + new Vector3(dir * 0.6f, 1f, 0f);             // a bit in front of her
            GameObject heart = Instantiate(heartPrefab, spawnPos, Quaternion.identity);          // make a copy of the heart prefab
            heart.GetComponent<Level2HeartShot>().direction = dir;                               // tell it which way to fly
            Level2FX.Instance.Sparkle(spawnPos, new Color(1f, 0.6f, 0.7f), 8);
        }

        // the heartgun pickup calls this
        public void GiveGun()
        {
            hasGun = true;
            ammo = maxAmmo;
        }

        // the pocket watch pickup calls this
        public void GiveWatch()
        {
            hasWatch = true;
            cooldownTimer = 0f;
        }

        // level restart = no tools again
        public void ResetTools()
        {
            hasGun = false;
            hasWatch = false;
            ammo = maxAmmo;
            watchTimer = 0f;
            cooldownTimer = 0f;
            EnemyTimeScale = 1f;
        }
    }
}
