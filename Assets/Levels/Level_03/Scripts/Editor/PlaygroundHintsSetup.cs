using UnityEditor;
using UnityEngine;
using Distorted.Hints;
using Stage = Levels.Level3.PlaygroundStory.Stage;

namespace Levels.Level3
{
    static class PlaygroundHintsSetup
    {
        const string Prefabs = "Assets/Shared/UI/Gaming System/Distorted-Hint/Prefabs/";

        public static void Connect(PlaygroundStory story)
        {
            if (story.hintHud) return;
            GameObject hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "Distorted Hint HUD.prefab");
            GameObject areaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "Hint Area.prefab");
            if (!hudPrefab || !areaPrefab) return;
            var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, story.transform);
            story.hintHud = hud.GetComponent<DistortedHintHud>();
            story.hintHud.echo = story.echo;
            var group = new GameObject("Hint Areas").transform;
            group.SetParent(story.transform, false);

            void Zone(string name, float x, float width, Stage first, Stage last, string words, params string[] pages)
            {
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(areaPrefab, group);
                obj.name = name;
                obj.transform.position = new Vector3(x, -5, 0);
                obj.GetComponent<BoxCollider2D>().size = new Vector2(width, 10);
                var area = obj.GetComponent<DistortedHintArea>();
                area.hintText = words;
                area.additionalPages = pages;
                var gate = obj.AddComponent<PlaygroundHintWindow>();
                gate.story = story;
                gate.area = area;
                gate.first = first;
                gate.last = last;
                area.available = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(area);
                PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);
                PrefabUtility.RecordPrefabInstancePropertyModifications(obj.GetComponent<BoxCollider2D>());
            }

            Zone("Swing", -3, 12, Stage.Explore, Stage.Code, "Escape to the school, but memorize the number.");
            Zone("Winding Key", 8.8f, 7, Stage.Explore, Stage.Explore, "Search the broken ground for the music box key.");
            Zone("Seesaw Before Key", 25, 10, Stage.Explore, Stage.Explore, "Find the winding key first.");
            Zone("Balance the Seesaw", 24, 13, Stage.Balance, Stage.Balance, "Two heavy objects could balance the seesaw.", "Place them on the raised end of the plank.");
            Zone("Mechanism", 29, 7, Stage.Mechanism, Stage.Mechanism, "Look beneath the balanced plank for the mechanism.");
            Zone("Broken Music Box", 32, 6, Stage.Explore, Stage.Mechanism, "Two pieces are missing: a winding key and a mechanism.");
            Zone("Repair the Box", 32, 7, Stage.Repair, Stage.Repair, "Fit both pieces into the broken music box.");
            Zone("Music Box Stand", 65, 7, Stage.Explore, Stage.Stand, "The repaired music box belongs on this stand.");
            Zone("Birthday Clue", 77, 8, Stage.Clue, Stage.Code, "Read the writing by the entrance. Remember the twins' birthday.");
            Zone("School Lock", 81, 5, Stage.Explore, Stage.Code, "The lock needs a date.", "Look for the birthday near the school entrance.");
            PrefabUtility.RecordPrefabInstancePropertyModifications(story.hintHud);
        }
    }
}
