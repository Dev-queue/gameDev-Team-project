using System.Collections.Generic;
using System.IO;
using System.Linq;
using Distorted.Hints;
using Distorted.SystemUI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Kind = Levels.Level3.SchoolSpot.Kind;
using Stage = Levels.Level3.SchoolStory.Stage;

namespace Levels.Level3
{
    // Builds Level 3 Scene 2 (the school) from the level art, the shared Mira,
    // the shared Chaser, the shared HUDs and the school scripts.
    // Tools > Level 3 > Build School Scene rebuilds it from scratch and saves it.
    //
    // Layout, left to right (the floor top is y = -3):
    //   Entrance  -13 .. 7     Mira comes in crying
    //   Lockers     7 .. 26    her locker opens, the last drawing piece, cutscene
    //   Classroom  26 .. 50    the classmate, the scream, the Chaser appears
    //   Corridor   50 .. 118   broken floor, fallen lockers, the exit door
    public static class SchoolSceneSetup
    {
        const string Art = "Assets/Levels/Level_03/Art/";
        const string Loose = Art + "Loose/";
        const string School = Art + "School/";
        const string Audio = "Assets/Levels/Level_03/Audio/";
        const string SharedAudio = "Assets/Shared/Audio/Gaming System/";
        const string Generated = "Assets/Levels/Level_03/Art/School/Generated/";
        const string HintPrefabs = "Assets/Shared/UI/Gaming System/Distorted-Hint/Prefabs/";
        const int GroundLayer = 3; // the layer the playground ground uses and Mira's WhatIsGround checks
        const float Floor = -3f;
        internal const string SharedPrompts = "Assets/Shared/UI/Gaming System/Distorted-Tool-HUD/Distorted-Tool-HUD/Interaction-Prompts/";
        internal const string Prompts = "Assets/Levels/Level_03/Art/Prompts/"; // Level 3 prompts in the same style
        const string DrawingArt = "Assets/Levels/Level_03/Art/School/Story Props/07_Completed_Drawing_Twins_Boy.png";
        const float MiraY = -1.7f;

        [MenuItem("Tools/Level 3/Build School Scene")]
        public static void Build()
        {
            if (EditorApplication.isPlaying) return;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != Level3Progress.SchoolScene)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(Level3Progress.SchoolScene, OpenSceneMode.Single);
            }
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);
            opaque.Clear();
            GenerateArt();

            Camera camera = BuildCamera();
            var schoolRoot = new GameObject("School");
            SchoolStory story = schoolRoot.AddComponent<SchoolStory>();
            Transform backgrounds = Group(schoolRoot, "Backgrounds");
            Transform floor = Group(schoolRoot, "Floor");
            Transform entrance = Group(schoolRoot, "Entrance");
            Transform lockers = Group(schoolRoot, "Lockers");
            Transform classroom = Group(schoolRoot, "Classroom");
            Transform corridor = Group(schoolRoot, "Corridor");
            Transform pickups = Group(schoolRoot, "Pickups");
            Transform characters = Group(schoolRoot, "Characters");
            Transform triggers = Group(schoolRoot, "Triggers");

            BuildWalls(backgrounds);
            BuildFloor(floor, story);
            GameObject mira = BuildMira(characters);
            story.playerBody = mira.GetComponent<Rigidbody2D>();
            story.movement = mira.GetComponent<PlayerControl>();
            story.miraSprite = mira.GetComponent<SpriteRenderer>();
            story.health = mira.GetComponent<MiraHealth>();

            var follow = camera.GetComponent<CameraFollow>();
            follow.Target = mira.transform;
            camera.transform.position = new Vector3(Mathf.Max(mira.transform.position.x, follow.minX), 0.2f, -10f);

            BuildEntrance(entrance, characters, story);
            BuildLockers(lockers, triggers, story);
            BuildClassroom(classroom, characters, triggers, story);
            BuildCorridor(corridor, triggers, story);
            BuildPickups(pickups, story);
            BuildChaser(characters, story);
            BuildSounds(story);

            Darken(schoolRoot.transform);
            BuildAtmosphere(schoolRoot.transform);

            story.dialogue = BuildDialogue(story.playerBody, story.movement);
            story.cutscene = BuildCutscene(camera, follow, mira, story.locker);
            BuildToolsAndHints(story);
            story.prompt = BuildPrompt(schoolRoot.transform);
            BuildSkipButton(schoolRoot.transform, null, story);
            story.spots = schoolRoot.GetComponentsInChildren<SchoolSpot>(true);

            GameObject hudPrefab = Asset<GameObject>("Assets/Shared/Prefabs/GamePlayHUD.prefab");
            var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, scene);
            hud.name = "GamePlayHUD";

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Level 3 school scene built: " + scene.path);
        }

        // ---------- Camera, walls and floor ----------

        internal static Camera BuildCamera()
        {
            var obj = new GameObject("Main Camera") { tag = "MainCamera" };
            Camera camera = obj.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4.6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.015f, 0.03f);
            obj.AddComponent<AudioListener>();
            var follow = obj.AddComponent<CameraFollow>();
            follow.Cameraspeed = 8f;
            follow.minX = -4.8f;   // left wall at -13, half of a 16:9 view is about 8.2
            follow.maxX = 109.8f;  // right wall at 118
            follow.minY = 0.2f;
            follow.maxY = 0.2f;
            return camera;
        }

        internal static void BuildWalls(Transform parent)
        {
            // Two matching warm wall panels, alternated so the hallway doesn't repeat exactly.
            string[] walls = { Loose + "schoolwall.png", Loose + "wallpapschool.png" };
            int i = 0;
            for (float x = -15f; x < 120f; x += 15.8f, i++)
                Stretch(parent, "Wall " + (i + 1), walls[i % 2], x, x + 16f, Floor + 6.9f, 7.2f, "Background", 0);
            i = 0;
            for (float x = -15f; x < 120f; x += 19.8f, i++)
                Stretch(parent, "Ceiling Beam " + (i + 1), Loose + "schoolasset3.png", x, x + 20f, 4.95f, 1.1f, "Foreground", 0);
        }

        // Solid ground pieces with the gaps of the broken floor between them.
        internal static readonly Vector2[] GroundPieces =
        {
            new Vector2(-14f, 56f), new Vector2(58.6f, 74f), new Vector2(76.8f, 96f), new Vector2(98.4f, 119f)
        };

        internal static void BuildFloor(Transform parent, SchoolStory story)
        {
            for (int p = 0; p < GroundPieces.Length; p++)
            {
                float a = GroundPieces[p].x, b = GroundPieces[p].y;
                bool brokenLeft = p > 0, brokenRight = p < GroundPieces.Length - 1;
                int tiles = Mathf.Max(1, Mathf.RoundToInt((b - a) / 11f));
                float step = (b - a) / tiles;
                for (int t = 0; t < tiles; t++)
                {
                    string art = Loose + "schoolfloor.png";
                    if (t == 0 && brokenLeft) art = Loose + "brokenfloorschool.png";
                    if (t == tiles - 1 && brokenRight) art = Loose + "brokenfloorschool2.png";
                    float left = t == 0 ? a : a + t * step - 0.1f;
                    float right = t == tiles - 1 ? b : a + (t + 1) * step + 0.1f;
                    Stretch(parent, "Floor " + (p + 1) + "." + (t + 1), art, left, right, Floor, 1.45f, "Ground", t);
                }
                var ground = new GameObject("Ground Collider " + (p + 1)) { layer = GroundLayer };
                ground.transform.SetParent(parent, false);
                ground.transform.position = new Vector3((a + b) / 2f, Floor - 0.5f, 0f);
                var groundBox = ground.AddComponent<BoxCollider2D>();
                groundBox.size = new Vector2(b - a, 1f);
                groundBox.sharedMaterial = PlatformFriction();
            }

            // The pits under the broken floor send Mira back to her last checkpoint.
            for (int p = 0; p < GroundPieces.Length - 1; p++)
            {
                float from = GroundPieces[p].y, to = GroundPieces[p + 1].x;
                var pit = new GameObject("Broken Floor Pit " + (p + 1));
                pit.transform.SetParent(parent, false);
                pit.transform.position = new Vector3((from + to) / 2f, -6.5f, 0f);
                var box = pit.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(to - from + 1.5f, 2f);
                var hazard = pit.AddComponent<SchoolHazard>();
                hazard.story = story;
                hazard.message = "Mira fell through the broken floor.";
            }

            Wall(parent, "Left Wall", -13.2f);
            Wall(parent, "Right Wall", 118.2f);
        }

        // Lab 2 gives the platform a physics material. Ours has no friction, so Mira slides
        // down the side of a ledge or a locker pile instead of sticking to it while she pushes
        // against it. (PlayerControl stops her when no arrow key is held, so she doesn't slide
        // on top.) Used by both Level 3 scenes.
        internal static PhysicsMaterial2D PlatformFriction()
        {
            const string path = "Assets/Levels/Level_03/Art/PlaygroundEnvironment/Ground/Platform Friction.physicsMaterial2D";
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (material == null)
            {
                material = new PhysicsMaterial2D("Platform Friction") { friction = 0f, bounciness = 0f };
                AssetDatabase.CreateAsset(material, path);
            }
            return material;
        }

        // The hint owl (shared Distorted Hint HUD) turns golden only while Mira stands in a hint
        // area with a hint for her current goal, and is greyed out otherwise. Its prefab puts it
        // in the top-right corner, under the GamePlayHUD's Settings and Help buttons, so here it
        // goes at the left end of that icon row instead, the same size as those icons.
        // (GamePlayHUD canvas: 1280x720; hint HUD canvas: 1600x900; both 16:9 and match 0.5,
        // so 1 GamePlayHUD unit is always 1.25 hint HUD units.)
        internal static void PlaceOwlButton(DistortedHintHud hud)
        {
            var owl = (RectTransform)hud.owl.transform;
            owl.anchorMin = owl.anchorMax = owl.pivot = Vector2.one;
            owl.sizeDelta = new Vector2(85f, 85f);           // the 68-unit icons x1.25
            owl.anchoredPosition = new Vector2(-430f, -25f);  // one icon slot left of the Journal
            PrefabUtility.RecordPrefabInstancePropertyModifications(owl);
        }

        internal static void Wall(Transform parent, string name, float x)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = new Vector3(x, 0f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.4f, 14f);
        }

        // ---------- Mira ----------

        internal static GameObject BuildMira(Transform parent)
        {
            GameObject prefab = Asset<GameObject>("Assets/Shared/Prefabs/Animated Mira/Mira.prefab");
            var mira = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            mira.name = "Mira";
            mira.tag = "Player";
            mira.transform.position = new Vector3(-9.5f, MiraY, 0f);
            mira.transform.localScale = new Vector3(1.8f, 1.32f, 1f);
            var sprite = mira.GetComponent<SpriteRenderer>();
            sprite.sortingLayerName = "Characters";
            sprite.sortingOrder = 5;

            var body = mira.AddComponent<Rigidbody2D>();
            body.gravityScale = 2.5f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var box = mira.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.59f / 1.8f, 2.4f / 1.32f);
            box.offset = new Vector2(0.05f / 1.8f, 0.1f / 1.32f);

            var check = new GameObject("groundcheck").transform;
            check.SetParent(mira.transform, false);
            check.localPosition = new Vector3(0f, -0.947f, 0f);

            var control = mira.AddComponent<PlayerControl>();
            control.movespeed = 6f;
            control.jumpheight = 10f;
            control.spacebar = KeyCode.Space;
            control.L = KeyCode.LeftArrow;
            control.R = KeyCode.RightArrow;
            control.groundCheck = check;
            control.groundcheckerRadius = 0.2f;
            control.WhatIsGround = 1 << GroundLayer;

            var motion = mira.AddComponent<MiraMotion>();
            motion.control = control;
            motion.footsteps = ChildAudio(mira, "Mira Footsteps");
            motion.running = ChildAudio(mira, "Mira Running");
            motion.landing = ChildAudio(mira, "Mira Landing");

            mira.AddComponent<MiraHealth>();
            return mira;
        }

        internal static AudioSource ChildAudio(GameObject owner, string name)
        {
            Transform child = owner.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);
            return child ? child.GetComponent<AudioSource>() : null;
        }

        // ---------- Sections ----------

        internal static void BuildEntrance(Transform parent, Transform characters, SchoolStory story)
        {
            // The door Mira came through: night outside the opening, then it shuts behind her.
            SpriteRenderer door = Place(parent, "Entrance Door", School + "Doors/11_school_door_open.png", 3.2f, new Vector2(-10.6f, Floor), Bottom, "Scenery", 3);
            story.entranceDoor = door;
            story.entranceDoorClosed = Asset<Sprite>(Art + "PlaygroundEnvironment/School Entrance/02_school_entrance_double_door.png");
            story.entranceNight = Opening(parent, "Night Outside", door, new Color(0.03f, 0.04f, 0.09f), true).gameObject;

            Place(parent, "Window", School + "Interior/07_school_window.png", 2.6f, new Vector2(-5f, 0.9f), Center, "Scenery", 1);
            Place(parent, "Bulletin Board", School + "Interior/08_school_bulletin_board.png", 2.8f, new Vector2(0.5f, 0.6f), Center, "Scenery", 1);
            Lantern(parent, -7.4f);
            Lantern(parent, 3.6f);
            Place(parent, "Hanging Wires", Loose + "schoolwire.png", 3f, new Vector2(-2f, 4.4f), Top, "Foreground", 1);
            Place(parent, "Window", School + "Interior/07_school_window.png", 2.6f, new Vector2(5.5f, 0.9f), Center, "Scenery", 1);

            // The Echo (shared character) appears with the hints.
            story.echo = Character(characters, "The Echo", "Echo", new Vector3(-11.6f, -2.2f, 0f), 1.1f);
        }

        internal static void Lantern(Transform parent, float x)
        {
            Place(parent, "Wall Lantern", Art + "PlaygroundEnvironment/School Entrance/04_school_wall_lantern.png", 0.55f, new Vector2(x, 1.6f), Center, "Scenery", 2);
        }

        // A dark fill behind a doorway so the wall doesn't show through the opening.
        internal static SpriteRenderer Opening(Transform parent, string name, SpriteRenderer door, Color color, bool moon)
        {
            Bounds b = door.bounds;
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = new Vector3(b.center.x, b.min.y + b.size.y * 0.46f, 0f);
            Sprite solid = Asset<Sprite>(Generated + "Solid.png");
            obj.transform.localScale = new Vector3(b.size.x * 0.74f / solid.bounds.size.x, b.size.y * 0.9f / solid.bounds.size.y, 1f);
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = solid;
            sr.color = color;
            sr.sortingLayerName = door.sortingLayerName;
            sr.sortingOrder = door.sortingOrder - 2;
            if (moon)
            {
                var glow = new GameObject("Moonlight").AddComponent<SpriteRenderer>();
                glow.transform.SetParent(obj.transform, false);
                glow.transform.position = new Vector3(b.center.x, b.min.y + b.size.y * 0.7f, 0f);
                Sprite g = Asset<Sprite>(Generated + "Glow.png");
                glow.transform.localScale = new Vector3(b.size.x * 0.9f / g.bounds.size.x, b.size.y * 0.7f / g.bounds.size.y, 1f);
                glow.transform.localScale = new Vector3(glow.transform.localScale.x / obj.transform.localScale.x, glow.transform.localScale.y / obj.transform.localScale.y, 1f);
                glow.sprite = g;
                glow.color = new Color(0.45f, 0.55f, 0.85f, 0.3f);
                glow.sortingLayerName = door.sortingLayerName;
                glow.sortingOrder = door.sortingOrder - 1;
            }
            return sr;
        }

        internal static void BuildLockers(Transform parent, Transform triggers, SchoolStory story)
        {
            foreach (float x in new[] { 9.5f, 13.1f, 16.7f, 25.3f })
                Place(parent, "Locker Bank", School + "Lockers/01_Locker_Bank.png", 3.5f, new Vector2(x, Floor), Bottom, "Scenery", 2);
            Place(parent, "Single Locker", School + "Lockers/03_Single_Closed_Locker.png", 1.1f, new Vector2(19.2f, Floor), Bottom, "Scenery", 2);
            Place(parent, "Single Locker", School + "Lockers/03_Single_Closed_Locker.png", 1.1f, new Vector2(22.8f, Floor), Bottom, "Scenery", 2);

            // Mira's locker: the closed door with her name fades into the open locker.
            var lockerObj = new GameObject("Mira's Locker");
            lockerObj.transform.SetParent(parent, false);
            lockerObj.transform.position = new Vector3(21f, Floor, 0f);
            SchoolLocker locker = lockerObj.AddComponent<SchoolLocker>();
            locker.openDoor = Place(lockerObj.transform, "Open Locker", School + "Lockers/05_Open_Locker_Interior.png", 2.1f, new Vector2(21.35f, Floor), Bottom, "Scenery", 3);
            locker.closedDoor = Place(lockerObj.transform, "Closed Locker", School + "Lockers/04_Mira_Locker_Blank_Nameplate.png", 1.15f, new Vector2(21f, Floor), Bottom, "Scenery", 4);
            Place(lockerObj.transform, "MIRA Nameplate", Loose + "schoolMiratag.png", 0.8f, new Vector2(21f, Floor + 3.75f), Center, "Scenery", 5);
            locker.glow = Place(lockerObj.transform, "Piece Glow", Generated + "Glow.png", 1.4f, new Vector2(21.25f, Floor + 1.9f), Center, "Props", 1);
            locker.glow.color = new Color(1f, 0.85f, 0.45f, 0.4f);
            locker.drawingPiece = Place(lockerObj.transform, "Last Drawing Piece", Generated + "Drawing_Piece_3.png", 0.45f, new Vector2(21.25f, Floor + 1.9f), Center, "Props", 2);
            locker.creak = lockerObj.AddComponent<AudioSource>();
            locker.creak.playOnAwake = false;
            locker.creak.clip = Asset<AudioClip>(Audio + "door-open-close-fx_C#_major.wav");
            locker.creak.pitch = 0.6f;
            locker.creak.volume = 0.7f;
            story.locker = locker;

            Spot(triggers, "Locker Sight", Kind.LockerSight, "", 16.5f, 2f, story);
            Lantern(parent, 12f);
            Lantern(parent, 23.5f);
            Spot(triggers, "Locker Gate Message", Kind.Gate, "", 24f, 1.2f, story);

            // Until the cutscene has played, Mira cannot leave the locker hall.
            var gate = new GameObject("Locker Gate");
            gate.transform.SetParent(triggers, false);
            gate.transform.position = new Vector3(24.9f, 0f, 0f);
            var gateBox = gate.AddComponent<BoxCollider2D>();
            gateBox.size = new Vector2(0.4f, 14f);
            story.lockerGate = gateBox;
        }

        internal static void BuildClassroom(Transform parent, Transform characters, Transform triggers, SchoolStory story)
        {
            // The hallway in front of the classroom: old furniture pushed out of the room.
            Place(parent, "Student Desk", Loose + "7db5392f-3616-4f3a-9cbe-626e5895c37d.png", 1.9f, new Vector2(29.5f, Floor), Bottom, "Props", 2);
            Place(parent, "Chair", Loose + "51b058aa-6714-4224-97bf-741843d75aa3.png", 0.95f, new Vector2(31f, Floor), Bottom, "Props", 3);
            Place(parent, "Book", Loose + "schoolbook.png", 0.7f, new Vector2(29.5f, Floor + 1.25f), Bottom, "Props", 4);
            Place(parent, "Paper", Loose + "schoolpaper.png", 0.8f, new Vector2(33.6f, Floor), Bottom, "Props", 1);
            Place(parent, "Student Desk", Loose + "7db5392f-3616-4f3a-9cbe-626e5895c37d.png", 1.9f, new Vector2(46f, Floor), Bottom, "Props", 2);
            Place(parent, "Chair", Loose + "51b058aa-6714-4224-97bf-741843d75aa3.png", 0.95f, new Vector2(47.5f, Floor), Bottom, "Props", 3);
            Place(parent, "Window", School + "Interior/07_school_window.png", 2.6f, new Vector2(44.5f, 0.9f), Center, "Scenery", 1);
            Lantern(parent, 36f);
            Lantern(parent, 49.5f);

            // The classroom entrance, pitch dark inside.
            SpriteRenderer door = Place(parent, "Classroom Entrance", School + "Doors/09_School_Door_Frame.png", 2.8f, new Vector2(40.2f, Floor), Bottom, "Scenery", 4);
            Opening(parent, "Dark Classroom", door, new Color(0.01f, 0.01f, 0.02f), false);

            // The anonymous student: a faceless child-shaped shadow standing in the doorway.
            GameObject miraPrefab = Asset<GameObject>("Assets/Shared/Prefabs/Animated Mira/Mira.prefab");
            var student = new GameObject("Anonymous Student (NPC)");
            student.transform.SetParent(characters, false);
            student.transform.position = new Vector3(40.35f, -1.87f, 0f);
            student.transform.localScale = new Vector3(1.55f, 1.15f, 1f);
            var art = student.AddComponent<SpriteRenderer>();
            art.sprite = miraPrefab.GetComponent<SpriteRenderer>().sprite;
            art.color = new Color(0.16f, 0.16f, 0.22f, 0.9f);
            art.flipX = true;
            art.sortingLayerName = "Scenery";
            art.sortingOrder = 3;
            story.classmate = art;
            Spot(triggers, "In Front Of The Classroom", Kind.Classmate, "", 38.4f, 1.4f, story);

            var entrance = new GameObject("Chaser Entrance (behind Mira)");
            entrance.transform.SetParent(triggers, false);
            entrance.transform.position = new Vector3(29.5f, -1.6f, 0f);
            story.chaserEntrance = entrance.transform;
        }

        internal static void BuildCorridor(Transform parent, Transform triggers, SchoolStory story)
        {
            foreach (float x in new[] { 54f, 70f, 90f })
                Place(parent, "Window", School + "Interior/07_school_window.png", 2.6f, new Vector2(x, 0.9f), Center, "Scenery", 1);
            foreach (float x in new[] { 62f, 80.5f, 101.5f })
                Place(parent, "Locker Bank", School + "Lockers/01_Locker_Bank.png", 3.5f, new Vector2(x, Floor), Bottom, "Scenery", 2);
            Place(parent, "Empty Locker", School + "Lockers/02_Empty_Locker_Body.png", 1.2f, new Vector2(92.5f, Floor), Bottom, "Scenery", 2);
            Place(parent, "Bulletin Board", School + "Interior/08_school_bulletin_board.png", 2.6f, new Vector2(108f, 0.6f), Center, "Scenery", 1);
            foreach (float x in new[] { 60f, 78f, 95f, 112f }) Lantern(parent, x);
            foreach (float x in new[] { 62.5f, 71f, 81f, 91.5f, 102f, 110.5f }) AddFallingWire(parent, x, story);

            // Fallen lockers block the corridor. They are solid and low enough to jump.
            foreach (float x in new[] { 66f, 86f, 106f })
            {
                SpriteRenderer pile = Place(parent, "Fallen Lockers", School + "Hazards/06_Fallen_Lockers.png", 1.7f, new Vector2(x, Floor), Bottom, "Props", 3);
                pile.gameObject.layer = GroundLayer;
                Rect o = Opaque(pile.sprite);
                Bounds b = pile.sprite.bounds;
                var box = pile.gameObject.AddComponent<BoxCollider2D>();
                box.size = new Vector2(o.width * b.size.x * 0.85f, o.height * b.size.y * 0.9f);
                box.offset = new Vector2(b.min.x + (o.x + o.width / 2f) * b.size.x, b.min.y + (o.y + o.height * 0.45f) * b.size.y);
                box.sharedMaterial = PlatformFriction();
            }

            // The exit. It starts closed and opens when Mira throws herself at it.
            story.exitDoor = Place(parent, "Exit Door", School + "Doors/08_School_Exit_Door.png", 3.4f, new Vector2(115.9f, Floor), Bottom, "Scenery", 3);
            story.exitDoorOpen = Asset<Sprite>(Loose + "school exit.png");
            Spot(triggers, "Exit", Kind.Exit, "", 115f, 2f, story);

            foreach (float x in new[] { 52f, 60.5f, 79f, 100.5f })
                Spot(triggers, "Checkpoint", Kind.Checkpoint, "", x, 1.5f, story).transform.position = new Vector3(x, -1.6f, 0f);
        }

        internal static void BuildPickups(Transform parent, SchoolStory story)
        {
            // The second heart bullet (the first one is in the playground).
            SchoolSpot bullet = Spot(parent, "School Heart Bullet", Kind.Item, "School Heart Bullet", 35.5f, 1.6f, story);
            bullet.prompt = Asset<Sprite>(Prompts + "Pick-Up-Heart-Bullet.png");
            Place(bullet.transform, "Heart Bullet Art", Art + "PlaygroundEnvironment/Interactables/02_Heart_Bullet.png", 0.45f, new Vector2(35.5f, Floor + 0.35f), Center, "Props", 6);
            SchoolSpot plane = Spot(parent, "Paper Airplane", Kind.Item, "Paper Airplane", 86f, 1.8f, story);
            plane.prompt = Asset<Sprite>(Prompts + "Pick-Up-Paper-Airplane.png");
            Place(plane.transform, "Paper Airplane Art", "Assets/Shared/UI/Gaming System/Distorted-Tool-HUD/Distorted-Tool-HUD/Icons/Paper-Airplane.png", 0.8f, new Vector2(86f, Floor + 1.75f), Bottom, "Props", 6);
            story.shotArt = Asset<Sprite>(Art + "PlaygroundEnvironment/Interactables/02_Heart_Bullet.png");
        }

        internal static void BuildChaser(Transform parent, SchoolStory story)
        {
            const string path = "Assets/Shared/Prefabs/Characters/Chaser/";
            Sprite first = AssetDatabase.LoadAllAssetsAtPath(path + "Chaser.png").OfType<Sprite>().OrderBy(s => s.name).FirstOrDefault(s => s.name == "Chaser_17")
                ?? AssetDatabase.LoadAllAssetsAtPath(path + "Chaser.png").OfType<Sprite>().First();
            var obj = new GameObject("The Chaser");
            obj.transform.SetParent(parent, false);
            float scale = 2.8f / first.bounds.size.y;
            obj.transform.localScale = Vector3.one * scale;
            obj.transform.position = new Vector3(32f, -1.6f, 0f);
            var art = obj.AddComponent<SpriteRenderer>();
            art.sprite = first;
            art.sortingLayerName = "Characters";
            art.sortingOrder = 4;
            obj.AddComponent<Animator>().runtimeAnimatorController = Asset<RuntimeAnimatorController>(path + "Chaser_0.controller");
            var body = obj.AddComponent<Rigidbody2D>();
            body.isKinematic = true;
            var box = obj.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.offset = first.bounds.center;
            box.size = new Vector2(first.bounds.size.x * 0.55f, first.bounds.size.y * 0.8f);
            var chaser = obj.AddComponent<ChaserEnemy>();
            chaser.story = story;
            story.chaser = chaser;
            obj.SetActive(false);
        }

        internal static void BuildSounds(SchoolStory story)
        {
            story.sounds = story.gameObject.AddComponent<AudioSource>();
            story.sounds.playOnAwake = false;
            story.chaseHeart = story.gameObject.AddComponent<AudioSource>();
            story.chaseHeart.playOnAwake = false;
            story.chaseHeart.volume = 0.55f;
            story.doorSound = Asset<AudioClip>(Audio + "door-open-close-fx_C#_major.wav");
            story.scream = Asset<AudioClip>(Audio + "DontLeaveMeHigh.wav");
            story.flickerSound = Asset<AudioClip>(Audio + "swing-moving-horror-sfx.wav");
            story.loseHeart = Asset<AudioClip>(SharedAudio + "lose-heart.wav");
            story.pickup = Asset<AudioClip>(SharedAudio + "Memory_Pickup.wav");
            story.shotSound = Asset<AudioClip>(SharedAudio + "mixkit-gun-click-1123.wav");
            story.escapeSound = Asset<AudioClip>(SharedAudio + "completion-of-a-level.wav");
        }

        // ---------- Shared HUDs ----------

        internal static void BuildToolsAndHints(SchoolStory story)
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

            GameObject hudPrefab = Asset<GameObject>(HintPrefabs + "Distorted Hint HUD.prefab");
            GameObject areaPrefab = Asset<GameObject>(HintPrefabs + "Hint Area.prefab");
            var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, story.transform);
            story.hintHud = hud.GetComponent<DistortedHintHud>();
            story.hintHud.echo = story.echo;
            PlaceOwlButton(story.hintHud);
            PrefabUtility.RecordPrefabInstancePropertyModifications(story.hintHud);
            var group = new GameObject("Hint Areas").transform;
            group.SetParent(story.transform, false);

            void Zone(string name, float x, float width, Stage first, Stage last, string words, params string[] pages)
            {
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(areaPrefab, group);
                obj.name = name;
                obj.transform.position = new Vector3(x, 0f, 0f);
                obj.GetComponent<BoxCollider2D>().size = new Vector2(width, 10f);
                var area = obj.GetComponent<DistortedHintArea>();
                area.hintText = words;
                area.additionalPages = pages;
                area.available = false;
                var gate = obj.AddComponent<SchoolHintWindow>();
                gate.story = story;
                gate.area = area;
                gate.first = first;
                gate.last = last;
                PrefabUtility.RecordPrefabInstancePropertyModifications(area);
                PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);
                PrefabUtility.RecordPrefabInstancePropertyModifications(obj.GetComponent<BoxCollider2D>());
            }

            Zone("Find Your Locker", 13f, 12f, Stage.Lockers, Stage.Lockers, "One of these lockers belongs to Mira. Keep walking.");
            Zone("Classroom", 36f, 10f, Stage.Classroom, Stage.Classroom, "Someone is standing in the classroom doorway.");
            Zone("Run", 82f, 64f, Stage.Chase, Stage.Chase, "Run right to the exit. Jump the broken floor and watch the ceiling: sparking wires fall.",
                "F fires the heartgun: the Chaser is stunned for 3 seconds.",
                "Q uses the pocket watch: the Chaser waits for 3 seconds. Hiding will not stop it.");
        }

        // ---------- Dialogue (Lab 9) ----------

        internal static SchoolDialogue BuildDialogue(Rigidbody2D playerBody, PlayerControl movement)
        {
            Canvas canvas = NewCanvas("Dialogue Canvas", 80, true);
            var dialogue = canvas.gameObject.AddComponent<SchoolDialogue>();
            Sprite box = Asset<Sprite>("Assets/Shared/UI/Gaming System/Distorted-Hint/Sprites/Hint-Box.png");

            RectTransform panel = UIRect("Dialogue Box", canvas.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(1150f, 220f), new Vector2(0.5f, 0f));
            var panelImage = panel.gameObject.AddComponent<Image>();
            panelImage.sprite = box;
            panelImage.color = new Color(1f, 1f, 1f, 0.96f);

            dialogue.speakerLabel = Label("Speaker", panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(80f, -30f), new Vector2(600f, 48f), 32, TextAnchor.MiddleLeft, new Color(0.45f, 0.1f, 0.07f));
            dialogue.speakerLabel.rectTransform.pivot = new Vector2(0f, 1f);
            dialogue.speakerLabel.fontStyle = FontStyle.Bold;
            dialogue.textDisplay = Label("Sentence", panel, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 30, TextAnchor.UpperLeft, new Color(0.17f, 0.11f, 0.08f));
            dialogue.textDisplay.rectTransform.offsetMin = new Vector2(80f, 50f);
            dialogue.textDisplay.rectTransform.offsetMax = new Vector2(-80f, -82f);

            RectTransform next = UIRect("Continue", panel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-60f, 26f), new Vector2(200f, 46f), new Vector2(1f, 0f));
            var nextImage = next.gameObject.AddComponent<Image>();
            nextImage.color = new Color(0f, 0f, 0f, 0.35f);
            next.gameObject.AddComponent<Button>().targetGraphic = nextImage;
            Label("Label", next, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 26, TextAnchor.MiddleCenter, Color.white).text = "Continue  (E)";

            dialogue.dialogueBox = panel.gameObject;
            dialogue.continueButton = next.gameObject;
            dialogue.playerRB = playerBody;
            dialogue.movement = movement;
            panel.gameObject.SetActive(false);
            return dialogue;
        }

        // ---------- Cutscene "The Drawing" (GDD 5.2) ----------

        internal static DrawingCutscene BuildCutscene(Camera camera, CameraFollow follow, GameObject mira, SchoolLocker locker)
        {
            Canvas canvas = NewCanvas("Cutscene Canvas", 90, false);
            var cut = canvas.gameObject.AddComponent<DrawingCutscene>();
            cut.sceneCamera = camera;
            cut.follow = follow;
            cut.miraBody = mira.GetComponent<Rigidbody2D>();
            cut.miraMotion = mira.GetComponent<MiraMotion>();
            cut.miraSprite = mira.GetComponent<SpriteRenderer>();
            cut.locker = locker;
            cut.runPastTo = 33f;

            RectTransform root = UIRect("Screen", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            cut.root = root.gameObject;
            cut.darkOverlay = Fill("Dark", root, new Color(0f, 0f, 0f, 0f));

            // The drawing: three torn pieces that fit together into Mira and her brother.
            Vector2 drawingSize = new Vector2(700f, 515f); // the drawing is 583 x 429
            cut.drawingGroup = UIRect("Drawing", root, Center, Center, new Vector2(0f, 60f), drawingSize);
            cut.drawingGroup.gameObject.AddComponent<CanvasGroup>();
            cut.pieceOne = Picture("Piece 1 (Mira)", cut.drawingGroup, Asset<Sprite>(Generated + "Drawing_Piece_1.png"), Vector2.zero, drawingSize, Color.white).rectTransform;
            cut.pieceTwo = Picture("Piece 2 (Mira's dress and hand)", cut.drawingGroup, Asset<Sprite>(Generated + "Drawing_Piece_2.png"), Vector2.zero, drawingSize, Color.white).rectTransform;
            cut.pieceThree = Picture("Piece 3 (the boy, from the locker)", cut.drawingGroup, Asset<Sprite>(Generated + "Drawing_Piece_3.png"), Vector2.zero, drawingSize, Color.white).rectTransform;

            Color memory = new Color(0.82f, 0.74f, 0.66f);
            Sprite miraArt = mira.GetComponent<SpriteRenderer>().sprite;
            Sprite drawing = Asset<Sprite>(DrawingArt);

            // Flashback 1: two swings moving together, Mira on one, someone blurry beside her.
            string equipment = Art + "PlaygroundEnvironment/Equipment/";
            cut.swingsFlashback = Flashback("Flashback - Swings", root);
            Blur(Picture("Swing Frame", cut.swingsFlashback.transform, Asset<Sprite>(equipment + "20_Swing_Frame.png"), Vector2.zero, new Vector2(820f, 600f), memory));
            cut.leftSeat = Picture("Left Seat", cut.swingsFlashback.transform, Asset<Sprite>(equipment + "21_Left_Swing_Seat.png"), new Vector2(-130f, 230f), new Vector2(200f, 400f), memory).rectTransform;
            cut.rightSeat = Picture("Right Seat", cut.swingsFlashback.transform, Asset<Sprite>(equipment + "22_Right_Swing_Seat.png"), new Vector2(130f, 230f), new Vector2(200f, 400f), memory).rectTransform;
            cut.leftSeat.pivot = cut.rightSeat.pivot = new Vector2(0.5f, 1f);
            Blur(Picture("Mira", cut.leftSeat, miraArt, new Vector2(0f, -110f), new Vector2(190f, 260f), memory));
            Image boy = Picture("Someone Blurry", cut.rightSeat, miraArt, new Vector2(0f, -120f), new Vector2(170f, 235f), new Color(0.28f, 0.3f, 0.4f, 0.75f));
            boy.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
            Blur(boy, 16f);

            // Flashback 2: a small hand letting go of hers.
            cut.handsFlashback = Flashback("Flashback - Hands", root);
            cut.leftHand = Crop("Her Hand", cut.handsFlashback.transform, drawing.texture, new Rect(0.33f, 0.27f, 0.16f, 0.24f), new Vector2(-135f, 0f), memory);
            cut.rightHand = Crop("His Hand", cut.handsFlashback.transform, drawing.texture, new Rect(0.45f, 0.27f, 0.16f, 0.24f), new Vector2(135f, 0f), memory);

            // Flashback 3: a car light in the dark.
            cut.carFlashback = Flashback("Flashback - Car Light", root);
            cut.headlights = UIRect("Headlights", cut.carFlashback.transform, Center, Center, Vector2.zero, new Vector2(600f, 200f));
            Sprite light = Asset<Sprite>(Generated + "Glow.png");
            Picture("Left Light", cut.headlights, light, new Vector2(-150f, 0f), new Vector2(240f, 240f), new Color(1f, 0.95f, 0.75f));
            Picture("Right Light", cut.headlights, light, new Vector2(150f, 0f), new Vector2(240f, 240f), new Color(1f, 0.95f, 0.75f));

            cut.flashOverlay = Fill("White Flash", root, new Color(1f, 1f, 1f, 0f));
            cut.topBar = UIRect("Top Bar", root, new Vector2(0f, 1f), Vector2.one, Vector2.zero, Vector2.zero, new Vector2(0.5f, 1f));
            cut.topBar.gameObject.AddComponent<Image>().color = Color.black;
            cut.bottomBar = UIRect("Bottom Bar", root, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0f));
            cut.bottomBar.gameObject.AddComponent<Image>().color = Color.black;

            // Mira's lines, in the same box as the school dialogue.
            RectTransform speech = UIRect("Speech", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(1000f, 190f), new Vector2(0.5f, 0f));
            var speechImage = speech.gameObject.AddComponent<Image>();
            speechImage.sprite = Asset<Sprite>("Assets/Shared/UI/Gaming System/Distorted-Hint/Sprites/Hint-Box.png");
            speechImage.raycastTarget = false;
            cut.speechName = Label("Speaker", speech, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(70f, -26f), new Vector2(400f, 44f), 30, TextAnchor.MiddleLeft, new Color(0.45f, 0.1f, 0.07f));
            cut.speechName.rectTransform.pivot = new Vector2(0f, 1f);
            cut.speechName.fontStyle = FontStyle.Bold;
            cut.speechText = Label("Line", speech, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 30, TextAnchor.UpperLeft, new Color(0.17f, 0.11f, 0.08f));
            cut.speechText.rectTransform.offsetMin = new Vector2(70f, 30f);
            cut.speechText.rectTransform.offsetMax = new Vector2(-70f, -72f);
            cut.speechBox = speech.gameObject;
            speech.gameObject.SetActive(false);

            cut.heartSource = canvas.gameObject.AddComponent<AudioSource>();
            cut.heartSource.playOnAwake = false;
            cut.effects = canvas.gameObject.AddComponent<AudioSource>();
            cut.effects.playOnAwake = false;
            cut.pickup = Asset<AudioClip>(SharedAudio + "Memory_Pickup.wav");
            cut.pageTurn = Asset<AudioClip>(SharedAudio + "page-turn-single.wav");
            cut.laughter = Asset<AudioClip>(Audio + "metro-boomin-type-sfx-children-laughter.wav");
            cut.scream = Asset<AudioClip>(Audio + "DontLeaveMeHigh.wav");
            cut.whisper = Asset<AudioClip>(Audio + "DontLeaveMeLow.wav");

            cut.drawingGroup.gameObject.SetActive(false);
            root.gameObject.SetActive(false);
            return cut;
        }

        // A soft, blurry look for memories: faint copies of the picture around it.
        internal static void Blur(Graphic graphic, float spread = 9f)
        {
            Vector2[] offsets = { new Vector2(spread, 0f), new Vector2(-spread, 0f), new Vector2(0f, spread), new Vector2(0f, -spread) };
            foreach (Vector2 offset in offsets)
            {
                RectTransform copy = UIRect(graphic.name + " Blur", graphic.transform, Vector2.zero, Vector2.one, offset, Vector2.zero);
                Color c = graphic.color;
                var image = graphic as Image;
                var raw = graphic as RawImage;
                if (image)
                {
                    var ghost = copy.gameObject.AddComponent<Image>();
                    ghost.sprite = image.sprite;
                    ghost.preserveAspect = image.preserveAspect;
                    ghost.color = new Color(c.r, c.g, c.b, c.a * 0.3f);
                    ghost.raycastTarget = false;
                }
                else if (raw)
                {
                    var ghost = copy.gameObject.AddComponent<RawImage>();
                    ghost.texture = raw.texture;
                    ghost.uvRect = raw.uvRect;
                    ghost.color = new Color(c.r, c.g, c.b, c.a * 0.3f);
                    ghost.raycastTarget = false;
                }
            }
        }

        internal static RectTransform Crop(string name, Transform parent, Texture texture, Rect uv, Vector2 position, Color color)
        {
            RectTransform rect = UIRect(name, parent, Center, Center, position, new Vector2(270f, 380f));
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.uvRect = uv;
            image.color = color;
            image.raycastTarget = false;
            Blur(image, 7f);
            return rect;
        }

        internal static CanvasGroup Flashback(string name, Transform parent)
        {
            RectTransform rect = UIRect(name, parent, Center, Center, Vector2.zero, new Vector2(900f, 640f));
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            rect.gameObject.SetActive(false);
            return group;
        }

        // ---------- Falling wires, darkness, generated art ----------

        internal static void AddFallingWire(Transform parent, float x, SchoolStory story)
        {
            var root = new GameObject("Falling Wire");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(x, 0f, 0f);
            SpriteRenderer art = Place(root.transform, "Wires", Loose + "schoolwire.png", 2.6f, new Vector2(x, 4.4f), Top, "Foreground", 2);
            Bounds b = art.bounds;
            var spark = Place(root.transform, "Spark", Generated + "Glow.png", 1.3f, new Vector2(b.center.x, b.min.y + 0.25f), Center, "Foreground", 3);
            spark.color = new Color(0.75f, 0.9f, 1f, 0.9f);
            var body = root.AddComponent<Rigidbody2D>();
            body.isKinematic = true;
            var box = root.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(b.size.x * 0.8f, b.size.y * 0.75f);
            box.offset = (Vector2)(b.center - root.transform.position);
            var wire = root.AddComponent<FallingWire>();
            wire.story = story;
            wire.art = art;
            wire.spark = spark;
            wire.floorY = Floor;
            wire.buzz = root.AddComponent<AudioSource>();
            wire.buzz.playOnAwake = false;
        }

        // Dims the whole school so it feels abandoned. Characters and pickups keep their colour.
        internal static void Darken(Transform school)
        {
            foreach (SpriteRenderer sr in school.GetComponentsInChildren<SpriteRenderer>(true))
            {
                string path = string.Join("/", sr.GetComponentsInParent<Transform>(true).Select(t => t.name).ToArray());
                if (path.Contains("Characters") || path.Contains("Pickups") || sr.name == "Last Drawing Piece" || sr.name == "Piece Glow" || sr.name == "Spark") continue;
                Color tint;
                switch (sr.sortingLayerName)
                {
                    case "Background": tint = new Color(0.4f, 0.42f, 0.52f); break;
                    case "Ground": tint = new Color(0.46f, 0.45f, 0.54f); break;
                    case "Foreground": tint = new Color(0.33f, 0.33f, 0.42f); break;
                    default: tint = new Color(0.52f, 0.52f, 0.62f); break;
                }
                if (sr.name == "Wall Lantern") tint = new Color(0.85f, 0.78f, 0.7f);
                if (sr.name == "Night Outside" || sr.name == "Dark Classroom" || sr.name == "Moonlight") continue;
                Color c = sr.color;
                sr.color = new Color(c.r * tint.r, c.g * tint.g, c.b * tint.b, c.a);
            }
        }

        internal static void BuildAtmosphere(Transform school)
        {
            var obj = new GameObject("Atmosphere");
            obj.transform.SetParent(school, false);
            var mood = obj.AddComponent<SchoolAtmosphere>();
            mood.glow = Asset<Sprite>(Generated + "Glow.png");
            Transform[] all = school.GetComponentsInChildren<Transform>(true);
            mood.lanterns = all.Where(t => t.name == "Wall Lantern").ToArray();
            mood.windows = all.Where(t => t.name == "Window").ToArray();
            mood.flickerSource = obj.AddComponent<AudioSource>();
            mood.flickerSource.playOnAwake = false;

            Canvas canvas = NewCanvas("Atmosphere Canvas", -20, false);
            canvas.transform.SetParent(obj.transform, false);
            mood.vignette = Fill("Vignette", canvas.transform, Color.white);
            mood.blackout = Fill("Lights Stutter", canvas.transform, new Color(0f, 0f, 0f, 0f));
        }

        internal static void GenerateArt()
        {
            string folder = Generated.TrimEnd('/');
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Levels/Level_03/Art/School", "Generated");
            bool made = false;
            made |= WriteOnce(Generated + "Solid.png", () => Paint(8, 8, (x, y) => Color.white));
            made |= WriteOnce(Generated + "Glow.png", () => Paint(128, 128, (x, y) =>
            {
                float dx = (x - 63.5f) / 63.5f, dy = (y - 63.5f) / 63.5f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                return new Color(1f, 1f, 1f, a * a);
            }));
            // The three torn pieces of the drawing of Mira and her brother, cut again whenever
            // the drawing changes (the file keeps its .meta, so scene references stay the same).
            for (int piece = 1; piece <= 3; piece++)
            {
                string path = Generated + "Drawing_Piece_" + piece + ".png";
                if (File.Exists(path) && File.GetLastWriteTimeUtc(path) > File.GetLastWriteTimeUtc(DrawingArt)) continue;
                Texture2D texture = TornPiece(DrawingArt, piece);
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                made = true;
            }
            if (!made) return;
            AssetDatabase.Refresh();
            foreach (string name in new[] { "Solid", "Glow", "Drawing_Piece_1", "Drawing_Piece_2", "Drawing_Piece_3" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(Generated + name + ".png");
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }

        internal static bool WriteOnce(string path, System.Func<Texture2D> make)
        {
            if (File.Exists(path)) return false;
            Texture2D texture = make();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            return true;
        }

        internal static Texture2D Paint(int w, int h, System.Func<int, int, Color> color)
        {
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    texture.SetPixel(x, y, color(x, y));
            texture.Apply();
            return texture;
        }

        // The drawing from the cutscene: Mira (left) holding hands with her brother (right).
        // Piece 3 (the locker piece) is the right part with the boy, the sun and the school.
        // Pieces 1 and 2 are Mira's top and bottom on the left. Torn seams are jagged and darker.
        internal static Texture2D TornPiece(string path, int piece)
        {
            var source = new Texture2D(2, 2);
            source.LoadImage(File.ReadAllBytes(path));
            int w = source.width, h = source.height;
            var result = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                float seamX = w * 0.465f + 7f * Mathf.Sin(y * 0.11f) + 4f * Mathf.Sin(y * 0.43f + 1f) + 2f * Mathf.Sin(y * 1.7f);
                for (int x = 0; x < w; x++)
                {
                    float seamY = h * 0.42f + 7f * Mathf.Sin(x * 0.13f) + 4f * Mathf.Sin(x * 0.47f + 2f) + 2f * Mathf.Sin(x * 1.9f);
                    int owner = x > seamX ? 3 : (y > seamY ? 1 : 2);
                    Color c = source.GetPixel(x, y);
                    if (owner != piece) c = new Color(0f, 0f, 0f, 0f);
                    else
                    {
                        float edge = owner == 3 ? x - seamX : Mathf.Min(seamX - x, Mathf.Abs(y - seamY));
                        if (edge < 2.5f) c = new Color(c.r * 0.72f, c.g * 0.66f, c.b * 0.6f, c.a);
                    }
                    result.SetPixel(x, y, c);
                }
            }
            result.Apply();
            Object.DestroyImmediate(source);
            return result;
        }

        // ---------- UI helpers ----------

        // The "E" interaction prompt image that follows the thing Mira can use.
        // The Skip button for the cutscenes and talks (bottom right, shared parchment button art)
        // and the black "Skipping..." cover. Above every other canvas, the cutscene's included.
        internal static CutsceneSkip BuildSkipButton(Transform parent, PlaygroundStory playground, SchoolStory school)
        {
            Canvas canvas = NewCanvas("Skip Canvas", 95, true);
            canvas.transform.SetParent(parent, false);
            var skip = canvas.gameObject.AddComponent<CutsceneSkip>();
            skip.playground = playground;
            skip.school = school;

            RectTransform cover = UIRect("Skipping Cover", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            cover.gameObject.AddComponent<Image>().color = Color.black;
            Label("Skipping Text", cover, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 80f),
                40, TextAnchor.MiddleCenter, new Color(0.85f, 0.8f, 0.72f)).text = "Skipping...";
            skip.cover = cover.gameObject;

            RectTransform buttonRect = UIRect("Skip Button", canvas.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-30f, 30f), new Vector2(200f, 93f), new Vector2(1f, 0f));
            var image = buttonRect.gameObject.AddComponent<Image>();
            image.sprite = Asset<Sprite>("Assets/Shared/UI/Gaming System/Distorted-Hint/Sprites/Next-Blank.png");
            var button = buttonRect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            Label("Skip Text", buttonRect, Vector2.zero, Vector2.one, new Vector2(0f, 2f), new Vector2(-30f, -20f),
                30, TextAnchor.MiddleCenter, new Color(74f / 255f, 38f / 255f, 26f / 255f)).text = "Skip  (Tab)";
            UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, skip.Skip);
            skip.skipButton = buttonRect.gameObject;
            return skip;
        }

        internal static InteractionPrompt BuildPrompt(Transform parent)
        {
            Canvas canvas = NewCanvas("Interaction Prompt Canvas", 60, false);
            canvas.transform.SetParent(parent, false);
            var prompt = canvas.gameObject.AddComponent<InteractionPrompt>();
            prompt.image = UIRect("Prompt", canvas.transform, Center, Center, Vector2.zero, new Vector2(450f, 75f)).gameObject.AddComponent<Image>();
            prompt.image.preserveAspect = true;
            prompt.image.raycastTarget = false;
            prompt.image.enabled = false;
            return prompt;
        }

        internal static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        internal static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        internal static readonly Vector2 Top = new Vector2(0.5f, 1f);

        internal static Canvas NewCanvas(string name, int order, bool clickable)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            Canvas canvas = obj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = obj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            if (clickable) obj.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        internal static RectTransform UIRect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 position, Vector2 size, Vector2? pivot = null)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)obj.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.pivot = pivot ?? Center;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        internal static Image Fill(string name, Transform parent, Color color)
        {
            var image = UIRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        internal static Image Picture(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size, Color color)
        {
            var image = UIRect(name, parent, Center, Center, position, size).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        internal static Text Label(string name, Transform parent, Vector2 min, Vector2 max, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, Color color)
        {
            var text = UIRect(name, parent, min, max, position, size).gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        // ---------- World helpers ----------

        internal static Transform Group(GameObject parent, string name)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent.transform, false);
            return group;
        }

        internal static T Asset<T>(string path) where T : Object
        {
            T item = AssetDatabase.LoadAssetAtPath<T>(path);
            if (!item) throw new System.InvalidOperationException("Missing school asset: " + path);
            return item;
        }

        internal static SchoolSpot Spot(Transform parent, string name, Kind kind, string label, float x, float width, SchoolStory story)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = new Vector3(x, -0.5f, 0f);
            var box = obj.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(width, 6f);
            SchoolSpot spot = obj.AddComponent<SchoolSpot>();
            spot.kind = kind;
            spot.label = label;
            spot.story = story;
            return spot;
        }

        internal static GameObject Character(Transform parent, string name, string folder, Vector3 position, float height)
        {
            string path = "Assets/Shared/Prefabs/Characters/" + folder + "/" + name;
            Sprite first = AssetDatabase.LoadAllAssetsAtPath(path + ".png").OfType<Sprite>().First();
            var actor = new GameObject(name);
            actor.transform.SetParent(parent, false);
            actor.transform.position = position;
            actor.transform.localScale = Vector3.one * height / first.bounds.size.y;
            var art = actor.AddComponent<SpriteRenderer>();
            art.sprite = first;
            art.sortingLayerName = "Characters";
            art.sortingOrder = 6;
            actor.AddComponent<Animator>().runtimeAnimatorController = Asset<RuntimeAnimatorController>(path + "_0.controller");
            actor.SetActive(false);
            return actor;
        }

        // Places a sprite so that the visible (non-transparent) part is `width` wide and the
        // given point of that visible part (anchor: 0..1 from left / from bottom) sits at `point`.
        internal static SpriteRenderer Place(Transform parent, string name, string path, float width, Vector2 point, Vector2 anchor, string layer, int order)
        {
            Sprite sprite = Asset<Sprite>(path);
            Rect o = Opaque(sprite);
            Bounds b = sprite.bounds;
            float scale = width / (o.width * b.size.x);
            var local = new Vector2(b.min.x + (o.x + anchor.x * o.width) * b.size.x, b.min.y + (o.y + anchor.y * o.height) * b.size.y);
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, true);
            obj.transform.localScale = Vector3.one * scale / Mathf.Max(0.0001f, parent.lossyScale.x);
            obj.transform.position = (Vector3)(point - local * scale);
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            return sr;
        }

        // Stretches a strip (floor, wall, beam) so its visible part spans left..right,
        // with its visible top at `top` and a visible height of `height`.
        internal static SpriteRenderer Stretch(Transform parent, string name, string path, float left, float right, float top, float height, string layer, int order)
        {
            Sprite sprite = Asset<Sprite>(path);
            Rect o = Opaque(sprite);
            Bounds b = sprite.bounds;
            float sx = (right - left) / (o.width * b.size.x);
            float sy = height / (o.height * b.size.y);
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.localScale = new Vector3(sx, sy, 1f);
            obj.transform.position = new Vector3(left - (b.min.x + o.x * b.size.x) * sx, top - (b.min.y + (o.y + o.height) * b.size.y) * sy, 0f);
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            return sr;
        }

        internal static readonly Dictionary<string, Rect> opaque = new Dictionary<string, Rect>();

        // The visible part of a sprite's image, as fractions (x from the left, y from the bottom).
        // Read from the PNG on disk so the textures don't need Read/Write enabled.
        internal static Rect Opaque(Sprite sprite)
        {
            string path = AssetDatabase.GetAssetPath(sprite);
            Rect found;
            if (opaque.TryGetValue(path, out found)) return found;
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            Color32[] pixels = texture.GetPixels32();
            int w = texture.width, h = texture.height;
            int minX = w, minY = h, maxX = -1, maxY = -1;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (pixels[y * w + x].a < 25) continue;
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            Object.DestroyImmediate(texture);
            found = maxX < 0 ? new Rect(0f, 0f, 1f, 1f)
                : new Rect((float)minX / w, (float)minY / h, (float)(maxX - minX + 1) / w, (float)(maxY - minY + 1) / h);
            opaque[path] = found;
            return found;
        }
    }
}
