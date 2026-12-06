using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level4
{
    public sealed class SceneTransitionTrigger : MonoBehaviour
    {
        [SerializeField] private ExitDoor exitDoor;
        [SerializeField] private FightHealth health;
        [SerializeField] private Inventory inventory, arrivalInventory;
        [SerializeField] private string scenePath = "Assets/Levels/Level_04/Scenes/EndlessHouse_MirrorHall.unity";
        private bool loading;

        private void Awake()
        {
            if (arrivalInventory) arrivalInventory.Add(LevelItem.HandMirror);
        }

        private void OnEnable()
        {
            if (exitDoor) exitDoor.Rewarded += Enter;
            if (health) health.Depleted += Enter;
        }

        private void OnDisable()
        {
            if (exitDoor) exitDoor.Rewarded -= Enter;
            if (health) health.Depleted -= Enter;
        }

        public void Enter()
        {
            if (loading || (exitDoor && (!inventory || !inventory.Has(LevelItem.HandMirror)))) return;
            loading = true;
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(scenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadSceneAsync(scenePath);
#endif
        }
    }
}
