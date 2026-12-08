using Distorted.Hints;
using Distorted.SystemUI;
using UnityEditor;
using UnityEngine;
using static Levels.Level3.SchoolSceneSetup;
using Goal = Levels.Level3.PlaygroundStory.Goal;

namespace Levels.Level3
{
    // The shared tool HUD (heartgun, pocket watch) and the Watcher's hints (the owl button):
    // each hint area only offers its hint while it fits Mira's current goal.
    public static partial class PlaygroundSceneSetup
    {
        const string HintFolder = "Assets/Shared/UI/Gaming System/Distorted-Hint/Prefabs/";

        static void BuildToolsAndHints(PlaygroundStory story)
        {
            GameObject toolPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DistortedToolPrefab.Prefab);
            GameObject tools;
            if (toolPrefab) tools = (GameObject)PrefabUtility.InstantiatePrefab(toolPrefab, story.transform);
            else
            {
                tools = DistortedToolPrefab.Build();
                tools.transform.SetParent(story.transform, false);
            }
            story.tools = tools.GetComponent<DistortedToolHud>();

            var hud = (GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(HintFolder + "Distorted Hint HUD.prefab"), story.transform);
            story.hintHud = hud.GetComponent<DistortedHintHud>();
            story.hintHud.echo = story.echo;
            PlaceOwlButton(story.hintHud);
            PrefabUtility.RecordPrefabInstancePropertyModifications(story.hintHud);
            GameObject areaPrefab = Asset<GameObject>(HintFolder + "Hint Area.prefab");
            var group = new GameObject("Hint Areas").transform;
            group.SetParent(story.transform, false);

            void Zone(string name, float x, float width, Goal first, Goal last, string words, params string[] pages)
            {
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(areaPrefab, group);
                obj.name = name;
                obj.transform.position = new Vector3(x, Floor + 2f, 0f);
                obj.GetComponent<BoxCollider2D>().size = new Vector2(width, 10f);
                var area = obj.GetComponent<DistortedHintArea>();
                area.hintText = words;
                area.additionalPages = pages;
                area.available = false;
                var window = obj.AddComponent<PlaygroundHintWindow>();
                window.story = story;
                window.area = area;
                window.first = first;
                window.last = last;
                PrefabUtility.RecordPrefabInstancePropertyModifications(area);
                PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);
                PrefabUtility.RecordPrefabInstancePropertyModifications(obj.GetComponent<BoxCollider2D>());
            }

            Zone("Swings", -9f, 18f, Goal.FindKey, Goal.PlayMusicBox,
                "The swing that keeps moving hurts. Walk past when it swings away from you.",
                "The Forgotten is slow, but near it you are slowed too, and if it touches you it catches you. Keep moving.");
            Zone("Pond", 10f, 14f, Goal.FindKey, Goal.FindKey,
                "Something is shining on the broken ledge above the pond. Jump onto the stone first, then up. Don't touch the water.");
            Zone("Music Box", 20f, 6f, Goal.FindKey, Goal.BalanceSeesaw,
                "The music box is missing its winding key and its mechanism.");
            Zone("Seesaw", 33f, 14f, Goal.FindKey, Goal.BalanceSeesaw,
                "One side of the seesaw is heavier. Collect the two sparkly heavy objects, then press E at the seesaw to put them on the raised side.",
                "Mud slows you down. Jump over it.");
            Zone("Wires", 49f, 10f, Goal.FindKey, Goal.PlayMusicBox,
                "Live wires lie on the path. Jump over them.");
            Zone("Music Box Stand", 60.5f, 10f, Goal.FindKey, Goal.PlayMusicBox,
                "With the music box, its key and its mechanism, press E at this stand to repair the box, then E again to play it. Its melody makes the Forgotten retreat.");
            Zone("Code In Blood", 82f, 12f, Goal.EnterCode, Goal.EnterCode,
                "The Echo said to memorize the number. It is written in blood: 19/09/2016.");
            Zone("School Doors", 92f, 8f, Goal.PlayMusicBox, Goal.EnterSchool,
                "Press E at the doors and type the date written in blood near the entrance.",
                "If the Forgotten is still following you, play the music box on its stand first.");
        }
    }
}
