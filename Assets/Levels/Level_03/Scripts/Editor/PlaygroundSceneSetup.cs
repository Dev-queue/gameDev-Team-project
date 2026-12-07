using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Kind = Levels.Level3.PlaygroundSpot.Kind;

namespace Levels.Level3
{
    // The editor connects the existing playground markers once. The game only needs
    // the two MonoBehaviours and the references shown in their Inspectors.
    [InitializeOnLoad]
    public class PlaygroundSceneSetup : IProcessSceneWithReport
    {
        static bool IsPlayground(Scene scene) =>
            scene.name == "Level3Playground" || scene.name == "SampleScene";
        const string Props = "Assets/Levels/Level_03/MusicBox/";

        static PlaygroundSceneSetup()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode) return;
                Prepare(SceneManager.GetActiveScene());
                // Prefab and scene objects can finish loading on the next editor tick.
                EditorApplication.delayCall += () =>
                {
                    if (EditorApplication.isPlaying) Prepare(SceneManager.GetActiveScene());
                };
            };
        }

        public int callbackOrder { get { return 0; } }
        public void OnProcessScene(Scene scene, BuildReport report) { Prepare(scene); }

        [MenuItem("Tools/Level 3/Set Up Playground")]
        static void SetUp()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!IsPlayground(scene) || EditorApplication.isPlaying) return;
            Prepare(scene);
            EditorSceneManager.MarkSceneDirty(scene);
        }

        static T Asset<T>(string path) where T : Object
        {
            T item = AssetDatabase.LoadAssetAtPath<T>(path);
            if (!item) throw new System.InvalidOperationException("Missing playground asset: " + path);
            return item;
        }

        static PlaygroundSpot Spot(GameObject obj, Kind kind, string label, PlaygroundStory story)
        {
            BoxCollider2D trigger = obj.GetComponent<BoxCollider2D>();
            if (!trigger) trigger = obj.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            Vector3 scale = obj.transform.lossyScale;
            trigger.offset = Vector2.zero;
            trigger.size = new Vector2(2.2f / Mathf.Abs(scale.x), (kind == Kind.Arrival ? 14f : 4f) / Mathf.Abs(scale.y));
            PlaygroundSpot spot = obj.AddComponent<PlaygroundSpot>();
            spot.kind = kind;
            spot.label = label;
            spot.story = story;
            return spot;
        }

        static GameObject Picture(Transform parent, string name, Sprite sprite, Vector3 offset, float width)
        {
            GameObject obj = new GameObject(name);
            obj.transform.position = parent.position + offset;
            obj.transform.localScale = Vector3.one * width / sprite.bounds.size.x;
            obj.transform.SetParent(parent, true);
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder = 16;
            return obj;
        }

        static GameObject Character(Transform parent, string name, string folder, Vector3 position, float height)
        {
            string path = "Assets/Shared/Prefabs/Characters/" + folder + "/" + name;
            Sprite first = AssetDatabase.LoadAllAssetsAtPath(path + ".png").OfType<Sprite>().First();
            GameObject actor = Picture(parent, name, first, position - parent.position, height * first.bounds.size.x / first.bounds.size.y);
            actor.GetComponent<SpriteRenderer>().sortingLayerName = "Characters";
            actor.AddComponent<Animator>().runtimeAnimatorController = Asset<RuntimeAnimatorController>(path + "_0.controller");
            actor.SetActive(false);
            return actor;
        }

        static void ConnectRespawnZones(PlaygroundStory story)
        {
            foreach (var zone in story.gameObject.scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<PlaygroundRespawnZone>(true)))
            {
                zone.story = story;
            }
        }

        static void ConfigureRoute(PlaygroundStory story)
        {
            var scene = story.gameObject.scene;
            if (scene.name == "SampleScene")
            {
                PlaygroundRoute.Arrange(story);
                return;
            }

            var transforms = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
            BindHazard("10_Lake_Pond", "Lake Contact", "Mira slipped into the lake.");
            BindHazard("26_Harmful_Pen", "Harmful Pen Contact", "Watch for the sharp pen on the path.");
            BindHazard("Electrical Wires Contact", null, "Mira touched the wires.");

            void BindHazard(string name, string oldName, string message)
            {
                Transform target = transforms.FirstOrDefault(t => t.name == name);
                if (oldName != null)
                {
                    foreach (var old in transforms.Where(t => t.name == oldName))
                        foreach (var trigger in old.GetComponents<Collider2D>())
                            if (trigger.isTrigger) trigger.enabled = false;
                }
                if (!target) return;
                var box = target.GetComponent<BoxCollider2D>();
                if (!box && oldName != null)
                {
                    var art = target.GetComponent<SpriteRenderer>();
                    if (!art || !art.sprite) return;
                    var bounds = art.sprite.bounds;
                    box = target.gameObject.AddComponent<BoxCollider2D>();
                    box.offset = bounds.center;
                    box.size = new Vector2(bounds.size.x * 0.8f, bounds.size.y * 0.7f);
                    box.isTrigger = true;
                }
                if (!box || !box.isTrigger) return;
                var hazard = target.GetComponent<PlaygroundObstacle>();
                if (!hazard) hazard = target.gameObject.AddComponent<PlaygroundObstacle>();
                hazard.story = story;
                hazard.message = message;
            }
        }

        static void ConnectInteractionArt(PlaygroundStory story)
        {
            const string art = "Assets/Shared/UI/Gaming System/Distorted-Tool-HUD/Distorted-Tool-HUD/Interaction-Prompts/";
            story.repairPrompt = AssetDatabase.LoadAssetAtPath<Texture2D>(art + "Music-Box-Parts.png");
            story.playPrompt = AssetDatabase.LoadAssetAtPath<Texture2D>(art + "Music-Box.png");
            story.interactionKey = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Shared/UI/Gaming System/Help/Interact_Key.png");
        }

        static void Prepare(Scene scene)
        {
            if (!IsPlayground(scene)) return;
            GameObject root = scene.GetRootGameObjects().FirstOrDefault(o => o.name == "Playground");
            if (!root) return;
            var existing = root.GetComponent<PlaygroundStory>();
            if (existing)
            {
                ConnectRespawnZones(existing);
                ConfigureRoute(existing);
                PlaygroundHintsSetup.Connect(existing);
                PlaygroundToolsSetup.Connect(existing);
                ConnectInteractionArt(existing);
                return;
            }
            // Some markers are scene roots. Limit every lookup to this scene.
            var objects = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Transform>(true)).ToArray();
            GameObject Find(string name) { return objects.First(t => t.name == name).gameObject; }

            PlaygroundStory story = root.AddComponent<PlaygroundStory>();
            story.playerBody = Find("Mira").GetComponent<Rigidbody2D>();
            story.movement = story.playerBody.GetComponent<PlayerControl>();
            story.rightSwing = Find("22_Right_Swing_Seat").GetComponent<Animator>();
            story.rightSwing.enabled = false;
            story.sounds = root.AddComponent<AudioSource>();
            story.sounds.playOnAwake = false;
            story.creak = Asset<AudioClip>("Assets/Levels/Level_03/Audio/swing-moving-horror-sfx.wav");
            story.laughter = Asset<AudioClip>("Assets/Levels/Level_03/Audio/metro-boomin-type-sfx-children-laughter.wav");
            story.whisper = Asset<AudioClip>("Assets/Levels/Level_03/Audio/DontLeaveMeLow.wav");
            story.melody = Asset<AudioClip>(Props + "TwinsMelody.wav");
            story.doors = Find("School Entrance Doors").GetComponent<SpriteRenderer>();
            story.openDoor = Asset<Sprite>("Assets/Levels/Level_03/Art/School/Doors/11_school_door_open.png");
            Transform characters = Find("Characters").transform;
            story.forgotten = Character(characters, "The Forgotten", "Forgotten", new Vector3(-2.5f,-5.8f,0), 2.5f);
            story.echo = Character(characters, "The Echo", "Echo", new Vector3(-4.5f,-4.8f,0), 1.1f);
            story.plank = Find("Seesaw Plank Pivot").transform;
            if (scene.name == "SampleScene") story.plank.localRotation = Quaternion.Euler(0, 0, 10);
            story.mechanism = Find("Mechanism Compartment Marker");
            story.birthdayClue = Find("Birthday Code Clue");
            GameObject key = Find("Music Box Key Marker");
            if (scene.name == "SampleScene") key.transform.position = new Vector3(8,-6.5f,0);
            GameObject weight = Find("Heavy Collectible");
            GameObject second = Object.Instantiate(weight, weight.transform.parent);
            second.name = "Second Heavy Object";
            second.transform.position = new Vector3(18.8f,-6.8f,0);
            Sprite stone = weight.GetComponent<SpriteRenderer>().sprite;
            story.weightSlots = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject placed = Picture(story.plank, "Placed Weight " + (i+1), stone, Vector3.zero, 0.65f);
                placed.transform.position = story.plank.position + story.plank.right * (1.1f + i * 0.55f) + story.plank.up * 0.35f;
                placed.SetActive(false);
                story.weightSlots[i] = placed.transform;
            }

            GameObject box = Find("Broken Music Box Marker");
            GameObject stand = Find("Music Box Stand Marker");
            Picture(key.transform, "Winding Key", Asset<Sprite>(Props + "WindingKey.png"), Vector3.zero, 1.2f);
            Picture(story.mechanism.transform, "Clockwork", Asset<Sprite>(Props + "Clockwork.png"), Vector3.zero, 1.1f);
            Sprite musicBox = Asset<Sprite>(Props + "MusicBox.png");
            Picture(box.transform, "Broken Music Box", musicBox, Vector3.zero, 1.3f);
            Picture(stand.transform, "Wooden Stand", Asset<Sprite>(Props + "WoodenStand.png"), Vector3.zero, 1.8f);
            story.repairedBox = Picture(stand.transform, "Repaired Music Box", musicBox, Vector3.up * 0.75f, 1.2f);
            story.repairedBox.SetActive(false);

            Spot(Find("Swing and Laughter Cue"), Kind.Arrival, "", story);
            Spot(key, Kind.Key, "Pick up winding key", story);
            Spot(weight, Kind.Weight, "Collect heavy object", story);
            Spot(second, Kind.Weight, "Collect heavy object", story);
            Spot(Find("Seesaw Interaction"), Kind.Seesaw, "Balance seesaw", story);
            if (scene.name == "SampleScene") story.mechanism.transform.position = new Vector3(29,-6.65f,0);
            Spot(story.mechanism, Kind.Mechanism, "Take mechanism", story);
            Spot(box, Kind.Box, "Repair music box", story);
            Spot(stand, Kind.Stand, "Use music box stand", story);
            Spot(story.birthdayClue, Kind.Clue, "Read the writing", story);
            Spot(Find("Code Lock Interaction"), Kind.Lock, "Use school lock", story);
            foreach (string name in new[] {"Toy Heartgun", "Playground Heart Bullet", "Pocket Watch"})
                Spot(Find(name), Kind.Item, name, story);
            story.spots = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<PlaygroundSpot>(true)).ToArray();
            story.mechanism.SetActive(false);
            story.birthdayClue.SetActive(false);

            GameObject gate = new GameObject("Locked Door Collider");
            gate.transform.SetParent(story.doors.transform, true);
            gate.transform.position = new Vector3(story.doors.transform.position.x, -5, 0);
            story.gate = gate.AddComponent<BoxCollider2D>();
            story.gate.size = new Vector2(0.6f, 10);
            ConnectRespawnZones(story);
            ConfigureRoute(story);
            PlaygroundHintsSetup.Connect(story);
            PlaygroundToolsSetup.Connect(story);
            ConnectInteractionArt(story);
        }
    }

    class MusicBoxSpriteImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Levels/Level_03/MusicBox/")) return;
            TextureImporter importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
        }
    }
}
