using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class SnapRangeSensor : MonoBehaviour
    {
        [SerializeField] private float enterRange = 2.1f;
        [SerializeField] private float exitRange = 2.35f;
        [SerializeField] private float verticalRange = 1.8f;
        public bool Inside { get; private set; }

        public bool Sample(Vector2 target)
        {
            var offset = target - (Vector2)transform.position;
            Inside = Mathf.Abs(offset.x) <= (Inside ? Mathf.Max(exitRange,enterRange) : enterRange)
                && Mathf.Abs(offset.y) <= verticalRange;
            return Inside;
        }
    }
}
