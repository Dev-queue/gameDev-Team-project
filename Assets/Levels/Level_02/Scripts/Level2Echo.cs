using UnityEngine;

namespace Levels.Level2
{
    // the echo: the little helper that floats next to mira
    // X = a hint about where she is. X again = a clearer instruction
    public class Level2Echo : MonoBehaviour
    {
        // one hint for each part of the street (from x to x)
        // Serializable so this small class shows up in the inspector and we type the hints there
        [System.Serializable]
        public class Hint
        {
            public float fromX;
            public float toX;
            [TextArea] public string echoLine;    // first press: riddle-like hint
            [TextArea] public string plainLine;   // second press: plain instruction
        }

        public Level2PlayerMovement player;
        public SpriteRenderer body;                        // the echo's picture (flying animation is on its animator)
        public Vector2 offset = new Vector2(1.1f, 2.4f);   // where it floats compared to mira
        public float followSpeed = 4f;
        public KeyCode hintKey = KeyCode.X;
        public Hint[] hints;                               // the 9 hints

        int lastHint = -1;     // which hint was shown last
        bool pressedOnce;      // did she already press X once in this area

        void Update()
        {
            // stay behind mira's shoulder (left or right depending where she faces)
            float side = -1f;
            if (player.body.flipX) side = 1f;
            float bob = Mathf.Sin(Time.time * 2f) * 0.15f;   // small up and down float
            Vector3 goal = player.transform.position + new Vector3(offset.x * side, offset.y + bob, 0f);

            if (Vector3.Distance(transform.position, goal) > 15f) transform.position = goal;   // mira teleported (night) so just jump there
            else transform.position = Vector3.Lerp(transform.position, goal, followSpeed * Time.deltaTime);   // smooth follow

            body.flipX = player.body.flipX;   // face the same way as mira

            if (Input.GetKeyDown(hintKey)) ShowHint();
        }

        void ShowHint()
        {
            // find the hint for where mira is right now
            float x = player.transform.position.x;
            int found = -1;
            for (int i = 0; i < hints.Length; i++)
            {
                if (x >= hints[i].fromX && x < hints[i].toX)
                {
                    found = i;
                    break;   // found it, stop looking
                }
            }

            // no hint for this spot
            if (found == -1)
            {
                Level2Manager.Instance.ShowMessage("Echo: Keep going, Mira...", 3f);
                return;
            }

            // new area = start again with the riddle one
            if (found != lastHint)
            {
                lastHint = found;
                pressedOnce = false;
            }

            if (!pressedOnce) Level2Manager.Instance.ShowMessage("Echo: " + hints[found].echoLine, 5f);   // first press
            else Level2Manager.Instance.ShowMessage(hints[found].plainLine, 5f);                         // second press
            pressedOnce = true;
        }
    }
}
