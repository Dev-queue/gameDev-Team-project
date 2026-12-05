using UnityEngine;

namespace Levels.Level2
{
    // The heart fired by the Toy Heartgun. Stuns the Shadow on contact.
    public class Level2HeartShot : MonoBehaviour
    {
        public float direction = 1f;
        public float speed = 14f;
        public float life = 0.9f;
        float trail;

        void Update()
        {
            transform.position += new Vector3(direction * speed * Time.deltaTime, 0f, 0f);
            transform.Rotate(0f, 0f, -direction * 540f * Time.deltaTime);
            life -= Time.deltaTime;
            trail -= Time.deltaTime;
            if (trail <= 0f) { trail = 0.03f; Level2FX.Instance.Sparkle(transform.position, new Color(1f, 0.55f, 0.65f), 2); }

            var shadow = Level2Manager.Instance.shadow;
            if (shadow != null && shadow.gameObject.activeInHierarchy && !shadow.IsStunned)
            {
                Vector3 sp = shadow.transform.position + Vector3.up * 0.9f;
                if (Mathf.Abs(sp.x - transform.position.x) < 1.0f && Mathf.Abs(sp.y - transform.position.y) < 1.3f)
                {
                    shadow.Stun(3f);
                    Level2FX.Instance.Firework(transform.position, new Color(1f, 0.55f, 0.7f), 40, 3f);
                    Level2FX.Instance.Shake(0.12f, 0.15f);
                    Level2Manager.Instance.ShowMessage("The Shadow is stunned!", 1.5f);
                    Destroy(gameObject);
                    return;
                }
            }
            if (life <= 0f)
            {
                Level2FX.Instance.Sparkle(transform.position, new Color(1f, 0.6f, 0.7f), 10);
                Destroy(gameObject);
            }
        }
    }
}
