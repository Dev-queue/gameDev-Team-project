using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Levels.Level3
{
    static class PlaygroundRoute
    {
        // Run for both fresh scenes and scenes saved with the earlier playground setup.
        public static void Arrange(PlaygroundStory story)
        {
            BuildRoute(story);
            Transform route = story.transform.Find("Obstacle Route");
            if (route.Find("Ground and Camera Setup")) return;
            var objects = story.gameObject.scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
            GameObject Find(string name) { return objects.First(t => t && t.name == name).gameObject; }

            Camera camera = Find("Main Camera").GetComponent<Camera>();
            CameraFollow follow = camera.GetComponent<CameraFollow>();
            camera.orthographicSize = 4.25f;
            follow.minY = follow.maxY = -4.6f;
            follow.maxX = Mathf.Max(follow.maxX, 83f);
            camera.transform.position = new Vector3(story.playerBody.position.x, follow.minY, camera.transform.position.z);

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Levels/Level_03/Prefabs/07_Main_Walkable_Ground_Platform.prefab");
            Transform terrain = Find("Terrain").transform;
            foreach (BoxCollider2D old in terrain.GetComponentsInChildren<BoxCollider2D>())
            {
                if (!old || old.isTrigger) continue;
                if (PrefabUtility.GetCorrespondingObjectFromSource(old.gameObject) == prefab) continue;
                // Match the old landing surface so gaps and jump heights stay playable.
                Vector3 oldCenter = old.transform.TransformPoint(old.offset);
                Vector3 oldScale = old.transform.lossyScale;
                float oldWidth = Mathf.Abs(old.size.x * oldScale.x);
                float oldTop = oldCenter.y + Mathf.Abs(old.size.y * oldScale.y) * 0.5f;
                GameObject tile = (GameObject)PrefabUtility.InstantiatePrefab(prefab, old.transform.parent);
                tile.name = old.name;
                tile.layer = old.gameObject.layer;
                BoxCollider2D surface = tile.GetComponent<BoxCollider2D>();
                Vector3 scale = tile.transform.localScale;
                scale.x *= oldWidth / Mathf.Abs(surface.size.x * tile.transform.lossyScale.x);
                tile.transform.localScale = scale;
                Vector3 center = tile.transform.TransformPoint(surface.offset);
                float top = center.y + Mathf.Abs(surface.size.y * tile.transform.lossyScale.y) * 0.5f;
                tile.transform.position += new Vector3(oldCenter.x - center.x,
                    oldTop - top, old.transform.position.z - tile.transform.position.z);
                var renderer = tile.GetComponent<SpriteRenderer>();
                renderer.sortingLayerName = "Foreground";
                renderer.sortingOrder = 2;
                Object.DestroyImmediate(old.gameObject);
                PrefabUtility.RecordPrefabInstancePropertyModifications(tile.transform);
                PrefabUtility.RecordPrefabInstancePropertyModifications(tile);
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }

            GroundProp(Find("26_Harmful_Pen"), 35.8f, -7.18f, 1.55f, 0.70f);
            foreach (string name in new[] {"Small mud puddle", "Large mud puddle"})
            {
                GameObject puddle = Find(name);
                float width = name == "Small mud puddle" ? 1.65f : 2.25f;
                GroundProp(puddle.transform.Find("Mud").gameObject, puddle.transform.position.x, -7.19f, width, 0.42f);
            }
            foreach (var spot in story.spots)
            {
                if (spot.kind == PlaygroundSpot.Kind.Key || spot.kind == PlaygroundSpot.Kind.Mechanism ||
                    spot.kind == PlaygroundSpot.Kind.Box || spot.kind == PlaygroundSpot.Kind.Weight)
                    spot.GetComponentInChildren<SpriteRenderer>(true).transform.localScale *= 1.15f;
            }
            new GameObject("Ground and Camera Setup").transform.SetParent(route, false);
        }

        static void BuildRoute(PlaygroundStory story)
        {
            if (story.transform.Find("Obstacle Route")) return;
            var objects = story.gameObject.scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
            GameObject Find(string name) { return objects.First(t => t && t.name == name).gameObject; }
            Transform route = new GameObject("Obstacle Route").transform;
            route.SetParent(story.transform, false);

            GameObject tile = Find("07_Main_Walkable_Ground_Platform");
            foreach (float x in new[] {-9.9f, -3f})
            {
                GameObject ground = Object.Instantiate(tile, tile.transform.parent);
                ground.name = x < -5 ? "Swing Approach" : "Swing Landing";
                ground.transform.position = new Vector3(x, -7.45f, 0);
            }

            int groundLayer = LayerMask.NameToLayer("Ground");
            foreach (BoxCollider2D surface in Find("Terrain").GetComponentsInChildren<BoxCollider2D>())
                if (!surface.isTrigger) surface.gameObject.layer = groundLayer;
            story.movement.WhatIsGround = 1 << groundLayer;

            // Use the low edge of the seat so the hit follows the existing animation.
            SpriteRenderer seat = story.rightSwing.GetComponent<SpriteRenderer>();
            Vector3 bottom = seat.sprite.bounds.center;
            bottom.y = seat.sprite.bounds.min.y;
            var swing = Trigger(route, "Moving swing seat", seat.transform.TransformPoint(bottom), new Vector2(0.85f,0.45f), story);
            swing.transform.SetParent(seat.transform, true);
            swing.kind = PlaygroundObstacle.Kind.Swing;
            swing.message = "The seat caught Mira. Wait for it to swing away.";

            Hazard(Find("Lake Contact"), story, "Mira slipped into the lake. Aim for the stepping platform.");
            Checkpoint(route, story, -8.5f);
            Checkpoint(route, story, 10.4f);
            Checkpoint(route, story, 31f);
            Checkpoint(route, story, 48f);
            Checkpoint(route, story, 64f);

            // The key rewards the broken-ground jump; the first weight rewards the lake crossing.
            Find("Music Box Key Marker").transform.position = new Vector3(8.8f,-6.45f,0);
            Find("Second Heavy Object").transform.position = new Vector3(20.1f,-6.7f,0);
            Find("Heavy Collectible").transform.position = new Vector3(24f,-6.7f,0);

            GroundProp(Find("26_Harmful_Pen"), 35.8f, -7.18f, 1.1f, 0.48f);
            GroundProp(Find("25_Electrical_Wires"), 43f, -7.18f, 1.8f, 0.56f);
            AlignHazard(Find("Harmful Pen Contact"), story, 35.8f, 0.75f, "Watch for the sharp pen on the path.");
            AlignHazard(Find("Electrical Wires Contact"), story, 43f, 1.35f, "Mira touched the wires. Jump from the clear ground.");

            Mud(route, story, "Small mud puddle", "12_Small_Mud_Puddle", 22f, 1.25f);
            Mud(route, story, "Large mud puddle", "11_Large_Mud_Puddle", 69.5f, 1.85f);
            GameObject log = Find("12_small_broken_branch");
            GroundProp(log, 58.5f, -7.18f, 2.1f, 0.85f);
            BoxCollider2D hurdle = Box(route, "Fallen branch surface", new Vector3(58.5f,-6.83f,0), new Vector2(1.65f,0.7f));
            hurdle.gameObject.layer = groundLayer;

            Transform branchObject = objects.FirstOrDefault(t => t && t.name == "11_large_fallen_branch");
            GameObject branch = branchObject ? branchObject.gameObject : new GameObject("11_large_fallen_branch");
            if (!branchObject) branch.transform.SetParent(Find("Hazards").transform, false);
            var branchArt = branch.GetComponent<SpriteRenderer>();
            if (!branchArt) branchArt = branch.AddComponent<SpriteRenderer>();
            if (!branchArt.sprite)
                branchArt.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Levels/Level_03/Art/PlaygroundEnvironment/Hazards/11_large_fallen_branch.png");
            foreach (Collider2D collider in branch.GetComponents<Collider2D>())
                collider.enabled = false;
            GroundProp(branch, 53f, -7.18f, 2.35f, 0.85f);
            float restingY = branch.transform.position.y;
            branch.transform.position += Vector3.up * 4.8f;
            var falling = Trigger(route, "Falling branch contact", new Vector3(53f,-2.02f,0), new Vector2(1.65f,0.68f), story);
            falling.transform.SetParent(branch.transform, true);
            falling.message = "A branch fell across the path.";
            GameObject cue = Find("Falling Branch Cue");
            cue.transform.position = new Vector3(49.9f,-5.5f,0);
            cue.GetComponent<BoxCollider2D>().size = new Vector2(1,8);
            var drop = Hazard(cue, story, "");
            drop.kind = PlaygroundObstacle.Kind.FallingBranch;
            drop.branch = branch.transform;
            drop.branchSurface = falling.GetComponent<BoxCollider2D>();
            drop.restingY = restingY;
            Find("Playground Heart Bullet").transform.position = new Vector3(55.6f,-6.65f,0);
            Find("Pocket Watch").transform.position = new Vector3(61f,-6.65f,0);

            Sort(Find("Backgrounds"), "Background", 1);
            Sort(Find("West Background"), "Background", 0);
            Sort(Find("East Background"), "Background", 0);
            Sort(Find("School Facade"), "Background", 2);
            Sort(Find("Terrain"), "Foreground", 2);
            Sort(Find("Scenery"), "Foreground", 1);
            Sort(Find("Equipment"), "Foreground", 4);
            Sort(Find("Hazards"), "Foreground", 3);
            Sort(Find("10_Lake_Pond"), "Foreground", 0);
            Sort(Find("Pickups"), "Foreground", 8);
            Sort(Find("Music Box Stand Marker"), "Foreground", 6);
            Sort(story.repairedBox, "Foreground", 8);
            Sort(Find("School Entrance Doors"), "Foreground", 4);
            Sort(story.birthdayClue, "Foreground", 8);
            Sort(Find("Code Lock Panel"), "Foreground", 8);
            Sort(Find("20_Swing_Frame"), "Foreground", 4);
            Sort(seat.gameObject, "Foreground", 5);
            Sort(Find("21_Left_Swing_Seat"), "Foreground", 5);
            Sort(Find("Seesaw Plank"), "Foreground", 5);
            foreach (Transform stone in story.weightSlots) Sort(stone.gameObject, "Foreground", 7);
            Sort(story.forgotten, "Characters", 0);
            Sort(story.echo, "Characters", 1);
            Sort(story.playerBody.gameObject, "Characters", 2);
        }

        static void Sort(GameObject group, string layer, int order)
        {
            foreach (SpriteRenderer sprite in group.GetComponentsInChildren<SpriteRenderer>(true))
            {
                sprite.sortingLayerName = layer;
                sprite.sortingOrder = order;
            }
        }

        static void GroundProp(GameObject obj, float x, float floor, float width, float height)
        {
            SpriteRenderer sprite = obj.GetComponent<SpriteRenderer>();
            Vector3 scale = obj.transform.localScale;
            obj.transform.localScale = new Vector3(scale.x * width / sprite.bounds.size.x,
                scale.y * height / sprite.bounds.size.y, scale.z);
            obj.transform.position += new Vector3(x - sprite.bounds.center.x, floor - sprite.bounds.min.y, 0);
        }

        static PlaygroundObstacle Hazard(GameObject obj, PlaygroundStory story, string message)
        {
            var obstacle = obj.AddComponent<PlaygroundObstacle>();
            obstacle.story = story;
            obstacle.message = message;
            return obstacle;
        }

        static PlaygroundObstacle Trigger(Transform parent, string name, Vector3 position, Vector2 size, PlaygroundStory story)
        {
            BoxCollider2D box = Box(parent, name, position, size);
            box.isTrigger = true;
            return Hazard(box.gameObject, story, "");
        }

        static BoxCollider2D Box(Transform parent, string name, Vector3 position, Vector2 size)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, true);
            obj.transform.position = position;
            BoxCollider2D box = obj.AddComponent<BoxCollider2D>();
            box.size = size;
            return box;
        }

        static void AlignHazard(GameObject obj, PlaygroundStory story, float x, float width, string message)
        {
            obj.transform.position = new Vector3(x,-6.98f,0);
            obj.GetComponent<BoxCollider2D>().size = new Vector2(width,0.4f);
            Hazard(obj, story, message);
        }

        static void Checkpoint(Transform route, PlaygroundStory story, float x)
        {
            var point = Trigger(route, "Checkpoint " + x, new Vector3(x,-5.6f,0), new Vector2(0.6f,8), story);
            point.kind = PlaygroundObstacle.Kind.Checkpoint;
            point.returnPoint = new Vector2(x,-5.55f);
        }

        static void Mud(Transform route, PlaygroundStory story, string name, string asset, float x, float width)
        {
            var mud = Trigger(route, name, new Vector3(x,-7.09f,0), new Vector2(width * 0.8f,0.18f), story);
            GameObject art = new GameObject("Mud");
            art.transform.SetParent(mud.transform, false);
            SpriteRenderer sprite = art.AddComponent<SpriteRenderer>();
            sprite.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Levels/Level_03/Art/PlaygroundEnvironment/Hazards/" + asset + ".png");
            GroundProp(art, x, -7.19f, width, 0.28f);
            Sort(art, "Foreground", 3);
            mud.message = "Mira slipped in the mud. Jump over the puddle.";
        }
    }
}
