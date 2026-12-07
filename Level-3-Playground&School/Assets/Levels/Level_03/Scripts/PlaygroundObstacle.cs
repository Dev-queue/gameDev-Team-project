using UnityEngine;

namespace Levels.Level3
{
    public class PlaygroundObstacle : MonoBehaviour
    {
        public enum Kind { Hazard, Swing, Checkpoint, FallingBranch }
        public Kind kind;
        public PlaygroundStory story;
        public string message;
        public Vector2 returnPoint;
        public Transform branch;
        public float restingY;
        public BoxCollider2D branchSurface;
        bool falling;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.isTrigger || other.attachedRigidbody != story.playerBody) return;
            switch (kind)
            {
                case Kind.Checkpoint:
                    story.SetCheckpoint(returnPoint);
                    break;
                case Kind.FallingBranch:
                    if (branchSurface.isTrigger) falling = true;
                    break;
                case Kind.Hazard:
                    story.Retry(message);
                    break;
            }
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (kind != Kind.Swing || other.isTrigger || other.attachedRigidbody != story.playerBody) return;
            if (story.rightSwing.enabled && transform.parent.localEulerAngles.z > 180f)
                story.Retry(message);
        }

        void FixedUpdate()
        {
            if (!falling) return;
            Vector3 position = branch.position;
            position.y = Mathf.MoveTowards(position.y, restingY, 6f * Time.fixedDeltaTime);
            branch.position = position;
            if (position.y <= restingY)
            {
                falling = false;
                branchSurface.isTrigger = false;
                branchSurface.gameObject.layer = LayerMask.NameToLayer("Ground");
                branchSurface.GetComponent<PlaygroundObstacle>().enabled = false;
            }
        }
    }
}
