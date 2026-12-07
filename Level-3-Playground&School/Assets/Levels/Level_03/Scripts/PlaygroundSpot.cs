using UnityEngine;

namespace Levels.Level3
{
    public class PlaygroundSpot : MonoBehaviour
    {
        public enum Kind { Arrival, Key, Weight, Seesaw, Mechanism, Box, Stand, Clue, Lock, Item }
        public Kind kind;
        public string label;
        public PlaygroundStory story;
        private int contacts;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!story || other.isTrigger || other.attachedRigidbody != story.playerBody) return;
            contacts++;
            if (kind == Kind.Arrival) story.BeginArrival();
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (story && !other.isTrigger && other.attachedRigidbody == story.playerBody)
                contacts = Mathf.Max(0, contacts - 1);
        }

        void OnDisable() { contacts = 0; }

        public bool InReach()
        {
            return contacts > 0 && isActiveAndEnabled;
        }
    }
}
