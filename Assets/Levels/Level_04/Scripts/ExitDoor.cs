using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class ExitDoor : MonoBehaviour
    {
        public DoorSlot first, second;
        public Animator animator;
        public Collider2D panel;
        public Transform rewardPoint, target;
        public Inventory inventory;
        public float openingTime = .65f;
        private float opensAt;
        private MiraController walkingMira;
        private bool crossedDoorway;
        public bool Opening { get; private set; }
        public event Action Opened, Rewarded;

        private void OnEnable()
        {
            if (first) first.Filled += CheckDoor;
            if (second) second.Filled += CheckDoor;
            CheckDoor();
        }

        private void OnDisable()
        {
            if (walkingMira) walkingMira.WalkTo(null);
            walkingMira = null;
            crossedDoorway = false;
            if (first) first.Filled -= CheckDoor;
            if (second) second.Filled -= CheckDoor;
        }

        private void CheckDoor()
        {
            if (animator) animator.SetBool("FirstFilled", first && first.IsFilled);
            if (Opening || !first || !second || !first.IsFilled || !second.IsFilled) return;
            Opening = true;
            opensAt = Time.time+openingTime;
            if (animator) animator.SetTrigger("Open");
            if (panel) panel.enabled = false;
            Opened?.Invoke();
        }

        private void Update()
        {
            if (!Opening || Time.time < opensAt || !inventory || inventory.Has(LevelItem.HandMirror) || !rewardPoint || !target) return;
            if (!walkingMira && target.TryGetComponent(out MiraController mira))
            {
                walkingMira = mira;
                walkingMira.WalkTo(transform);
            }
            Vector2 position;
            if (walkingMira && walkingMira.Body)
                position = walkingMira.Body.position;
            else
                position = target.position;
            if (walkingMira && !crossedDoorway)
            {
                if (Mathf.Abs(position.x - transform.position.x) > .09f) return;
                crossedDoorway = true;
                walkingMira.WalkTo(rewardPoint);
            }
            Vector2 offset = position - (Vector2)rewardPoint.position;
            float arrivalRange = .75f;
            if (walkingMira) arrivalRange = .09f;
            if (Mathf.Abs(offset.x) > arrivalRange || Mathf.Abs(offset.y) > 1.8f || !inventory.Add(LevelItem.HandMirror)) return;
            if (walkingMira) walkingMira.WalkTo(null);
            walkingMira = null;
            var audio = AudioManager.Instance;
            if (audio) audio.PlayMusicSFX(audio.pickup);
            Rewarded?.Invoke();
        }
    }
}
