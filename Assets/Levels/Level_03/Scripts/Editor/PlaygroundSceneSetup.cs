using System.Linq;
using Distorted.SystemUI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Levels.Level3.SchoolSceneSetup;

namespace Levels.Level3
{
    // Builds Level 3 Scene 1 (the playground, GDD 5.1.3) and saves it.
    // Tools > Level 3 > Build Playground Scene. It keeps the painted night backgrounds and
    // rebuilds everything else, so it is safe to run again.
    //
    // Layout, left to right (Mira walks on y = -7.5):
    //   -29 .. -18   Mira arrives in the dark playground
    //   -18 .. -4    the swings; laughter, "Don't leave me", the Forgotten, the Echo's warning
    //    -4 .. 26    falling branch, small mud, the pond (key on the broken ledge), the music box
    //    26 .. 42    heavy object, big mud, heavy object on a ledge, the seesaw (mechanism)
    //    42 .. 66    heartgun, electrical wires, heart bullet, the music box stand, pocket watch
    //    66 .. 99    falling branch, harmful pens, the code in blood, the school doors
    // The parts are in PlaygroundRoute, PlaygroundToolsSetup, PlaygroundSceneUpdate and
    // PlaygroundHintsSetup.
    public static partial class PlaygroundSceneSetup
    {
        const string LevelArt = "Assets/Levels/Level_03/Art/";
        const string PE = LevelArt + "PlaygroundEnvironment/";
        const string LevelAudio = "Assets/Levels/Level_03/Audio/";
        const string SharedSounds = "Assets/Shared/Audio/Gaming System/";
        const string GeneratedArt = "Assets/Levels/Level_03/Art/School/Generated/";
        const float Floor = -7.5f;
        const float LeftEdge = -29.5f, RightEdge = 99.5f;

        [MenuItem("Tools/Level 3/Build Playground Scene")]
        public static void Build()
        {
            if (EditorApplication.isPlaying) return;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != Level3Progress.PlaygroundScene)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(Level3Progress.PlaygroundScene, OpenSceneMode.Single);
            }

            // Keep the hand-placed night backgrounds; rebuild the rest.
            Transform backgrounds = scene.GetRootGameObjects()
                .SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                .FirstOrDefault(t => t.name == "Backgrounds");
            if (!backgrounds) throw new System.InvalidOperationException("The playground backgrounds are missing.");
            backgrounds.SetParent(null, true);
            foreach (GameObject old in scene.GetRootGameObjects())
                if (old != backgrounds.gameObject) Object.DestroyImmediate(old);
            GenerateArt();

            Camera camera = BuildPlaygroundCamera();
            var root = new GameObject("Playground");
            var story = root.AddComponent<PlaygroundStory>();
            backgrounds.SetParent(root.transform, true);
            CleanBackgrounds(backgrounds);
            Transform ground = Group(root, "Ground");
            Transform equipment = Group(root, "Equipment");
            Transform hazards = Group(root, "Hazards");
            Transform pickups = Group(root, "Pickups");
            Transform entrance = Group(root, "School Entrance");
            Transform characters = Group(root, "Characters");
            Transform triggers = Group(root, "Triggers");
            Transform checkpoints = Group(root, "Checkpoints");

            GameObject mira = BuildMira(characters);
            mira.transform.position = new Vector3(-26f, Floor + 1.3f, 0f);
            story.playerBody = mira.GetComponent<Rigidbody2D>();
            story.movement = mira.GetComponent<PlayerControl>();
            story.stats = mira.AddComponent<PlayerStats>();
            story.stats.health = mira.GetComponent<MiraHealth>();
            var hurt = new GameObject("Hurt Sound").AddComponent<AudioSource>();
            hurt.transform.SetParent(mira.transform, false);
            hurt.playOnAwake = false;
            hurt.clip = Asset<AudioClip>(SharedSounds + "lose-heart.wav");
            story.stats.hurtSound = hurt;

            var follow = camera.GetComponent<CameraFollow>();
            follow.Target = mira.transform;
            camera.transform.position = new Vector3(follow.minX, follow.minY, -10f);

            BuildGround(ground);
            BuildCheckpoints(checkpoints, story, -26f, 6f, 26f, 45f, 57f, 78f);
            BuildSwings(equipment, triggers, story);
            BuildHazards(hazards, triggers, story);
            BuildPickupsAndPuzzle(pickups, equipment, triggers, story);
            BuildSchoolEntrance(entrance, triggers, story);
            BuildCharacters(characters, story);
            BuildSounds(story);

            BuildAtmosphere(root.transform);
            story.dialogue = BuildDialogue(story.playerBody, story.movement);
            BuildScreen(story);
            BuildToolsAndHints(story);
            story.prompt = BuildPrompt(root.transform);
            BuildSkipButton(root.transform, story, null);
            story.placePrompt = Asset<Sprite>(Prompts + "Place-Heavy-Object.png");
            story.codePrompt = Asset<Sprite>(Prompts + "Enter-Code.png");
            story.repairPrompt = Asset<Sprite>(SharedPrompts + "Music-Box-Parts.png");
            story.playPrompt = Asset<Sprite>(SharedPrompts + "Music-Box.png");

            GameObject hudPrefab = Asset<GameObject>("Assets/Shared/Prefabs/GamePlayHUD.prefab");
            var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, scene);
            hud.name = "GamePlayHUD";

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Level 3 playground scene built: " + scene.path);
        }

        static Camera BuildPlaygroundCamera()
        {
            var obj = new GameObject("Main Camera") { tag = "MainCamera" };
            Camera camera = obj.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.025f, 0.04f);
            obj.AddComponent<AudioListener>();
            var follow = obj.AddComponent<CameraFollow>();
            follow.Cameraspeed = 6f;
            follow.minX = LeftEdge + 9.8f;   // half of a 16:9 view at size 5.5
            follow.maxX = RightEdge - 9.8f;
            follow.minY = -3.3f;
            follow.maxY = -3.3f;
            return camera;
        }

        // A squashed copy of the background had been used to hide a gap at x = 74.
        // Remove it and line the tiles up edge to edge instead.
        static void CleanBackgrounds(Transform backgrounds)
        {
            SpriteRenderer[] tiles = backgrounds.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (SpriteRenderer sr in tiles.Where(t => t.bounds.size.x < 5f)) Object.DestroyImmediate(sr.gameObject);
            tiles = backgrounds.GetComponentsInChildren<SpriteRenderer>(true).OrderBy(t => t.bounds.min.x).ToArray();
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].sortingLayerName = "Background";
                tiles[i].sortingOrder = i % 2; // overlapping edges draw in a fixed order
                if (i == 0) continue;
                float gap = tiles[i].bounds.min.x - (tiles[i - 1].bounds.max.x - 0.1f);
                tiles[i].transform.position -= new Vector3(gap, 0f, 0f);
            }
        }

        static void BuildCharacters(Transform characters, PlaygroundStory story)
        {
            // The Forgotten (shared character): hidden until the whisper.
            GameObject spirit = Character(characters, "The Forgotten", "Forgotten", new Vector3(-30f, Floor + 1.35f, 0f), 2.7f);
            spirit.GetComponent<SpriteRenderer>().sortingOrder = 4;
            var body = spirit.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var touch = spirit.AddComponent<BoxCollider2D>();
            touch.isTrigger = true;
            touch.size = new Vector2(touch.size.x * 0.45f, touch.size.y * 0.8f);
            var enemy = spirit.AddComponent<ForgottenEnemy>();
            enemy.story = story;
            enemy.voice = spirit.AddComponent<AudioSource>();
            enemy.voice.clip = Asset<AudioClip>(LevelAudio + "DontLeaveMeLow.wav");
            enemy.voice.loop = true;
            enemy.voice.playOnAwake = false;
            enemy.voice.volume = 0f;
            // Its aura: a cold glow around it. Inside it Mira is slowed down.
            SpriteRenderer aura = new GameObject("Aura").AddComponent<SpriteRenderer>();
            aura.transform.SetParent(spirit.transform, false);
            aura.sprite = Asset<Sprite>(GeneratedArt + "Glow.png");
            float size = enemy.auraRadius * 2f / spirit.transform.lossyScale.x;
            aura.transform.localScale = new Vector3(size / aura.sprite.bounds.size.x, size * 0.75f / aura.sprite.bounds.size.y, 1f);
            aura.color = new Color(0.45f, 0.55f, 1f, 0.15f);
            aura.sortingLayerName = "Characters";
            aura.sortingOrder = 3;
            enemy.aura = aura;
            story.forgotten = enemy;

            // The Echo (shared character): passes by with its warning, and shows with the hints.
            story.echo = Character(characters, "The Echo", "Echo", new Vector3(-20f, -4f, 0f), 1.1f);
        }

        static void BuildSounds(PlaygroundStory story)
        {
            story.sounds = story.gameObject.AddComponent<AudioSource>();
            story.sounds.playOnAwake = false;
            story.music = story.gameObject.AddComponent<AudioSource>();
            story.music.clip = Asset<AudioClip>(SharedSounds + "Distorted_Exploration_Theme_Loop.wav");
            story.music.loop = true;
            story.music.playOnAwake = true;
            story.music.volume = 0.3f;
            story.creak = Asset<AudioClip>(LevelAudio + "swing-moving-horror-sfx.wav");
            story.laughter = Asset<AudioClip>(LevelAudio + "metro-boomin-type-sfx-children-laughter.wav");
            story.whisper = Asset<AudioClip>(LevelAudio + "DontLeaveMeHigh.wav");
            story.melody = Asset<AudioClip>("Assets/Levels/Level_03/MusicBox/TwinsMelody.wav");
            story.pickup = Asset<AudioClip>(SharedSounds + "Memory_Pickup.wav");
            story.doorSound = Asset<AudioClip>(LevelAudio + "door-open-close-fx_C#_major.wav");
        }

        // ---------- Small helpers ----------

        static GameObject Trigger(Transform parent, string name, float x, float y, float width, float height)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = new Vector3(x, y, 0f);
            var box = obj.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(width, height);
            return obj;
        }

        static PlaygroundSpot Spot(Transform parent, string name, PlaygroundSpot.Kind kind, string label, float x, float width)
        {
            PlaygroundSpot spot = Trigger(parent, name, x, Floor + 2f, width, 4f).AddComponent<PlaygroundSpot>();
            spot.kind = kind;
            spot.label = label;
            return spot;
        }

        static void Solid(Transform parent, string name, float left, float right, float top, float height = 0.6f)
        {
            var obj = new GameObject(name) { layer = 3 }; // Ground, the layer Mira's ground check looks for
            obj.transform.SetParent(parent, false);
            obj.transform.position = new Vector3((left + right) / 2f, top - height / 2f, 0f);
            var box = obj.AddComponent<BoxCollider2D>();
            box.size = new Vector2(right - left, height);
            box.sharedMaterial = PlatformFriction();
        }

        static void Dim(SpriteRenderer sr, float amount)
        {
            Color c = sr.color;
            sr.color = new Color(c.r * amount, c.g * amount, c.b * (amount + 0.08f), c.a);
        }
    }
}
