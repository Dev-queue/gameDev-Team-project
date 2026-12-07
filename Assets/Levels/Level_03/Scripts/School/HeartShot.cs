using UnityEngine;

namespace Levels.Level3
{
    // Lab 9 PlayerBullet: flies in the direction Mira faces, stuns the Chaser,
    // and disappears when it hits something solid or after its life time.
    [RequireComponent(typeof(Rigidbody2D))]
    public class HeartShot : MonoBehaviour
    {
        public float speed = 14f;
        public float lifeTime = 1.2f;
        public float direction = 1f;
        public Rigidbody2D shooter;
        float timer;
        Rigidbody2D rb;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            GetComponent<SpriteRenderer>().flipX = direction < 0f;
        }

        void Update()
        {
            rb.velocity = new Vector2(speed * direction, 0f);
            if ((timer += Time.deltaTime) >= lifeTime) Destroy(gameObject);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            ChaserEnemy chaser = other.GetComponentInParent<ChaserEnemy>();
            if (chaser)
            {
                chaser.Stun();
                Destroy(gameObject);
                return;
            }
            if (!other.isTrigger && other.attachedRigidbody != shooter) Destroy(gameObject);
        }
    }
}
