using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class SnapRangeSensor : MonoBehaviour
    {
        public float enterRange = 2.1f;
        public float exitRange = 2.35f;
        public float verticalRange = 1.8f;
        public bool Inside { get; private set; }

        public bool Sample(Vector2 target)
        {
            var offset = target - (Vector2)transform.position;
            float horizontalRange = enterRange;
            if (Inside) horizontalRange = Mathf.Max(exitRange, enterRange);
            Inside = Mathf.Abs(offset.x) <= horizontalRange
                && Mathf.Abs(offset.y) <= verticalRange;
            return Inside;
        }
    }
}
