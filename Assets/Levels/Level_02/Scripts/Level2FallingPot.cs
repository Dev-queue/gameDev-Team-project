using UnityEngine;

namespace Levels.Level2
{
    // Day trap: a flower pot on a window ledge wobbles when Mira comes close, then drops. Watch its shadow on the roof!
    public class Level2FallingPot : MonoBehaviour
    {
        public SpriteRenderer pot;
        public SpriteRenderer marker;      // dark shadow on the roof
        public float roofY;
        public float triggerAhead = 3f;
        public float wobbleTime = 0.45f;
        public float gravity = -32f;

        enum State { Idle, Wobble, Fall, Broken }
        State state;
        Vector3 startPos;
        float timer, vy;

        void Awake() { startPos = pot.transform.position; }

        void Update()
        {
            var m = Level2Manager.Instance;
            if (m == null) return;
            var p = m.player.transform.position;
            float dx = pot.transform.position.x - p.x;
            float dt = Time.deltaTime * Level2Tools.EnemyTimeScale;

            switch (state)
            {
                case State.Idle:
                    SetMarker(0.12f, 0.6f);
                    if (dx > -0.5f && dx < triggerAhead && Mathf.Abs(p.y - roofY) < 2.5f) { state = State.Wobble; timer = wobbleTime; }
                    break;
                case State.Wobble:
                    timer -= dt;
                    pot.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 45f) * 10f);
                    SetMarker(0.35f, 0.8f);
                    if (timer <= 0f) { state = State.Fall; vy = 0f; pot.transform.rotation = Quaternion.identity; }
                    break;
                case State.Fall:
                    vy += gravity * dt;
                    pot.transform.position += new Vector3(0f, vy * dt, 0f);
                    float k = Mathf.InverseLerp(startPos.y, roofY, pot.transform.position.y);
                    SetMarker(0.35f + 0.4f * k, 0.8f + 0.6f * k);
                    float potY = pot.transform.position.y;
                    if (Mathf.Abs(p.x - pot.transform.position.x) < 0.6f && potY < p.y + 1.8f && potY > p.y - 0.2f)
                    {
                        m.PlayerHurt("A flower pot fell on Mira!");
                        Break();
                    }
                    else if (potY <= roofY + 0.35f) Break();
                    break;
                case State.Broken:
                    timer -= Time.deltaTime;
                    if (timer <= 0f) ResetPot();
                    break;
            }
        }

        void Break()
        {
            var fx = Level2FX.Instance;
            Vector3 hit = new Vector3(pot.transform.position.x, roofY + 0.2f, 0f);
            fx.Debris(hit, new Color(0.7f, 0.38f, 0.26f, 1f), 14);
            fx.Sparkle(hit, new Color(1f, 0.65f, 0.75f), 10);
            fx.Dust(hit);
            fx.Shake(0.1f, 0.15f);
            pot.enabled = false;
            SetMarker(0f, 1f);
            state = State.Broken;
            timer = 3.5f;
        }

        public void ResetPot()
        {
            pot.transform.position = startPos;
            pot.transform.rotation = Quaternion.identity;
            pot.enabled = true;
            state = State.Idle;
        }

        void SetMarker(float alpha, float scale)
        {
            marker.color = new Color(0f, 0f, 0f, alpha);
            marker.transform.localScale = new Vector3(1.4f * scale, 0.35f * scale, 1f);
        }
    }
}
