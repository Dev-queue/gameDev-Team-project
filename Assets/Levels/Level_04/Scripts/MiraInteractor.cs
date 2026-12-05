using System;
using UnityEngine;

namespace Levels.Level4
{
    public abstract class LevelInteractable : MonoBehaviour
    {
        [SerializeField] private float horizontalRange = 1.4f, verticalRange = 1.8f;
        public abstract bool CanInteract { get; }
        public abstract string Prompt { get; }
        public abstract void Interact();
        public bool IsNear(Vector2 point, float reach)
        {
            Vector2 delta = (Vector2)transform.position - point;
            return isActiveAndEnabled && Mathf.Abs(delta.x) <= horizontalRange * reach && Mathf.Abs(delta.y) <= verticalRange * reach;
        }
    }

    public sealed class MiraInteractor : MonoBehaviour
    {
        [SerializeField] private LevelInteractable[] targets;
        public event Action<LevelInteractable> TargetChanged;
        public LevelInteractable Target { get; private set; }

        private void Update()
        {
            LevelInteractable nearest = null;
            float distance = float.PositiveInfinity;
            if (targets != null) foreach (var target in targets)
            {
                if (!target || !target.IsNear(transform.position, Mathf.Abs(transform.lossyScale.x)) || !target.CanInteract) continue;
                float next = (target.transform.position-transform.position).sqrMagnitude;
                if (next >= distance) continue;
                nearest = target;
                distance = next;
            }
            if (Target != nearest) { Target = nearest; TargetChanged?.Invoke(Target); }
            if (Target && Input.GetKeyDown(KeyCode.E)) Target.Interact();
        }
    }
}
