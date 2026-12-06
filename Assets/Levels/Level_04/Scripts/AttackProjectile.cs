using UnityEngine;

namespace Levels.Level4
{
    public sealed class AttackProjectile : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer visual;
        private Vector3 start, end;
        public void Begin(Vector3 from, Vector3 to)
        {
            start = from;
            end = to;
            Progress(0f);
            visual.enabled = true;
        }
        public void Progress(float fraction) => visual.transform.position = Vector3.Lerp(start, end, fraction);
        public void Hide() => visual.enabled = false;
    }
}
