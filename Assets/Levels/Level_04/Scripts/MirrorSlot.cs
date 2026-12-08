using UnityEngine;

namespace Levels.Level4
{
    public sealed class MirrorSlot : MonoBehaviour
    {
        public Animator animator;
        public void Shatter()
        {
            if (animator) animator.SetTrigger("Shatter");
        }
    }
}
