using UnityEngine;

namespace Levels.Level2
{
    // The Echo: floats near Mira's shoulder. Press H for a hint about the current area;
    // press H again for a plain, direct instruction (as described in the GDD).
    public class Level2Echo : MonoBehaviour
    {
        [System.Serializable]
        public class Hint
        {
            public float fromX;
            public float toX;
            [TextArea] public string echoLine;
            [TextArea] public string plainLine;
        }

        public Level2PlayerMovement player;
        public SpriteRenderer body;
        public Sprite[] frames;
        public float framesPerSecond = 12f;
        public Vector2 offset = new Vector2(1.1f, 2.4f);
        public float followSpeed = 4f;
        public KeyCode hintKey = KeyCode.X;
        public Hint[] hints;

        float animTime;
        int lastHint = -1;
        int presses;

        void Update()
        {
            if (player == null) return;
            animTime += Time.deltaTime * framesPerSecond;
            if (frames != null && frames.Length > 0) body.sprite = frames[(int)animTime % frames.Length];

            // float behind Mira's shoulder
            float side = player.body.flipX ? 1f : -1f;
            Vector3 goal = player.transform.position + new Vector3(offset.x * side, offset.y + Mathf.Sin(Time.time * 2f) * 0.15f, 0f);
            if (Vector3.Distance(transform.position, goal) > 15f) transform.position = goal;   // after the night teleport
            else transform.position = Vector3.Lerp(transform.position, goal, followSpeed * Time.deltaTime);
            body.flipX = player.body.flipX;

            if (Input.GetKeyDown(hintKey)) ShowHint();
        }

        void ShowHint()
        {
            float x = player.transform.position.x;
            int idx = -1;
            for (int i = 0; i < hints.Length; i++)
                if (x >= hints[i].fromX && x < hints[i].toX) { idx = i; break; }
            if (idx < 0) { Level2Manager.Instance.ShowMessage("Echo: Keep going, Mira...", 3f); return; }

            if (idx != lastHint) { lastHint = idx; presses = 0; }
            string text = presses == 0 ? "Echo: " + hints[idx].echoLine : hints[idx].plainLine;
            presses = 1;
            Level2Manager.Instance.ShowMessage(text, 5f);
        }
    }
}
