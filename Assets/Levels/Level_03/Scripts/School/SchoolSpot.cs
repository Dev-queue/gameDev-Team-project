using UnityEngine;

namespace Levels.Level3
{
    // A trigger area in the school. Sight areas react as soon as Mira walks in;
    // the others wait for the E key (see SchoolStory.Update).
    public class SchoolSpot : MonoBehaviour
    {
        public enum Kind { LockerSight, Drawing, Classmate, Item, Exit, Checkpoint, Gate }
        public Kind kind;
        public string label;
        public Sprite prompt; // the "E" prompt shown while Mira can use this
        public SchoolStory story;
        int contacts;

        public bool ActsOnEnter
        {
            get { return kind == Kind.LockerSight || kind == Kind.Classmate || kind == Kind.Exit || kind == Kind.Checkpoint || kind == Kind.Gate; }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsMira(other)) return;
            contacts++;
            if (ActsOnEnter) story.Reached(this);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (IsMira(other)) contacts = Mathf.Max(0, contacts - 1);
        }

        bool IsMira(Collider2D other)
        {
            return story && !other.isTrigger && other.attachedRigidbody == story.playerBody;
        }

        void OnDisable() { contacts = 0; }

        public bool InReach()
        {
            return contacts > 0 && isActiveAndEnabled;
        }
    }
}
