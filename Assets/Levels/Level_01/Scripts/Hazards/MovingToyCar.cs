using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class MovingToyCar : InteractableBase
    {
        public float pushDistance = 0.75f;
        public SpriteRenderer spriteRenderer;

        private Rigidbody2D body;

        public bool CanPush { get { return isActiveAndEnabled; } }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.bodyType = RigidbodyType2D.Kinematic;
                body.freezeRotation = true;
                body.gravityScale = 0f;
            }
        }

        public override bool CanInteract(PlayerController2D player)
        {
            return base.CanInteract(player);
        }

        public override void Interact(PlayerController2D player)
        {
            Vector2 current = body != null ? body.position : (Vector2)transform.position;
            float direction = player != null && player.transform.position.x < transform.position.x ? 1f : -1f;

            Vector2 destination = current + Vector2.right * direction * pushDistance;

            if (body != null)
                body.MovePosition(destination);
            else
                transform.position = new Vector3(destination.x, destination.y, transform.position.z);

            if (spriteRenderer != null)
                spriteRenderer.flipX = direction > 0; 

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayToyCar();

            if (LevelHud.Instance != null)
            {
                LevelHud.Instance.ShowDialogue("The toy car rolls. It can be pushed aside or used as a step.");
                LevelHud.Instance.HidePrompt();
            }
        }
    }
}
