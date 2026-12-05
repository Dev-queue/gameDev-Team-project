using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class LevelStateManager : MonoBehaviour
    {
        private enum Progress { FindFirst, PlaceFirst, FindSecond, PlaceSecond, Exit, Complete }
        [SerializeField] private MiraController mira;
        [SerializeField] private Inventory inventory;
        [SerializeField] private LoopManager loop;
        [SerializeField] private Pickup watch, first, second;
        [SerializeField] private DoorSlot slotA;
        [SerializeField] private ExitDoor door;
        [SerializeField] private VariantSwitcher artRoom, cageRoom;
        [SerializeField] private HeavyStatue statue;
        [SerializeField] private Transform plate, exitPoint;

        private Progress progress;
        private Vector2 checkpoint;
        public event Action Updated;

        private void Start() { if (mira && mira.Body) checkpoint = mira.Body.position; }
        private void OnEnable()
        {
            if (inventory) inventory.Changed += Notify;
            if (loop) loop.LoopCompleted += OnLoop;
            if (first) first.Collected += OnFirst;
            if (second) second.Collected += OnSecond;
            if (slotA) slotA.Filled += OnSlotA;
            if (door) { door.Opened += OnDoor; door.Rewarded += OnReward; }
            if (artRoom) artRoom.Swapped += OnArt;
        }

        private void OnDisable()
        {
            if (inventory) inventory.Changed -= Notify;
            if (loop) loop.LoopCompleted -= OnLoop;
            if (first) first.Collected -= OnFirst;
            if (second) second.Collected -= OnSecond;
            if (slotA) slotA.Filled -= OnSlotA;
            if (door) { door.Opened -= OnDoor; door.Rewarded -= OnReward; }
            if (artRoom) artRoom.Swapped -= OnArt;
        }

        private void Update()
        {
            if (mira && mira.Body && mira.Body.position.y < -6f) mira.Respawn(new Vector2(checkpoint.x,mira.GroundClearance));
        }

        private void Notify() => Updated?.Invoke();
        private void OnLoop(int count) => Notify();
        private void OnFirst() => Advance(Progress.PlaceFirst);
        private void OnSecond() => Advance(Progress.PlaceSecond);
        private void OnDoor() => Advance(Progress.Exit);
        private void OnReward() => Advance(Progress.Complete);
        private void OnArt() { if (statue) statue.StartStage(); }

        private void OnSlotA()
        {
            Advance(Progress.FindSecond);
            if (artRoom) artRoom.QueueSecondVariant();
            if (cageRoom) cageRoom.QueueSecondVariant();
        }

        private void Advance(Progress next)
        {
            if (next <= progress) return;
            progress = next;
            if (mira && mira.Body) checkpoint = mira.Body.position;
            Notify();
        }

        public string Objective
        {
            get
            {
                switch (progress)
                {
                    case Progress.FindFirst:
                        if (!inventory || !inventory.Watch) return "Find the Pocket Watch in the third room.";
                        return !loop || loop.LoopCount == 0 ? "Walk forward through the corridor loop." : "Freeze time at the cabinet and take Fragment I.";
                    case Progress.PlaceFirst: return "Place Fragment I in the exit frame.";
                    case Progress.FindSecond: return "Push the statue onto the plate and take Fragment II. Hold R to queue a statue reset.";
                    case Progress.PlaceSecond: return "Place Fragment II in the exit frame.";
                    case Progress.Exit: return "Walk through the open exit.";
                    default: return "Cracked Hand Mirror collected.";
                }
            }
        }

        public Transform HintTarget
        {
            get
            {
                switch (progress)
                {
                    case Progress.FindFirst: return inventory && inventory.Watch ? (first ? first.transform : null) : (watch ? watch.transform : null);
                    case Progress.PlaceFirst:
                    case Progress.PlaceSecond: return slotA ? slotA.transform : null;
                    case Progress.FindSecond: return plate;
                    case Progress.Exit: return exitPoint;
                    default: return null;
                }
            }
        }
    }
}
