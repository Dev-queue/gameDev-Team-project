using UnityEngine;

namespace Levels.Level2
{
    // the heart bullet from the toy heartgun. flies forward, spins, and stuns the shadow if it hits
    public class Level2HeartShot : MonoBehaviour
    {
        public float direction = 1f;   // 1 = right, -1 = left (Level2Tools sets it)
        public float speed = 14f;
        public float life = 0.9f;      // seconds before it disappears

        float trailTimer;

        void Update()
        {
            // move forward and spin
            transform.position += new Vector3(direction * speed * Time.deltaTime, 0f, 0f);
            transform.Rotate(0f, 0f, -direction * 540f * Time.deltaTime);

            // little pink sparkles behind it
            trailTimer -= Time.deltaTime;
            if (trailTimer <= 0f)
            {
                trailTimer = 0.03f;
                Level2FX.Instance.Sparkle(transform.position, new Color(1f, 0.55f, 0.65f), 2);
            }

            // did i hit the shadow? (only if its there and not already stunned)
            Level2Shadow shadow = Level2Manager.Instance.shadow;
            if (shadow.gameObject.activeInHierarchy && shadow.stunTimer <= 0f)
            {
                Vector3 shadowCenter = shadow.transform.position + Vector3.up * 0.9f;    // middle of the shadow's body
                bool hitX = Mathf.Abs(shadowCenter.x - transform.position.x) < 1f;      // close enough left/right
                bool hitY = Mathf.Abs(shadowCenter.y - transform.position.y) < 1.3f;    // close enough up/down
                if (hitX && hitY)
                {
                    shadow.Stun(3f);   // stun it for 3 sec
                    Level2FX.Instance.Firework(transform.position, new Color(1f, 0.55f, 0.7f), 40, 3f, false);
                    Level2FX.Instance.Shake(0.12f, 0.15f);
                    Level2Manager.Instance.ShowMessage("The Shadow is stunned!", 1.5f);
                    Destroy(gameObject);   // delete the bullet
                    return;
                }
            }

            // ran out of time = disappear
            life -= Time.deltaTime;
            if (life <= 0f)
            {
                Level2FX.Instance.Sparkle(transform.position, new Color(1f, 0.6f, 0.7f), 10);
                Destroy(gameObject);
            }
        }
    }
}
