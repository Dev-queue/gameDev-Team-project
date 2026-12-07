using System;
using UnityEngine;

namespace Levels.Level4
{
    public abstract class MiraState
    {
        public virtual bool Airborne => false;
        public virtual bool Pushing => false;
        public virtual float HorizontalSpeed(float walk, float push) => walk;
    }

    public sealed class MiraIdle : MiraState
    {
        public override float HorizontalSpeed(float walk, float push) => 0;
    }

    public sealed class MiraWalk : MiraState { }

    public sealed class MiraJumpFall : MiraState
    {
        public override bool Airborne => true;
    }

    public sealed class MiraPush : MiraState
    {
        public override bool Pushing => true;
        public override float HorizontalSpeed(float walk, float push) => push;
    }

    public sealed class MiraMovement
    {
        private readonly MiraState idle = new MiraIdle(), walk = new MiraWalk(), air = new MiraJumpFall(), push = new MiraPush();
        public MiraState Current { get; private set; } = new MiraIdle();

        public MiraState Select(bool grounded, bool moving, bool pushing)
        {
            if (!grounded) Current = air;
            else if (!moving) Current = idle;
            else if (pushing) Current = push;
            else Current = walk;
            return Current;
        }
    }
}
