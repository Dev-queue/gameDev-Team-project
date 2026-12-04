using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level2
{
    // Mira's tools from the GDD, claimed during the level:
    // Toy Heartgun (C): fires a heart that stuns the Shadow for 3 seconds. 2 shots, reloads over time.
    // Pocket Watch (Z): slows the Shadow, cars and traps for a few seconds, then needs to recharge.
    public class Level2Tools : MonoBehaviour
    {
        public static float EnemyTimeScale = 1f;

        public bool hasGun;
        public bool hasWatch;
        public int maxAmmo = 2;
        public float reloadTime = 5f;
        public float watchDuration = 3.5f;
        public float watchCooldown = 10f;
        public Sprite heartSprite;
        public Image slowTint;

        public int Ammo { get; private set; }
        public float WatchCooldownLeft { get; private set; }
        public bool WatchActive { get { return watchTimer > 0f; } }

        Level2PlayerMovement player;
        float reloadTimer, watchTimer;

        void Awake()
        {
            player = GetComponent<Level2PlayerMovement>();
            Ammo = maxAmmo;
            EnemyTimeScale = 1f;
        }

        void Update()
        {
            if (watchTimer > 0f)
            {
                watchTimer -= Time.deltaTime;
                if (watchTimer <= 0f) EnemyTimeScale = 1f;
            }
            else if (WatchCooldownLeft > 0f) WatchCooldownLeft -= Time.deltaTime;

            if (slowTint != null)
            {
                float target = watchTimer > 0f ? 0.25f : 0f;
                var c = slowTint.color; c.a = Mathf.MoveTowards(c.a, target, Time.deltaTime * 1.5f); slowTint.color = c;
            }
            if (player.frozen) return;

            if (hasGun)
            {
                if (Ammo < maxAmmo) { reloadTimer += Time.deltaTime; if (reloadTimer >= reloadTime) { Ammo++; reloadTimer = 0f; } }
                if (Input.GetKeyDown(KeyCode.C) && Ammo > 0) Shoot();
            }
            if (hasWatch && Input.GetKeyDown(KeyCode.Z) && watchTimer <= 0f && WatchCooldownLeft <= 0f)
            {
                watchTimer = watchDuration;
                WatchCooldownLeft = watchCooldown;
                EnemyTimeScale = 0.3f;
                Level2FX.Instance.Flash(new Color(1f, 0.85f, 0.5f, 0.35f), 0.5f);
                Level2FX.Instance.Sparkle(transform.position + Vector3.up, new Color(1f, 0.82f, 0.4f), 36);
                Level2Manager.Instance.ShowMessage("Tick... tock... time slows down.", 2f);
            }
        }

        void Shoot()
        {
            Ammo--;
            float dir = player.body.flipX ? -1f : 1f;
            var go = new GameObject("HeartShot");
            go.transform.position = transform.position + new Vector3(dir * 0.6f, 1.0f, 0f);
            go.transform.localScale = Vector3.one * 0.06f;
            var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = heartSprite; sr.sortingOrder = 12;
            var shot = go.AddComponent<Level2HeartShot>(); shot.direction = dir;
            Level2FX.Instance.Sparkle(go.transform.position, new Color(1f, 0.6f, 0.7f), 8);
        }

        public void GiveGun() { hasGun = true; Ammo = maxAmmo; }
        public void GiveWatch() { hasWatch = true; WatchCooldownLeft = 0f; }

        public void ResetTools()
        {
            hasGun = false; hasWatch = false; Ammo = maxAmmo;
            watchTimer = 0f; WatchCooldownLeft = 0f; EnemyTimeScale = 1f;
        }
    }
}
