using UnityEngine;

namespace Levels.Level5
{
    public class PatientEscape : MonoBehaviour
    {
        public Transform exitPoint;
        public float runSpeed = 4f;

        private Animator patientAnimator;
        private bool isRunning;

        void Awake()
        {
            patientAnimator = GetComponent<Animator>();
        }

        public void RunAway()
        {
            if (isRunning)
            {
                return;
            }

            patientAnimator.SetTrigger("RunAway");
            isRunning = true;
        }

        void Update()
        {
            if (!isRunning)
            {
                return;
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                exitPoint.position,
                runSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, exitPoint.position) < 0.01f)
            {
                isRunning = false;
                gameObject.SetActive(false);
            }
        }
    }
}
