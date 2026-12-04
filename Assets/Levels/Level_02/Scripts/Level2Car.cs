using UnityEngine;

namespace Levels.Level2
{
    // Car that drives left and right. Hitting its side pushes Mira back; standing on its roof carries her.
    [RequireComponent(typeof(Rigidbody2D))]
    public class Level2Car : MonoBehaviour
    {
        public float leftX;
        public float rightX;
        public float speed = 3f;
        public float pushForce = 8f;
        public SpriteRenderer body;

        Rigidbody2D rb;
        int dir = 1;
        Level2PlayerMovement rider;

        void Awake() { rb = GetComponent<Rigidbody2D>(); }

        void FixedUpdate()
        {
            Vector2 pos = rb.position;
            if (pos.x >= rightX) dir = -1;
            if (pos.x <= leftX) dir = 1;
            Vector2 delta = new Vector2(dir * speed * Level2Tools.EnemyTimeScale * Time.fixedDeltaTime, 0f);
            rb.MovePosition(pos + delta);
            body.flipX = dir < 0;
            if (rider != null) { var rrb = rider.GetComponent<Rigidbody2D>(); rrb.position += delta; }   // carry Mira smoothly through physics
        }

        // Mira is "on top" when she touches the car on a mostly-horizontal surface (roof, hood or trunk)
        // with her feet above the contact point. Side touches push her back instead.
        bool OnTop(Collision2D c)
        {
            float feet = c.collider.bounds.min.y;
            for (int i = 0; i < c.contactCount; i++)
            {
                var contact = c.GetContact(i);
                if (Mathf.Abs(contact.normal.y) > 0.6f && feet > contact.point.y - 0.15f) return true;
            }
            return false;
        }

        void OnCollisionEnter2D(Collision2D c)
        {
            var p = c.collider.GetComponent<Level2PlayerMovement>();
            if (p == null) return;
            if (OnTop(c)) rider = p;
            else p.Knockback(transform.position, pushForce);
        }

        void OnCollisionStay2D(Collision2D c)
        {
            var p = c.collider.GetComponent<Level2PlayerMovement>();
            if (p != null && OnTop(c)) rider = p;
        }

        void OnCollisionExit2D(Collision2D c)
        {
            if (c.collider.GetComponent<Level2PlayerMovement>() != null) rider = null;
        }
    }
}
