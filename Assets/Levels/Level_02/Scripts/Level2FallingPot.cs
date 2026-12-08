using UnityEngine;

namespace Levels.Level2
{
    // day trap: a flower pot on a window ledge. when mira gets close it wobbles then falls
    // a dark spot on the roof shows where it will land
    public class Level2FallingPot : MonoBehaviour
    {
        public SpriteRenderer pot;          // the pot picture
        public SpriteRenderer marker;       // the dark spot on the roof
        public float roofY;                 // height of the roof under the pot
        public float triggerAhead = 3f;     // starts wobbling when mira is this close
        public float wobbleTime = 0.45f;    // wobble time before it falls
        public float gravity = -32f;        // how fast it falls (our own gravity)

        // the pot is always in one of these 4 states
        enum State { Waiting, Wobbling, Falling, Broken }
        State state = State.Waiting;

        Vector3 startPos;   // where the pot sits at the start
        float timer;        // used for the wobble and the broken wait
        float fallSpeed;    // gets bigger while it falls

        void Awake()
        {
            startPos = pot.transform.position;
        }

        void Update()
        {
            Vector3 mira = Level2Manager.Instance.player.transform.position;   // where mira is
            float dt = Time.deltaTime * Level2Tools.EnemyTimeScale;           // slow motion with the pocket watch

            if (state == State.Waiting)
            {
                SetMarker(0.12f, 0.6f);   // very faint small spot
                float distance = pot.transform.position.x - mira.x;   // how far ahead of mira the pot is
                bool miraOnRoof = Mathf.Abs(mira.y - roofY) < 2.5f;    // is she on the roof under it
                if (distance > -0.5f && distance < triggerAhead && miraOnRoof)
                {
                    state = State.Wobbling;   // she's close, start wobbling
                    timer = wobbleTime;
                }
            }
            else if (state == State.Wobbling)
            {
                timer -= dt;
                pot.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 45f) * 10f);   // rock left and right
                SetMarker(0.35f, 0.8f);   // spot gets darker
                if (timer <= 0f)
                {
                    state = State.Falling;   // wobble done, fall
                    fallSpeed = 0f;
                    pot.transform.rotation = Quaternion.identity;   // straight again
                }
            }
            else if (state == State.Falling)
            {
                fallSpeed += gravity * dt;                                   // fall faster and faster
                pot.transform.position += new Vector3(0f, fallSpeed * dt, 0f);
                float potY = pot.transform.position.y;

                // the closer the pot gets to the roof the darker and bigger the spot
                float progress = (startPos.y - potY) / (startPos.y - roofY);   // 0 at the top, 1 at the roof
                SetMarker(0.35f + 0.4f * progress, 0.8f + 0.6f * progress);

                // did it hit mira? (right above her and at her height)
                bool hitsMira = Mathf.Abs(mira.x - pot.transform.position.x) < 0.6f && potY < mira.y + 1.8f && potY > mira.y - 0.2f;
                if (hitsMira)
                {
                    Level2Manager.Instance.PlayerHurt("A flower pot fell on Mira!");
                    Break();
                }
                else if (potY <= roofY + 0.35f)
                {
                    Break();   // hit the roof
                }
            }
            else if (state == State.Broken)
            {
                timer -= Time.deltaTime;
                if (timer <= 0f) ResetPot();   // a new pot appears after a while
            }
        }

        // the crash: sound, pieces, dust, shake, hide the pot
        void Break()
        {
            Vector3 hit = new Vector3(pot.transform.position.x, roofY + 0.2f, 0f);
            Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.potBreak, 0.8f);
            Level2FX.Instance.Debris(hit, new Color(0.7f, 0.38f, 0.26f), 14);
            Level2FX.Instance.Sparkle(hit, new Color(1f, 0.65f, 0.75f), 10);
            Level2FX.Instance.Dust(hit);
            Level2FX.Instance.Shake(0.1f, 0.15f);

            pot.enabled = false;   // hide the pot
            SetMarker(0f, 1f);     // hide the spot
            state = State.Broken;
            timer = 3.5f;          // comes back after 3.5 sec
        }

        // pot back on the ledge (also called when the level restarts)
        public void ResetPot()
        {
            pot.transform.position = startPos;
            pot.transform.rotation = Quaternion.identity;
            pot.enabled = true;
            state = State.Waiting;
        }

        // how dark (alpha) and how big (size) the roof spot is
        void SetMarker(float alpha, float size)
        {
            marker.color = new Color(0f, 0f, 0f, alpha);
            marker.transform.localScale = new Vector3(1.4f * size, 0.35f * size, 1f);
        }
    }
}
