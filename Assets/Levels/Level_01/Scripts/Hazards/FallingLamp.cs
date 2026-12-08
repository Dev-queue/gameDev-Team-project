using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class FallingLamp : MonoBehaviour
    {
        public float fallSpeed = 9f;
        public float maxFallDistance = 3.4f;
        public BoxCollider2D hazardCollider;
        public SpriteRenderer spriteRenderer;

        private float fallenDistance;
        private bool dropped;
        private bool resetting;
        private bool landed;            

        public bool Dropped { get { return dropped; } }

        private void Awake()
        {
            hazardCollider = GetComponent<BoxCollider2D>();
            hazardCollider.isTrigger = true;
            hazardCollider.enabled = false;

            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Drop()
        {
            if (dropped || resetting)
                return;

            dropped = true;
            hazardCollider.enabled = true;
        }

        private void Update()
        {
            if (!dropped || resetting)
                return;

            float step = Mathf.Max(0f, fallSpeed * Time.deltaTime);
            float remaining = Mathf.Max(0f, maxFallDistance - fallenDistance);
            float movement = Mathf.Min(step, remaining);
            Vector3 position = transform.position;
            position.y -= movement;
            transform.position = position;
            fallenDistance += movement;

            if (remaining <= movement + 0.0001f)
                ReachGround();
        }

        private void ReachGround()
        {
            if (landed)
                return;

            landed = true;

            if (spriteRenderer != null)
                spriteRenderer.enabled = false;
            if (hazardCollider != null)
                hazardCollider.enabled = false;

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayFallingLampHitGround();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!dropped || resetting)
                return;
            if (!other.CompareTag("Player"))
                return;

            ResetChase();
        }

        private void ResetChase()
        {
            if (resetting)
                return;

            resetting = true;

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayHazardImpact();

            if (LevelHud.Instance != null)
                LevelHud.Instance.Retry();   
        }

        public void TestResetChase() { ResetChase(); }
    }

}
