using UnityEngine;
using TMPro;

namespace Levels.Level4
{
    public sealed class DoppelgangerController : MonoBehaviour
    {
        private enum Phase { Waiting, Intro, Telegraph, Flight, Reflection, Recovery, Victory, Finished }
        [SerializeField] private WallSealer walls;
        [SerializeField] private DoppelgangerCopySpawner copies;
        [SerializeField] private HandMirrorAimer aim;
        [SerializeField] private QTEBar bar;
        [SerializeField] private FightHealth health;
        [SerializeField] private AttackProjectile projectile;
        [SerializeField] private Transform mira;
        [SerializeField] private TMP_Text objective;
        [SerializeField] private GameObject endTrigger;
        [SerializeField] private MirrorReflection[] reflections;
        [SerializeField] private float[] telegraph = { 1.65f, 1.2f, .85f }, flight = { 1.65f, 1.27f, 1f };
        private Phase phase;
        private int real, hits;
        private float next;

        private void OnEnable()
        {
            walls.Sealed += StartFight;
            bar.Resolved += Resolve;
        }

        private void OnDisable()
        {
            walls.Sealed -= StartFight;
            bar.Resolved -= Resolve;
        }

        private void StartFight()
        {
            if (copies.Slots.Length < 2) return;

            real = Random.Range(0, copies.Slots.Length);
            copies.MoveTo(real);
            aim.Begin(copies.Slots);
            aim.Identify(real);
            bar.enabled = true;
            foreach (var reflection in reflections) reflection.EndExploration();
            objective.text = "Aim at the Doppelgänger.";
            Schedule(Phase.Intro, 1.8f);
        }

        private void Update()
        {
            if (phase == Phase.Flight) projectile.Progress(bar.Progress);
            if (phase == Phase.Reflection) projectile.Progress(1f - Mathf.Clamp01((next - Time.time) / .25f));
            if (Time.time < next) return;
            switch (phase)
            {
                case Phase.Intro:
                case Phase.Recovery:
                    if (!bar.Accepting) return;
                    copies.AttackSpeed(1.65f / telegraph[hits]);
                    copies.Signal("Attack");
                    Schedule(Phase.Telegraph, telegraph[hits]);
                    break;
                case Phase.Telegraph:
                    if (!bar.Accepting) return;
                    projectile.Begin(copies.Position + Vector3.up * .7f, mira.position);
                    bar.Begin(flight[hits]);
                    phase = Phase.Flight;
                    break;
                case Phase.Reflection:
                    projectile.Hide();
                    copies.Signal("Hit");
                    hits++;
                    if (hits == 3)
                    {
                        aim.End();
                        bar.Disarm();
                        copies.Shatter();
                        Schedule(Phase.Victory, 1.6f);
                        break;
                    }
                    real = (real + Random.Range(1, copies.Slots.Length)) % copies.Slots.Length;
                    copies.MoveTo(real);
                    aim.Identify(real);
                    Schedule(Phase.Recovery, .85f);
                    break;
                case Phase.Victory:
                    walls.Open();
                    endTrigger.SetActive(true);
                    objective.text = "Leave the Mirror Hall.";
                    phase = Phase.Finished;
                    break;
            }
        }

        private void Resolve(bool perfect)
        {
            if (phase != Phase.Flight) return;
            if (perfect && aim.AimedAtReal)
            {
                projectile.Begin(mira.position, copies.Position + Vector3.up * .7f);
                Schedule(Phase.Reflection, .25f);
                return;
            }
            projectile.Hide();
            if (!health.LoseHeart()) return;
            walls.ResetAttempt();
            Schedule(Phase.Recovery, .55f);
        }

        private void Schedule(Phase state, float delay)
        {
            phase = state;
            next = Time.time + delay;
        }
    }
}
