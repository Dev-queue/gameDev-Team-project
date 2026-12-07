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
        const string HintPrefabs = "Assets/Shared/UI/Gaming System/Distorted-Hint/Prefabs/";
        const int GroundLayer = 3; // the layer the playground ground uses and Mira's WhatIsGround checks
        const float Floor = -3f;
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

            story.dialogue = BuildDialogue(story);
            story.cutscene = BuildCutscene(camera, follow, mira.transform);
            BuildToolsAndHints(story);
            story.spots = schoolRoot.GetComponentsInChildren<SchoolSpot>(true);

            GameObject hudPrefab = Asset<GameObject>("Assets/Shared/Prefabs/GamePlayHUD.prefab");
            var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, scene);
            hud.name = "GamePlayHUD";

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Level 3 school scene built: " + scene.path);
        }

        // ---------- Camera, walls and floor ----------

        static Camera BuildCamera()
        {
            var obj = new GameObject("Main Camera") { tag = "MainCamera" };
            Camera camera = obj.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4.6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.055f, 0.045f, 0.06f);
            obj.AddComponent<AudioListener>();
            var follow = obj.AddComponent<CameraFollow>();
            follow.Cameraspeed = 8f;
            follow.minX = -4.8f;   // left wall at -13, half of a 16:9 view is about 8.2
            follow.maxX = 109.8f;  // right wall at 118
            follow.minY = 0.2f;
            follow.maxY = 0.2f;
            return camera;
        }

        static void BuildWalls(Transform parent)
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
        static readonly Vector2[] GroundPieces =
        {
            new Vector2(-14f, 56f), new Vector2(58.6f, 74f), new Vector2(76.8f, 96f), new Vector2(98.4f, 119f)
        };

        static void BuildFloor(Transform parent, SchoolStory story)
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
                ground.AddComponent<BoxCollider2D>().size = new Vector2(b - a, 1f);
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

        static void Wall(Transform parent, string name, float x)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = new Vector3(x, 0f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.4f, 14f);
        }

        // ---------- Mira ----------

        static GameObject BuildMira(Transform parent)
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

        static AudioSource ChildAudio(GameObject owner, string name)
        {
            Transform child = owner.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);
            return child ? child.GetComponent<AudioSource>() : null;
        }

        // ---------- Sections ----------

        static void BuildEntrance(Transform parent, Transform characters, SchoolStory story)
        {
            Place(parent, "Entrance Door (open)", School + "Doors/11_school_door_open.png", 3.2f, new Vector2(-10.6f, Floor), Bottom, "Scenery", 2);
            Place(parent, "Window", School + "Interior/07_school_window.png", 2.6f, new Vector2(-5f, 0.9f), Center, "Scenery", 1);
            Place(parent, "Bulletin Board", School + "Interior/08_school_bulletin_board.png", 2.8f, new Vector2(0.5f, 0.6f), Center, "Scenery", 1);
            Place(parent, "Wall Lantern 1", Art + "PlaygroundEnvironment/School Entrance/04_school_wall_lantern.png", 0.55f, new Vector2(-7.4f, 1.6f), Center, "Scenery", 2);
            Place(parent, "Wall Lantern 2", Art + "PlaygroundEnvironment/School Entrance/04_school_wall_lantern.png", 0.55f, new Vector2(3.6f, 1.6f), Center, "Scenery", 2);
            Place(parent, "Hanging Wires", Loose + "schoolwire.png", 3f, new Vector2(-2f, 4.4f), Top, "Foreground", 1);
            Place(parent, "Window 2", School + "Interior/07_school_window.png", 2.6f, new Vector2(5.5f, 0.9f), Center, "Scenery", 1);

            // The Echo (shared character) appears with the hints.
            story.echo = Character(characters, "The Echo", "Echo", new Vector3(-11.6f, -2.2f, 0f), 1.1f);
        }

        static void BuildLockers(Transform parent, Transform triggers, SchoolStory story)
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
            locker.glow = Place(lockerObj.transform, "Piece Glow", School + "Story Props/06_Drawing_Fragment.png", 1.1f, new Vector2(21.25f, Floor + 1.9f), Center, "Props", 1);
            locker.glow.color = new Color(1f, 0.85f, 0.45f, 0.4f);
            locker.drawingPiece = Place(lockerObj.transform, "Last Drawing Piece", School + "Story Props/06_Drawing_Fragment.png", 0.6f, new Vector2(21.25f, Floor + 1.9f), Center, "Props", 2);
            locker.creak = lockerObj.AddComponent<AudioSource>();
            locker.creak.playOnAwake = false;
            locker.creak.clip = Asset<AudioClip>(Audio + "door-open-close-fx_C#_major.wav");
            locker.creak.pitch = 0.6f;
            locker.creak.volume = 0.7f;
            story.locker = locker;

            Spot(triggers, "Locker Sight", Kind.LockerSight, "", 16.5f, 2f, story);
            Spot(triggers, "Take the Drawing Piece", Kind.Drawing, "Last drawing piece", 21f, 2.6f, story);
            Spot(triggers, "Locker Gate Message", Kind.Gate, "", 24f, 1.2f, story);

            // Until the cutscene has played, Mira cannot leave the locker hall.
            var gate = new GameObject("Locker Gate");
            gate.transform.SetParent(triggers, false);
            gate.transform.position = new Vector3(24.9f, 0f, 0f);
            var gateBox = gate.AddComponent<BoxCollider2D>();
            gateBox.size = new Vector2(0.4f, 14f);
            story.lockerGate = gateBox;
        }

        static void BuildClassroom(Transform parent, Transform characters, Transform triggers, SchoolStory story)
        {
            Place(parent, "Classroom Door", School + "Doors/09_School_Door_Frame.png", 2.4f, new Vector2(32f, Floor), Bottom, "Scenery", 2);
            Place(parent, "Chalkboard", Loose + "school board.png", 4.4f, new Vector2(40.5f, 0.9f), Center, "Scenery", 2);
            Place(parent, "Student Desk 1", Loose + "7db5392f-3616-4f3a-9cbe-626e5895c37d.png", 1.9f, new Vector2(38.4f, Floor), Bottom, "Props", 2);
            Place(parent, "Chair 1", Loose + "51b058aa-6714-4224-97bf-741843d75aa3.png", 0.95f, new Vector2(39.9f, Floor), Bottom, "Props", 3);
            Place(parent, "Student Desk 2", Loose + "7db5392f-3616-4f3a-9cbe-626e5895c37d.png", 1.9f, new Vector2(42.6f, Floor), Bottom, "Props", 2);
            Place(parent, "Chair 2", Loose + "51b058aa-6714-4224-97bf-741843d75aa3.png", 0.95f, new Vector2(44.1f, Floor), Bottom, "Props", 3);
            Place(parent, "Book", Loose + "schoolbook.png", 0.7f, new Vector2(38.4f, Floor + 1.25f), Bottom, "Props", 4);
            Place(parent, "Paper", Loose + "schoolpaper.png", 0.8f, new Vector2(36.4f, Floor), Bottom, "Props", 1);
            Place(parent, "Hanging Wires", Loose + "schoolwire.png", 2.6f, new Vector2(46f, 4.4f), Top, "Foreground", 1);

            // The classmate: a dark, see-through child shape facing the doorway. Mira's
            // shared idle sprite is reused because the project has no classmate artwork.
            GameObject miraPrefab = Asset<GameObject>("Assets/Shared/Prefabs/Animated Mira/Mira.prefab");
            var classmate = new GameObject("Classmate (NPC)");
            classmate.transform.SetParent(characters, false);
            classmate.transform.position = new Vector3(47f, MiraY, 0f);
            classmate.transform.localScale = new Vector3(1.8f, 1.32f, 1f);
            var art = classmate.AddComponent<SpriteRenderer>();
            art.sprite = miraPrefab.GetComponent<SpriteRenderer>().sprite;
            art.color = new Color(0.32f, 0.36f, 0.5f, 0.75f);
            art.flipX = true;
            art.sortingLayerName = "Characters";
            art.sortingOrder = 2;
            story.classmate = art;
            Spot(triggers, "Classmate Sees Mira", Kind.Classmate, "", 44.2f, 2.4f, story);

            var entrance = new GameObject("Chaser Entrance (classroom door)");
            entrance.transform.SetParent(triggers, false);
            entrance.transform.position = new Vector3(32f, -1.6f, 0f);
            story.chaserEntrance = entrance.transform;
        }

        static void BuildCorridor(Transform parent, Transform triggers, SchoolStory story)
        {
            foreach (float x in new[] { 54f, 70f, 90f })
                Place(parent, "Window", School + "Interior/07_school_window.png", 2.6f, new Vector2(x, 0.9f), Center, "Scenery", 1);
            foreach (float x in new[] { 62f, 80.5f, 101.5f })
                Place(parent, "Locker Bank", School + "Lockers/01_Locker_Bank.png", 3.5f, new Vector2(x, Floor), Bottom, "Scenery", 2);
            Place(parent, "Empty Locker", School + "Lockers/02_Empty_Locker_Body.png", 1.2f, new Vector2(92.5f, Floor), Bottom, "Scenery", 2);
            Place(parent, "Bulletin Board", School + "Interior/08_school_bulletin_board.png", 2.6f, new Vector2(108f, 0.6f), Center, "Scenery", 1);
            Place(parent, "Hanging Wires", Loose + "schoolwire.png", 3f, new Vector2(67f, 4.4f), Top, "Foreground", 1);
            Place(parent, "Hanging Wires", Loose + "schoolwire.png", 3f, new Vector2(97f, 4.4f), Top, "Foreground", 1);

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
            }

            // The exit. It starts closed and opens when Mira throws herself at it.
            story.exitDoor = Place(parent, "Exit Door", School + "Doors/08_School_Exit_Door.png", 3.4f, new Vector2(115.9f, Floor), Bottom, "Scenery", 3);
            story.exitDoorOpen = Asset<Sprite>(Loose + "school exit.png");
            Spot(triggers, "Exit", Kind.Exit, "", 115f, 2f, story);

            foreach (float x in new[] { 52f, 60.5f, 79f, 100.5f })
                Spot(triggers, "Checkpoint", Kind.Checkpoint, "", x, 1.5f, story).transform.position = new Vector3(x, -1.6f, 0f);
        }

        static void BuildPickups(Transform parent, SchoolStory story)
        {
            // The second heart bullet (the first one is in the playground).
            SchoolSpot bullet = Spot(parent, "School Heart Bullet", Kind.Item, "School Heart Bullet", 35.5f, 1.6f, story);
            Place(bullet.transform, "Heart Bullet Art", Art + "PlaygroundEnvironment/Interactables/02_Heart_Bullet.png", 0.45f, new Vector2(35.5f, Floor + 0.35f), Center, "Props", 6);
            SchoolSpot plane = Spot(parent, "Paper Airplane", Kind.Item, "Paper Airplane", 86f, 1.8f, story);
            Place(plane.transform, "Paper Airplane Art", "Assets/Shared/UI/Gaming System/Distorted-Tool-HUD/Distorted-Tool-HUD/Icons/Paper-Airplane.png", 0.8f, new Vector2(86f, Floor + 1.75f), Bottom, "Props", 6);
            story.shotArt = Asset<Sprite>(Art + "PlaygroundEnvironment/Interactables/02_Heart_Bullet.png");
        }

        static void BuildChaser(Transform parent, SchoolStory story)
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

        static void BuildSounds(SchoolStory story)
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

        static void BuildToolsAndHints(SchoolStory story)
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
            Zone("Take the Piece", 21f, 6f, Stage.Drawing, Stage.Drawing, "Stand at the open locker and press E to take the last drawing piece.");
            Zone("Classroom", 40f, 12f, Stage.Classroom, Stage.Classroom, "Someone is waiting in the classroom.");
            Zone("Run", 82f, 64f, Stage.Chase, Stage.Chase, "Run right to the exit and jump the broken floor.",
                "F fires the heartgun: the Chaser is stunned for 3 seconds.",
                "Q uses the pocket watch: the Chaser waits for 3 seconds. Hiding will not stop it.");
        }

        // ---------- Dialogue (Lab 9) ----------

        static SchoolDialogue BuildDialogue(SchoolStory story)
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
            dialogue.playerRB = story.playerBody;
            dialogue.movement = story.movement;
            panel.gameObject.SetActive(false);
            return dialogue;
        }

        // ---------- Cutscene "The Drawing" (GDD 5.2) ----------

        static DrawingCutscene BuildCutscene(Camera camera, CameraFollow follow, Transform mira)
        {
            Canvas canvas = NewCanvas("Cutscene Canvas", 90, false);
            var cut = canvas.gameObject.AddComponent<DrawingCutscene>();
            cut.sceneCamera = camera;
            cut.follow = follow;
            cut.mira = mira;

            RectTransform root = UIRect("Screen", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            cut.root = root.gameObject;
            cut.darkOverlay = Fill("Dark", root, new Color(0f, 0f, 0f, 0f));

            Sprite fragment = Asset<Sprite>(School + "Story Props/06_Drawing_Fragment.png");
            Sprite drawing = Asset<Sprite>(School + "Story Props/07_Completed_Drawing_Twins.png");
            cut.drawingGroup = UIRect("Drawing", root, Center, Center, new Vector2(0f, 40f), new Vector2(760f, 560f));
            cut.drawingGroup.gameObject.AddComponent<CanvasGroup>();
            cut.pieceOne = Picture("Piece 1", cut.drawingGroup, fragment, new Vector2(-200f, 0f), new Vector2(250f, 350f), Color.white).rectTransform;
            cut.pieceOne.localEulerAngles = new Vector3(0f, 0f, 3f);
            cut.pieceTwo = Picture("Piece 2", cut.drawingGroup, fragment, new Vector2(0f, 0f), new Vector2(250f, 350f), Color.white).rectTransform;
            cut.pieceTwo.localScale = new Vector3(-1f, 1f, 1f);
            cut.pieceThree = Picture("Piece 3 (from the locker)", cut.drawingGroup, fragment, new Vector2(200f, 0f), new Vector2(250f, 350f), Color.white).rectTransform;
            cut.pieceThree.localEulerAngles = new Vector3(0f, 0f, -4f);
            cut.fullDrawing = Picture("Completed Drawing", cut.drawingGroup, drawing, Vector2.zero, new Vector2(740f, 545f), new Color(1f, 1f, 1f, 0f));

            // Flashback 1: two swings moving together, someone blurry beside her, laughter.
            Color memory = new Color(0.85f, 0.78f, 0.7f);
            string equipment = Art + "PlaygroundEnvironment/Equipment/";
            cut.swingsFlashback = Flashback("Flashback - Swings", root);
            Picture("Swing Frame", cut.swingsFlashback.transform, Asset<Sprite>(equipment + "20_Swing_Frame.png"), Vector2.zero, new Vector2(820f, 600f), memory);
            cut.leftSeat = Picture("Left Seat", cut.swingsFlashback.transform, Asset<Sprite>(equipment + "21_Left_Swing_Seat.png"), new Vector2(-130f, 210f), new Vector2(200f, 380f), memory).rectTransform;
            cut.rightSeat = Picture("Right Seat", cut.swingsFlashback.transform, Asset<Sprite>(equipment + "22_Right_Swing_Seat.png"), new Vector2(130f, 210f), new Vector2(200f, 380f), memory).rectTransform;
            cut.leftSeat.pivot = cut.rightSeat.pivot = new Vector2(0.5f, 1f);

            // Flashback 2: a small hand letting go. The two halves of the drawing drift apart.
            cut.handsFlashback = Flashback("Flashback - Hands", root);
            cut.leftHand = Half("Mira's Half", cut.handsFlashback.transform, drawing.texture, new Rect(0f, 0f, 0.5f, 1f), new Vector2(-185f, 0f), memory);
            cut.rightHand = Half("His Half", cut.handsFlashback.transform, drawing.texture, new Rect(0.5f, 0f, 0.5f, 1f), new Vector2(185f, 0f), memory);

            // Flashback 3: a car light in the dark.
            cut.carFlashback = Flashback("Flashback - Car Light", root);
            cut.headlights = UIRect("Headlights", cut.carFlashback.transform, Center, Center, Vector2.zero, new Vector2(600f, 200f));
            Sprite knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            Picture("Left Light", cut.headlights, knob, new Vector2(-150f, 0f), new Vector2(170f, 170f), new Color(1f, 0.95f, 0.75f));
            Picture("Right Light", cut.headlights, knob, new Vector2(150f, 0f), new Vector2(170f, 170f), new Color(1f, 0.95f, 0.75f));

            cut.flashOverlay = Fill("White Flash", root, new Color(1f, 1f, 1f, 0f));
            cut.topBar = UIRect("Top Bar", root, new Vector2(0f, 1f), Vector2.one, Vector2.zero, Vector2.zero, new Vector2(0.5f, 1f));
            cut.topBar.gameObject.AddComponent<Image>().color = Color.black;
            cut.bottomBar = UIRect("Bottom Bar", root, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0f));
            cut.bottomBar.gameObject.AddComponent<Image>().color = Color.black;
            cut.caption = Label("Caption", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 175f), new Vector2(1500f, 110f), 34, TextAnchor.MiddleCenter, Color.white);
            cut.caption.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.8f);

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

        static CanvasGroup Flashback(string name, Transform parent)
        {
            RectTransform rect = UIRect(name, parent, Center, Center, Vector2.zero, new Vector2(900f, 640f));
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            rect.gameObject.SetActive(false);
            return group;
        }

        static RectTransform Half(string name, Transform parent, Texture texture, Rect uv, Vector2 position, Color color)
        {
            RectTransform rect = UIRect(name, parent, Center, Center, position, new Vector2(370f, 545f));
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.uvRect = uv;
            image.color = color;
            return rect;
        }

        // ---------- UI helpers ----------

        static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        static readonly Vector2 Top = new Vector2(0.5f, 1f);

        static Canvas NewCanvas(string name, int order, bool clickable)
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

        static RectTransform UIRect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 position, Vector2 size, Vector2? pivot = null)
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

        static Image Fill(string name, Transform parent, Color color)
        {
            var image = UIRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        static Image Picture(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size, Color color)
        {
            var image = UIRect(name, parent, Center, Center, position, size).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        static Text Label(string name, Transform parent, Vector2 min, Vector2 max, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, Color color)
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

        static Transform Group(GameObject parent, string name)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent.transform, false);
            return group;
        }

        static T Asset<T>(string path) where T : Object
        {
            T item = AssetDatabase.LoadAssetAtPath<T>(path);
            if (!item) throw new System.InvalidOperationException("Missing school asset: " + path);
            return item;
        }

        static SchoolSpot Spot(Transform parent, string name, Kind kind, string label, float x, float width, SchoolStory story)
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

        static GameObject Character(Transform parent, string name, string folder, Vector3 position, float height)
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
        static SpriteRenderer Place(Transform parent, string name, string path, float width, Vector2 point, Vector2 anchor, string layer, int order)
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
        static SpriteRenderer Stretch(Transform parent, string name, string path, float left, float right, float top, float height, string layer, int order)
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

        static readonly Dictionary<string, Rect> opaque = new Dictionary<string, Rect>();

        // The visible part of a sprite's image, as fractions (x from the left, y from the bottom).
        // Read from the PNG on disk so the textures don't need Read/Write enabled.
        static Rect Opaque(Sprite sprite)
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
