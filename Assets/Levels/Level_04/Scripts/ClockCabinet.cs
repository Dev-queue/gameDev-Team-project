using UnityEngine;

namespace Levels.Level4
{
    public sealed class ClockCabinet : MonoBehaviour
    {
        public Animator cabinet, clocks;
        public SnapRangeSensor range;
        public LoopManager loop;
        public PocketWatch watch;
        public Transform target;
        [SerializeField] private AudioClip clockTick;
        public bool Open { get; private set; }
        private bool retired, activatedOutOfRange;
        private AudioSource tickingSource;

        private bool FreezeHoldsCabinetOpen => activatedOutOfRange && watch && watch.Frozen;
        public bool CanTakeFragment => Open && FreezeHoldsCabinetOpen;

        private void OnEnable()
        {
            if (watch) watch.Activated += CheckWatchDistance;
        }

        private void OnDisable()
        {
            if (watch) watch.Activated -= CheckWatchDistance;
            activatedOutOfRange = false;
            if (tickingSource) tickingSource.Stop();
        }

        private void CheckWatchDistance()
        {
            activatedOutOfRange = range && target && !range.Sample(target.position);
        }

        public void Retire()
        {
            retired = true;
            if (!cabinet) return;
            cabinet.ResetTrigger("Open");
            cabinet.ResetTrigger("Snap");
            cabinet.SetTrigger("Collected");
        }

        private void LateUpdate()
        {
            var playerRoom = loop && target ? loop.RoomAt(target.position.x) : null;
            bool shouldTick = clockTick && playerRoom && transform.IsChildOf(playerRoom.Room) &&
                (!watch || !watch.Frozen);
            if (!shouldTick)
            {
                if (tickingSource && tickingSource.isPlaying) tickingSource.Stop();
                return;
            }

            if (!tickingSource)
            {
                tickingSource = gameObject.AddComponent<AudioSource>();
                tickingSource.playOnAwake = false;
                tickingSource.loop = true;
                tickingSource.clip = clockTick;
                tickingSource.mute = AudioManager.SfxMuted; // the game's Sound Effects setting
            }

            if (!tickingSource.isPlaying) tickingSource.Play();
        }

        private void Update()
        {
            bool frozen = watch && watch.Frozen;
            if (clocks) clocks.SetBool("Frozen", frozen);
            if (cabinet) cabinet.SetBool("Frozen", !retired && FreezeHoldsCabinetOpen);
            if (retired || (loop && loop.LoopCount < 1)) return;

            bool playerInRange = range && target && range.Sample(target.position);
            bool open = FreezeHoldsCabinetOpen || !playerInRange;
            if (open == Open) return;

            Open = open;
            var audio = AudioManager.Instance;
            if (audio) audio.PlayMusicSFX(open ? audio.cabinetOpen : audio.cabinetClose);
            if (!cabinet) return;

            if (open)
            {
                cabinet.ResetTrigger("Snap");
                cabinet.SetTrigger("Open");
            }
            else
            {
                cabinet.ResetTrigger("Open");
                cabinet.SetTrigger("Snap");
            }
        }
    }
}
