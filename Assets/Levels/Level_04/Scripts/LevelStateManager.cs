using System;
using UnityEngine;

namespace Levels.Level4
{
    public sealed class LevelStateManager : MonoBehaviour
    {
        private enum Progress { FindFirst, PlaceFirst, FindSecond, PlaceSecond, Exit, Complete }
        public MiraController mira;
        public Inventory inventory;
        public LoopManager loop;
        public Pickup watch, first, second;
        public DoorSlot slotA;
        public ExitDoor door;
        public VariantSwitcher artRoom, cageRoom;
        public HeavyStatue statue;
        public Transform plate, exitPoint;

        private Progress progress;
        private Vector2 checkpoint;
        private bool cageHintGiven;
        private PressurePlate cagePlate;
        public event Action Updated;
        public event Action CageHintRequested;

        private void Start() { if (mira && mira.Body) checkpoint = mira.Body.position; }
        private void OnEnable()
        {
            if (inventory) inventory.Changed += Notify;
            if (loop) loop.LoopCompleted += OnLoop;
            if (first) first.Collected += OnFirst;
            if (second) second.Collected += OnSecond;
            if (second && second.cage)
            {
                cagePlate = second.cage.plate;
                if (cagePlate) cagePlate.ReleasedByMira += OnCageDropped;
            }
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
            if (cagePlate) cagePlate.ReleasedByMira -= OnCageDropped;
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
        private void OnCageDropped()
        {
            if (progress != Progress.FindSecond || cageHintGiven || !second || !second.cage || !second.cage.isActiveAndEnabled) return;
            cageHintGiven = true;
            CageHintRequested?.Invoke();
        }

        private void OnDoor() => Advance(Progress.Exit);
        private void OnReward() => Advance(Progress.Complete);
        private void OnArt() { if (statue) statue.StartStage(); }

        private void OnSlotA()
        {
            Advance(Progress.FindSecond);
            if (artRoom) artRoom.QueueSecondVariant();
            if (cageRoom) cageRoom.ApplySecondVariant();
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
                        if (!loop || loop.LoopCount == 0) return "Walk forward through the corridor loop.";
                        return "Activate the watch away from the cabinet, then approach and take Fragment I.";
                    case Progress.PlaceFirst: return "Place Fragment I in the exit frame.";
                    case Progress.FindSecond: return "Find a way to keep the cage open for Fragment II. Hold R to queue a statue reset.";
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
                    case Progress.FindFirst:
                        if (inventory && inventory.Watch)
                        {
                            if (first) return first.transform;
                            return null;
                        }
                        if (watch) return watch.transform;
                        return null;
                    case Progress.PlaceFirst:
                    case Progress.PlaceSecond:
                        if (slotA) return slotA.transform;
                        return null;
                    case Progress.FindSecond: return plate;
                    case Progress.Exit: return exitPoint;
                    default: return null;
                }
            }
        }
    }
}
