using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class PocketWatch : MonoBehaviour
    {
        public Inventory inventory;
        public float freezeSeconds = 3f, rechargeSeconds = 3f;
        private float freezeEnds, readyAt;
        public event Action Activated;

        public bool Frozen => Time.time < freezeEnds;
        public float Recharge
        {
            get
            {
                if (RechargeDuration <= 0) return 1f;
                return Mathf.Clamp01((Time.time - freezeEnds) / RechargeDuration);
            }
        }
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
            Activated?.Invoke();
            return true;
        }
    }
}
