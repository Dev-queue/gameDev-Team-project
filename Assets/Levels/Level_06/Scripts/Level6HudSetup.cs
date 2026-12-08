#if UNITY_EDITOR
using Distorted.SystemUI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level6
{
    internal static class Level6HudSetup
    {
        private const string Menu = "Level 6/Add Shared Gameplay HUD";
        private const string WhiteRoom = "Assets/Levels/Level_06/Scenes/WhiteRoom.unity";

        [MenuItem(Menu, true)]
        private static bool CanAdd()
        {
            string path = SceneManager.GetActiveScene().path;
            return !EditorApplication.isPlayingOrWillChangePlaymode &&
                (path == AccidentStreetAudio.ScenePath || path == WhiteRoom);
        }

        [MenuItem(Menu)]
        private static void Add()
        {
            Scene scene = SceneManager.GetActiveScene();
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.TryGetComponent<GameplayHudPanels>(out _))
                {
                    Selection.activeGameObject = root;
                    return;
                }

            GameplayHudPanels hud = AccidentStreetAudio.GetSharedHud(scene);
            if (hud == null)
            {
                EditorUtility.DisplayDialog("Level 6", "The shared GamePlayHUD prefab is missing.", "OK");
                return;
            }
            Undo.RegisterCreatedObjectUndo(hud.gameObject, "Add Shared Gameplay HUD");
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = hud.gameObject;
        }
    }
}
#endif
