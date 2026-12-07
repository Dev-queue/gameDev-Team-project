using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Levels.Level4
{
    public sealed class DoppelgangerController : MonoBehaviour
    {
        private enum Phase { Waiting, Intro, Telegraph, Flight, MissedFlight, Reflection, Recovery, Victory, Finished }
        public WallSealer walls;
        public DoppelgangerCopySpawner copies;
        public HandMirrorAimer aim;
        public QTEBar bar;
        public FightHealth health;
        public AttackProjectile projectile;
        [SerializeField] private AudioClip fightMusic;
        public Transform mira;
        public TMP_Text objective;
        public GameObject endTrigger;
        [SerializeField] private Image bossHeartStrip;
        [SerializeField] private Sprite[] bossHeartStates;
        public float[] telegraph = { 1.65f, 1.2f, .85f }, flight = { 1.65f, 1.27f, 1f };
        [Min(1)] public int roundsToWin = 10;

        private Phase phase;
        private MiraAnimatorBridge miraFacing;
        private int real, hits;
        private float next, flightStarted, flightDuration;

        private void OnEnable()
        {
            walls.Sealed += StartFight;
            bar.Resolved += Resolve;
            aim.SelectionChanged += ShowRound;
        }

        private void OnDisable()
        {
            walls.Sealed -= StartFight;
            bar.Resolved -= Resolve;
            aim.SelectionChanged -= ShowRound;
        }

        private void StartFight()
        {
            if (copies.Slots.Length < 2) return;

            var audio = AudioManager.Instance;
            if (audio)
            {
                if (fightMusic) audio.PlayMusic(fightMusic);
                else audio.StopMusic();
            }

            miraFacing = mira.GetComponentInChildren<MiraAnimatorBridge>();
            real = Random.Range(0, copies.Slots.Length);
            copies.MoveTo(real, mira.position.x);
            aim.Begin(copies.Slots);
            aim.Identify(real);
            bar.Show();
            if (bossHeartStrip) bossHeartStrip.gameObject.SetActive(true);
            RefreshBossHearts();
            ShowRound();
            Schedule(Phase.Intro, 1.8f);
        }

        private void Update()
        {
            if (phase == Phase.Flight || phase == Phase.MissedFlight)
                projectile.Progress(Mathf.Clamp01((Time.time - flightStarted) / flightDuration));
            if (phase == Phase.Reflection) projectile.Progress(1f - Mathf.Clamp01((next - Time.time) / .25f));
            if (Time.time < next) return;
            switch (phase)
            {
                case Phase.Intro:
                case Phase.Recovery:
                    if (!bar.Accepting) return;
                    bar.Prepare(hits);
                    float windup = RoundTiming(telegraph, 1.65f);
                    copies.AttackSpeed(1.65f / windup);
                    copies.Signal("Attack");
                    Schedule(Phase.Telegraph, windup);
                    break;
                case Phase.Telegraph:
                    if (!bar.Accepting) return;
                    projectile.Begin(copies.Position + Vector3.up * .7f, mira.position);
                    flightStarted = Time.time;
                    flightDuration = RoundTiming(flight, 1.65f);
                    bar.Begin(flightDuration);
                    phase = Phase.Flight;
                    break;
                case Phase.MissedFlight:
                    projectile.Hide();
                    if (!health.LoseHeart()) return;
                    Schedule(Phase.Recovery, .55f);
                    break;
                case Phase.Reflection:
                    projectile.Hide();
                    hits++;
                    RefreshBossHearts();
                    if (hits >= roundsToWin)
                    {
                        aim.End();
                        bar.Disarm();
                        copies.Shatter();
                        Schedule(Phase.Victory, 1.6f);
                        break;
                    }
                    real = (real + Random.Range(1, copies.Slots.Length)) % copies.Slots.Length;
                    copies.MoveTo(real, mira.position.x);
                    aim.Identify(real);
                    ShowRound();
                    Schedule(Phase.Recovery, .85f);
                    break;
                case Phase.Victory:
                    walls.Open();
                    endTrigger.SetActive(true);
                    objective.text = "Leave the Mirror Hall.";
                    var audio = AudioManager.Instance;
                    if (audio)
                    {
                        audio.StopMusic();
                        audio.PlayMusicSFX(audio.completion);
                    }
                    phase = Phase.Finished;
                    break;
            }
        }

        private void RefreshBossHearts()
        {
            if (!bossHeartStrip || bossHeartStates == null || bossHeartStates.Length < 4) return;
            int total = Mathf.Max(1, roundsToWin);
            int remaining = Mathf.CeilToInt(3f * Mathf.Max(0, total - hits) / total);
            bossHeartStrip.sprite = bossHeartStates[remaining];
        }

        private float RoundTiming(float[] timings, float fallback)
        {
            if (timings == null || timings.Length == 0) return fallback;
            return timings[Mathf.Min(hits, timings.Length - 1)];
        }

        private void ShowRound()
        {
            if (miraFacing)
            {
                var mirror = copies.Slots[aim.SelectedMirror];
                miraFacing.Face(mirror.transform.position.x - mira.position.x);
            }
            objective.text = $"Target: Mirror {real + 1}   |   Aim: Mirror {aim.SelectedMirror + 1}   |   Round {hits + 1}/{roundsToWin}";
        }

        private void Resolve(bool perfect)
        {
            if (phase != Phase.Flight) return;
            if (perfect && aim.AimedAtReal)
            {
                if (miraFacing && miraFacing.animator) miraFacing.animator.SetTrigger("Reflect");
                projectile.Begin(mira.position, copies.Position + Vector3.up * .7f);
                Schedule(Phase.Reflection, .25f);
                return;
            }
            if (bar.Accepting) bar.label.text = "Missed";
            phase = Phase.MissedFlight;
            next = flightStarted + flightDuration;
        }

        private void Schedule(Phase state, float delay)
        {
            phase = state;
            next = Time.time + delay;
        }
    }
}
