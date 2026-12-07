using UnityEngine;
using UnityEngine.Events;

namespace Levels.Level5
{
    public class EnemyChase : MonoBehaviour
    {
        public PlayerControl player;
        public float chaseSpeed = 3f;
        public bool startChasingOnStart;
        public bool slowPlayerOnContact;
        public UnityEvent onCatchPlayer;

        private bool chasing;

        void Start()
        {
            if (startChasingOnStart)
            {
                StartChasing();
            }
        }

        void Update()
        {
            if (!chasing || player == null)
            {
                return;
            }

            Vector3 position = transform.position;

            position.x = Mathf.MoveTowards(
                position.x,
                player.transform.position.x,
                chaseSpeed * Time.deltaTime
            );

            transform.position = position;
        }

        public void StartChasing()
        {
            if (player == null)
            {
                return;
            }

            chasing = true;
            player.StartChase();
        }

        public void StopChasing()
        {
            if (!chasing)
            {
                return;
            }

            chasing = false;

            if (player != null)
            {
                player.SetEnemySlow(this, false);
                player.EndChase();
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!chasing || player == null || !other.CompareTag("Player"))
            {
                return;
            }

            if (slowPlayerOnContact)
            {
                player.SetEnemySlow(this, true);
            }
            else
            {
                StopChasing();
                onCatchPlayer?.Invoke();
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (player != null && other.CompareTag("Player"))
            {
                player.SetEnemySlow(this, false);
            }
        }

        void OnDisable()
        {
            StopChasing();
        }
    }
}
