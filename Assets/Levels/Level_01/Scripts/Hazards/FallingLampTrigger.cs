using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class FallingLampTrigger : MonoBehaviour
    {
        public FallingLamp lamp;

        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;
            if (lamp != null)
                lamp.Drop();
        }
    }
}
