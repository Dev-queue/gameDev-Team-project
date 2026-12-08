using Distorted.SystemUI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level3
{
    // Static values survive a scene load (Lab 7 used a static score the same way).
    // The playground saves Mira's tools here before she walks into the school.
    public static class Level3Progress
    {
        public const string PlaygroundScene = "Assets/Levels/Level_03/Scenes/Level3Playground.unity";
        public const string SchoolScene = "Assets/Levels/Level_03/Scenes/Level3School.unity";
        public const string MainMenuScene = "Assets/Shared/Scenes/MainMenu.unity";
        public const string Level4Scene = "Assets/Levels/Level_04/Scenes/EndlessHouse_Part1.unity";

        public static bool carried;
        public static bool hasHeartgun, hasWatch;
        public static int ammo, airplanes;

        public static void Save(DistortedToolHud tools)
        {
            if (!tools) return;
            carried = true;
            hasHeartgun = tools.hasHeartgun;
            hasWatch = tools.hasWatch;
            ammo = tools.ammo;
            airplanes = tools.airplanes;
        }

        // When the school is played on its own (for testing), Mira gets the
        // playground tools so the chase can still be tried.
        public static void Apply(DistortedToolHud tools)
        {
            if (!tools) return;
            tools.hasHeartgun = carried ? hasHeartgun : true;
            tools.hasWatch = carried ? hasWatch : true;
            tools.ammo = carried ? ammo : 1;
            tools.airplanes = carried ? airplanes : 0;
        }

        public static void LoadScene(string path)
        {
            if (string.IsNullOrEmpty(path)) path = MainMenuScene;
            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded(path))
            {
                SceneManager.LoadScene(path);
                return;
            }
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Debug.LogError("Scene is missing from Build Settings: " + path);
#endif
        }
    }
}
