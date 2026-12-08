using UnityEngine;
using UnityEngine.SceneManagement;

namespace Distorted.SystemUI
{
    // Loads the next level when Mira walks into this trigger.
    // Put it on an object with a trigger Collider2D, drag Mira into "player"
    // and set "scenePath" (for example Assets/Levels/Level_05/Scenes/Level05_Reception.unity).
    public sealed class LevelExitTrigger : MonoBehaviour
    {
        public Transform player;
        public string scenePath;
        private bool loading;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (loading || !player) return;
            Transform touched = other.attachedRigidbody ? other.attachedRigidbody.transform : other.transform;
            if (touched != player && !touched.IsChildOf(player) && !player.IsChildOf(touched)) return;
            Load();
        }

        public void Load()
        {
            if (loading || string.IsNullOrEmpty(scenePath)) return;
            loading = true;
            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded(scenePath))
                SceneManager.LoadScene(scenePath);
#if UNITY_EDITOR
            else
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                    scenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            else
                Debug.LogError("Scene is missing from Build Settings: " + scenePath, this);
#endif
        }
    }
}
