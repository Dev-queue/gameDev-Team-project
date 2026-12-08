using UnityEngine;

namespace Distorted.LevelOne
{
    
    public abstract class InteractableBase : MonoBehaviour
    {
        [Tooltip("Text shown in the bottom prompt, for example: Pick up Teddy.")]
        public string prompt = "Interact";

        [Tooltip("Small offset so the distance check measures to the object, not its pivot.")]
        public Vector3 promptOffset = Vector3.zero;

        public Vector3 InteractPoint
        {
            get { return transform.position + promptOffset; }
        }

        public virtual bool CanInteract(PlayerController2D player)
        {
            return isActiveAndEnabled;
        }

        public abstract void Interact(PlayerController2D player);
    }
}
