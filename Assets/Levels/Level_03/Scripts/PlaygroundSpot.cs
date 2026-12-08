using UnityEngine;

namespace Levels.Level3
{
    // A trigger area in the playground. Some react as soon as Mira walks in (the swings,
    // the branch, the code in blood, the open doors). The others wait for E.
    public class PlaygroundSpot : MonoBehaviour
    {
        public enum Kind { Swings, BranchDrop, Clue, SchoolDoor, Seesaw, Stand, Lock }
        public Kind kind;
        public string label;
        public PlaygroundObstacle branch;

        private bool inside;
        private PlaygroundStory story;

        public bool PressE
        {
            get { return kind == Kind.Seesaw || kind == Kind.Stand || kind == Kind.Lock; }
        }

        void Start()
        {
            story = FindObjectOfType<PlaygroundStory>();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.tag != "Player") return;
            inside = true;
            if (!PressE) story.Reached(this);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.tag == "Player") inside = false;
        }

        void OnDisable() { inside = false; }

        public bool InReach()
        {
            return inside && isActiveAndEnabled;
        }
    }
}
