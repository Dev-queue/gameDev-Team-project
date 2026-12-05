using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class ClockCabinet : MonoBehaviour
    {
        [SerializeField] private Animator cabinet, clocks;
        [SerializeField] private SnapRangeSensor range;
        [SerializeField] private LoopManager loop;
        [SerializeField] private PocketWatch watch;
        [SerializeField] private Transform target;
        public bool Open { get; private set; }
        private bool retired;

        public bool CanTakeFragment => Open && watch && watch.Frozen;
        public void Retire() => retired = true;

        private void Update()
        {
            bool frozen = watch && watch.Frozen;
            if (clocks) clocks.SetBool("Frozen",frozen);
            if (retired || (loop && loop.LoopCount < 1)) return;
            bool open = frozen || !range || !target || !range.Sample(target.position);
            if (open == Open) return;
            Open = open;
            if (!cabinet) return;
            cabinet.ResetTrigger(open ? "Snap" : "Open");
            cabinet.SetTrigger(open ? "Open" : "Snap");
        }
    }
}
