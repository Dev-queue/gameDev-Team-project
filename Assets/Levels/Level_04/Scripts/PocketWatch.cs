using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class PocketWatch : MonoBehaviour
    {
        [SerializeField] private Inventory inventory;
        [SerializeField] private float freezeSeconds = 3f, rechargeSeconds = 3f;
        private float freezeEnds, readyAt;
        public bool Frozen => Time.time < freezeEnds;
        public float Recharge => RechargeDuration <= 0 ? 1 : Mathf.Clamp01((Time.time-freezeEnds)/RechargeDuration);
        public bool Ready => Time.time >= readyAt;
        private float RechargeDuration => readyAt - freezeEnds;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q)) Activate();
        }

        public bool Activate()
        {
            if ((inventory && !inventory.Watch) || !Ready) return false;
            freezeEnds = Time.time + freezeSeconds;
            readyAt = freezeEnds + rechargeSeconds;
            return true;
        }
    }
}
