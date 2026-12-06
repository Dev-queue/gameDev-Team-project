using UnityEngine;

namespace Levels.Level4
{
    public sealed class MirrorSlot : MonoBehaviour
    {
        public GameObject glint;
        public Animator animator;
        public void ShowGlint(bool visible) { if (glint) glint.SetActive(visible); }
        public void Shatter()
        {
            ShowGlint(false);
            if (animator) animator.SetTrigger("Shatter");
        }
    }
}
