using UnityEngine;

namespace Levels.Level5
{
    public class PatientRunTrigger : MonoBehaviour
    {
        public GameObject patient;
        public Animator patientAnimator;
        public Transform doorTarget;
        public PlayerControl mira;
        public GameObject wardMist;
        [SerializeField] private SpriteRenderer seatedPose;
        [SerializeField] private SpriteRenderer standingPose;
        [SerializeField, Min(0.01f)] private float standBlendSeconds = 0.22f;
        [SerializeField, Min(0.01f)] private float animationReferenceSpeed = 4.5f;
        [Min(0.01f)] public float patientRunSpeed = 3.6f;

        public bool HasReachedDoor { get; private set; }
        private bool running;
        private bool runRequested;
        private bool movementStarted;
        private float blendElapsed;
        private Color seatedColor;
        private Color standingColor;

        public void BeginRun()
        {
            if (running || HasReachedDoor || (wardMist != null && wardMist.activeInHierarchy)) return;
            if (patient == null || patientAnimator == null || doorTarget == null || mira == null ||
                seatedPose == null || standingPose == null)
            {
                Debug.LogWarning("Assign the Patient, his poses, the door target and Mira.", this);
                return;
            }

            running = true;
            seatedColor = seatedPose.color;
            standingColor = standingPose.color;
            standingPose.flipX = doorTarget.position.x < patient.transform.position.x;
            SetAlpha(standingPose, standingColor, 0f);
            patient.SetActive(true);
            patientAnimator.speed = patientRunSpeed / animationReferenceSpeed;
        }

        private void Update()
        {
            if (!running) return;

            if (!runRequested)
            {
                blendElapsed += Time.deltaTime;
                float blend = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(blendElapsed / standBlendSeconds));
                SetAlpha(seatedPose, seatedColor, 1f - blend);
                SetAlpha(standingPose, standingColor, blend);
                if (blend < 1f) return;
                seatedPose.gameObject.SetActive(false);
                patientAnimator.SetBool("RunAway", true);
                runRequested = true;
                return;
            }

            if (!movementStarted)
            {
                if (!patientAnimator.GetCurrentAnimatorStateInfo(0).IsName("PatientRunning")) return;
                movementStarted = true;
                mira.StartChase();
            }

            Vector3 position = patient.transform.position;
            position.x = Mathf.MoveTowards(position.x, doorTarget.position.x, patientRunSpeed * Time.deltaTime);
            patient.transform.position = position;
            if (!Mathf.Approximately(position.x, doorTarget.position.x)) return;
            running = false;
            HasReachedDoor = true;
            patient.SetActive(false);
            mira.EndChase();
        }

        private static void SetAlpha(SpriteRenderer sprite, Color original, float alpha)
        {
            original.a *= alpha;
            sprite.color = original;
        }

        private void OnDisable()
        {
            if (running && mira != null) mira.EndChase();
        }
    }
}