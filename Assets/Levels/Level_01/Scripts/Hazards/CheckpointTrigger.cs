using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Collider2D))]
    public sealed class CheckpointTrigger : MonoBehaviour
    {
        public string checkpointName = "Stairs";
        public bool showMessage = true;
        public GameObject checkpointGlow;

        private bool fired;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;

            LevelOneProgress.MarkCheckpoint(checkpointName);

            if (fired)
                return;

            fired = true;

            if (checkpointGlow != null)
                checkpointGlow.SetActive(true);

            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayPageTurn();

            if (showMessage && LevelHud.Instance != null)
                LevelHud.Instance.ShowDialogue("Checkpoint: the top of the stairs. I keep everything I am carrying.");
        }
    }
}
