using System.Collections;
using UnityEngine;

namespace Levels.Level2
{
    // Bouncy awning: launches Mira up. Falling awning: shakes, then drops shortly after she lands, and comes back later.
    public class Level2Awning : MonoBehaviour
    {
        public bool bouncy = true;
        public float bounceForce = 17f;
        public float fallDelay = 0.6f;
        public float resetAfter = 3f;

        Rigidbody2D rb;
        Vector3 startPos;
        bool falling;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            startPos = transform.position;
        }

        bool LandedOnTop(Collision2D c)
        {
            var other = c.collider.bounds;
            var mine = GetComponent<Collider2D>().bounds;
            return other.min.y >= mine.max.y - 0.25f;
        }

        void OnCollisionEnter2D(Collision2D c)
        {
            var player = c.collider.GetComponent<Level2PlayerMovement>();
            if (player == null || !LandedOnTop(c)) return;

            if (bouncy)
            {
                var prb = player.GetComponent<Rigidbody2D>();
                prb.velocity = new Vector2(prb.velocity.x, bounceForce);
                StartCoroutine(Squash());
            }
            else if (!falling)
            {
                StartCoroutine(Fall());
            }
        }

        IEnumerator Squash()
        {
            Vector3 s = transform.localScale;
            transform.localScale = new Vector3(s.x * 1.08f, s.y * 0.8f, s.z);
            yield return new WaitForSeconds(0.12f);
            transform.localScale = s;
        }

        IEnumerator Fall()
        {
            falling = true;
            float t = 0f;
            while (t < fallDelay)
            {
                t += Time.deltaTime;
                transform.position = startPos + new Vector3(Random.Range(-0.05f, 0.05f), 0f, 0f);
                yield return null;
            }
            transform.position = startPos;
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 3f;
            yield return new WaitForSeconds(resetAfter);
            ResetAwning();
        }

        public void ResetAwning()
        {
            StopAllCoroutines();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.velocity = Vector2.zero;
            transform.position = startPos;
            transform.rotation = Quaternion.identity;
            falling = false;
        }
    }
}
