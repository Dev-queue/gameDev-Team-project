using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class LightZone : MonoBehaviour
    {
        public BoxCollider2D zone;

        public Bounds WorldBounds
        {
            get { return zone != null ? zone.bounds : new Bounds(transform.position, Vector3.one); }
        }

        private void Awake()
        {
            if (zone == null)
                zone = GetComponent<BoxCollider2D>();
            zone.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player != null)
                player.AddLightZone();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player != null)
                player.RemoveLightZone();
        }
    }
}
