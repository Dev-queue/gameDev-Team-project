using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class ToppleObject : InteractableBase
    {
        public ShadowController shadow;
        public SpriteRenderer spriteRenderer;
        public Sprite toppledSprite;
        public GameObject dustPuffPrefab;
        public float stunRadius = 8f;
        public float stunSeconds = 4f;
        public float toppledYOffset;

        private bool toppled;

        public override bool CanInteract(PlayerController2D player)
        {
            return base.CanInteract(player) && !toppled;
        }

        public override void Interact(PlayerController2D player)
        {
            if (toppled)
                return;

            toppled = true;

            if (spriteRenderer != null && toppledSprite != null)
                spriteRenderer.sprite = toppledSprite;

            transform.position += new Vector3(0f, toppledYOffset, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, -8f);
            player.SpawnDust(16);

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayHazardImpact();

            if (shadow != null && Vector2.Distance(shadow.transform.position, transform.position) <= stunRadius)
                shadow.Stun(stunSeconds);

            LevelHud.Instance.ShowDialogue("The wardrobe crashes down behind me. That should slow her down.");
            LevelHud.Instance.HidePrompt();
        }
    }
}
