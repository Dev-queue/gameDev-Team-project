using System;
using UnityEditor;
using UnityEngine;
using Distorted.SystemUI;

namespace Levels.Level3
{
    static class PlaygroundToolsSetup
    {
        public static void Connect(PlaygroundStory story)
        {
            if (story.tools) return;
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DistortedToolPrefab.Prefab);
            GameObject hud;
            if (prefab) hud = (GameObject)PrefabUtility.InstantiatePrefab(prefab, story.transform);
            else
            {
                hud = DistortedToolPrefab.Build();
                hud.transform.SetParent(story.transform, false);
            }
            story.tools = hud.GetComponent<DistortedToolHud>();
            story.BindTools();
            var plane = new GameObject("Paper Airplane");
            plane.transform.SetParent(story.transform, false);
            plane.transform.position = new Vector3(48.5f, -6.45f, 0f);
            var art = plane.AddComponent<SpriteRenderer>();
            art.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Shared/UI/Gaming System/Distorted-Tool-HUD/Distorted-Tool-HUD/Icons/Paper-Airplane.png");
            if (art.sprite) plane.transform.localScale = Vector3.one * (0.8f / art.sprite.bounds.size.x);
            art.sortingLayerName = "Foreground";
            art.sortingOrder = 8;
            var trigger = plane.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.6f, 3f) / plane.transform.localScale.x;
            var spot = plane.AddComponent<PlaygroundSpot>();
            spot.story = story;
            spot.kind = PlaygroundSpot.Kind.Item;
            spot.label = "Paper Airplane";
            Array.Resize(ref story.spots, story.spots.Length + 1);
            story.spots[story.spots.Length - 1] = spot;
            story.shotArt = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Levels/Level_03/Art/PlaygroundEnvironment/Interactables/02_Heart_Bullet.png");
        }
    }
}
