using Distorted.Hints;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level6
{
    internal static class StreetCombatHints
    {
        private static void Subscribe()
        {
            SceneManager.sceneLoaded -= SetUp;
            SceneManager.sceneLoaded += SetUp;
        }

        private static void SetUp(Scene scene, LoadSceneMode mode)
        {
            if (scene.path != AccidentStreetAudio.ScenePath)
                return;

            DistortedHintHud hud = Object.FindObjectOfType<DistortedHintHud>();
#if UNITY_EDITOR
            if (hud == null)
            {
                const string Path = "Assets/Shared/UI/Gaming System/Distorted-Hint/Prefabs/Distorted Hint HUD.prefab";
                GameObject prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(Path);
                if (prefab != null)
                    hud = ((GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, scene))
                        .GetComponent<DistortedHintHud>();
            }
#endif
            if (hud == null)
                return;

            AddHint(scene, "Teddy_Pedestal", "Press E beside both blue teddy marks. Stay near the pedestal and press R when Reflect now appears.");
            AddHint(scene, "Music_Box_Stand", "Press E to place the music box. Listen for its melody, then press R at the attack flash.");
            AddHint(scene, "Overturned_Crashed_Car", "Press Q inside the marked lane to use the watch. Step outside, then press R at the flash.",
                "Look for the star from the photograph. Stand near the star copy and press R at the attack flash.");
        }

        private static void AddHint(Scene scene, string anchorName, string hint, params string[] pages)
        {
            GameObject anchor = GameObject.Find(anchorName);
            if (anchor == null || anchor.scene != scene)
                return;

            GameObject areaObject = new GameObject(anchorName + " Hint", typeof(BoxCollider2D));
            SceneManager.MoveGameObjectToScene(areaObject, scene);
            areaObject.transform.position = anchor.transform.position;
            BoxCollider2D box = areaObject.GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(anchorName == "Overturned_Crashed_Car" ? 21f : 7f, 10f);
            if (anchorName == "Overturned_Crashed_Car")
                box.offset = Vector2.left * 6f;

            DistortedHintArea area = areaObject.AddComponent<DistortedHintArea>();
            area.hintText = hint;
            area.additionalPages = pages;
        }
    }
}
