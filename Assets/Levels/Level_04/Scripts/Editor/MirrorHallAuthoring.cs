using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace Levels.Level4
{
    public static class MirrorHallAuthoring
    {
        private const string Root = "Assets/Levels/Level_04/";
        private const string Art = Root + "Art/MirrorHall/";
        private const string Hall = Root + "Scenes/EndlessHouse_MirrorHall.unity";
        private const string Part1 = Root + "Scenes/EndlessHouse_Part1.unity";
        private static Sprite pixel;

        [MenuItem("Level 4/Build Mirror Hall Assets")]
        public static void Build()
        {
            var part1 = SceneManager.GetSceneByPath(Part1);
            if (!part1.isLoaded) throw new InvalidOperationException("Open EndlessHouse_Part1 before building the hall.");
            if (part1.isDirty || File.Exists(Hall)) throw new InvalidOperationException("Save Part 1 and build into a new Mirror Hall scene.");

            Directory.CreateDirectory(Art);
            string sheet = Art + "The Doppelgänger.png";
            if (!File.Exists(sheet))
                File.Copy(@"C:\Users\mohar\Desktop\SAD\hassna assets\Spritesheets - Copy\Spritesheets\The Doppelgänger.png", sheet);
            AssetDatabase.ImportAsset(sheet);
            var sprites = Slice(sheet);
            var enemy = Enemy(sprites);
            var mirrorController = MirrorController();
            var lightController = LightController();
            pixel = AssetDatabase.LoadAllAssetsAtPath(Root + "Art/PlaceholderSwatch.asset").OfType<Sprite>().First();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            var source = part1.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<MiraController>(true)).Single();
            var mira = UnityEngine.Object.Instantiate(source.gameObject).GetComponent<MiraController>();
            mira.name = "Mira";
            mira.transform.position = new Vector3(1.5f, .75f);
            var interactors = mira.GetComponentsInChildren<MiraInteractor>(true);
            for (int i = 0; i < interactors.Length; i++)
                UnityEngine.Object.DestroyImmediate(interactors[i]);
            Set(mira, "statue", null);
            var inventory = mira.gameObject.GetComponent<Inventory>() ?? mira.gameObject.AddComponent<Inventory>();
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(1.5f, 1.5f, -10f);
            var view = camera.GetComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = 5.3f;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(.025f, .019f, .05f);
            Set(camera.GetComponent<CameraFollow>(), "view", view, "target", mira.transform);

            var room = new GameObject("Mirror Hall");
            var backdrop = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "Art/BG/Endless House Mirror Hall-8.png");
            for (int i = 0; i < 3; i++)
                Visual(room.transform, "Mirror Hall backdrop", new Vector2(5f + i * 13f, 2.5f), new Vector2(13f, 8f), new Color(.54f, .49f, .67f), -12, backdrop);
            var light = Visual(room.transform, "Flickering Hall Light", new Vector2(18f, 3f), new Vector2(33f, 8f), new Color(.47f, .37f, .66f, .045f), -10);
            light.gameObject.AddComponent<Animator>().runtimeAnimatorController = lightController;
            var floor = Visual(room.transform, "Hall floor", new Vector2(18f, -.35f), new Vector2(37f, .7f), new Color(.13f, .10f, .18f), -4);
            Box(floor.transform, new Vector2(37f, .7f));
            float[] boundaryPositions = { -.4f, 36.4f };
            for (int i = 0; i < boundaryPositions.Length; i++)
            {
                float x = boundaryPositions[i];
                var bound = Child(room.transform, "Hall boundary", new Vector2(x, 2f));
                Box(bound, new Vector2(.7f, 8f));
            }

            var barrier = Child(room.transform, "Fight Checkpoint Trigger", new Vector2(18f, 0f));
            var seal = barrier.gameObject.AddComponent<WallSealer>();
            var checkpoint = Child(barrier, "Checkpoint", new Vector2(0f, .75f));
            Set(seal, "checkpoint", checkpoint);

            var slots = new MirrorSlot[4];
            float[] positions = { 10.7f, 14.3f, 21.7f, 25.3f };
            for (int i = 0; i < slots.Length; i++)
            {
                var anchor = Child(room.transform, "Dusty Mirror " + (i + 1), new Vector2(positions[i], 1.28f));
                var mirror = Child(anchor, "Glass", Vector2.zero);
                Visual(mirror, "Placeholder Mirror Frame", Vector2.zero, new Vector2(2.36f, 3.4f), new Color(.29f, .22f, .34f), -3);
                for (int j = 0; j < 5; j++)
                {
                    float offset = (j - 2f) * .42f;
                    Visual(mirror, "Pane " + j, new Vector2(offset, 0), new Vector2(.4f, 3.12f), new Color(.22f, .23f, .33f), -2);
                }
                var anim = anchor.gameObject.AddComponent<Animator>();
                anim.runtimeAnimatorController = mirrorController;
                slots[i] = anchor.gameObject.AddComponent<MirrorSlot>();
                Set(slots[i], "animator", anim);
            }
            var exit = Child(room.transform, "Level 5 (Empty Trigger)", new Vector2(34.5f, 1.5f));
            Box(exit, new Vector2(1.2f, 5f)).isTrigger = true;
            exit.gameObject.SetActive(false);
            PrefabUtility.SaveAsPrefabAssetAndConnect(room, Root + "Prefabs/MirrorHall.prefab", InteractionMode.AutomatedAction);

            Set(seal, "mira", mira, "miraAnimator", mira.GetComponentInChildren<Animator>());
            var hud = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/EndlessHouseHUD.prefab"), scene);
            var oldHud = hud.GetComponent<LevelHud>();
            oldHud.enabled = false;
            var canvas = hud.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            var scaler = hud.GetComponent<CanvasScaler>();
            var previousWidth = scaler.referenceResolution.x;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            float scale = 1f;
            if (previousWidth > 0) scale = 1920f / previousWidth;
            var layoutRects = hud.GetComponentsInChildren<RectTransform>(true);
            for (int i = 0; i < layoutRects.Length; i++)
            {
                var rect = layoutRects[i];
                if (rect == hud.transform) continue;
                rect.anchoredPosition = Round(rect.anchoredPosition * scale);
                rect.sizeDelta = Round(rect.sizeDelta * scale);
                rect.localScale = Vector3.one;
            }
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            TMP_Text objective = null;
            var labels = hud.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < labels.Length; i++)
            {
                var item = labels[i];
                item.enabled = false;
                if (item.name == "Interact Text") continue;
                var label = Label(item.transform, item.name + " TMP", item.text, Mathf.Max(14, Mathf.Round(item.fontSize * scale)), font);
                var rect = label.rectTransform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                label.color = item.color;
                if (item.name == "Objective Text") objective = label;
            }
            if (!objective) throw new InvalidOperationException("Missing Part 1 objective text.");
            objective.text = "Walk through the Mirror Hall.";
            var hearts = hud.GetComponentsInChildren<Image>(true).Where(x => x.name.StartsWith("Heart ", StringComparison.Ordinal)).OrderBy(x => x.name).ToArray();
            var hudRects = hud.GetComponentsInChildren<RectTransform>(true);
            for (int i = 0; i < hudRects.Length; i++)
            {
                var rect = hudRects[i];
                if (new[] { "WATCH Slot", "FRAGMENT I Slot", "FRAGMENT II Slot", "Hint Panel", "Interact Panel", "Help Button", "Hint Marker", "Place Fragment Prompt" }.Contains(rect.name))
                    rect.gameObject.SetActive(false);
                if (rect.parent && rect.parent.name == "MIRROR Slot" && rect.name == "Item Sprite")
                    rect.GetComponent<Image>().enabled = true;
            }
            var panel = UI(hud.transform, "Mirror QTE", new Vector2(560, 112), new Vector2(0, -230));
            Image(panel, new Color(.085f, .06f, .12f, .96f));
            var track = UI(panel, "Timing Track", new Vector2(492, 24), new Vector2(0, -14));
            Image(track, new Color(.25f, .21f, .36f));
            var zone = UI(track, "Perfect Zone", Vector2.zero, Vector2.zero);
            Image(zone, new Color(.49f, .91f, .79f));
            var cursor = UI(track, "Timing Marker", new Vector2(6, 38), Vector2.zero);
            Image(cursor, Color.white);
            var caption = Label(panel, "Reflect Prompt", "", 26, font);
            caption.rectTransform.anchoredPosition = new Vector2(0, 29);
            panel.gameObject.SetActive(false);

            var fight = new GameObject("Mirror Hall Encounter");
            var health = fight.AddComponent<FightHealth>();
            Set(health, "hearts", hearts);
            var aim = fight.AddComponent<HandMirrorAimer>();
            var reticle = Visual(fight.transform, "Hand Mirror Aim Reticle", Vector2.zero, new Vector2(.26f, .09f), new Color(.76f, .82f, .98f), 8);
            reticle.gameObject.SetActive(false);
            Set(aim, "view", view, "inventory", inventory, "reticle", reticle.transform);
            var copies = fight.AddComponent<DoppelgangerCopySpawner>();
            Set(copies, "slots", slots, "copyPrefab", enemy);
            var qte = fight.AddComponent<QTEBar>();
            Set(qte, "panel", panel.gameObject, "track", track, "marker", cursor, "perfect", zone, "label", caption);
            StyleQte(qte);
            qte.enabled = false;
            var shot = Visual(fight.transform, "Placeholder Dark Projectile", Vector2.zero, new Vector2(.22f, .15f), new Color(.95f, .57f, 1f), 9);
            shot.enabled = false;
            var projectile = fight.AddComponent<AttackProjectile>();
            Set(projectile, "visual", shot);
            var handler = fight.AddComponent<DoppelgangerController>();
            Set(handler, "walls", seal, "copies", copies, "aim", aim, "bar", qte, "health", health, "projectile", projectile,
                "mira", mira.transform, "objective", objective, "endTrigger", exit.gameObject);
            Set(fight.AddComponent<SceneTransitionTrigger>(), "health", health, "arrivalInventory", inventory);
            EditorSceneManager.SaveScene(scene, Hall);

            SceneManager.SetActiveScene(part1);
            var door = part1.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<ExitDoor>(true)).Single();
            var doorData = new SerializedObject(door);
            Set(door.gameObject.AddComponent<SceneTransitionTrigger>(), "exitDoor", door, "inventory", doorData.FindProperty("inventory").objectReferenceValue);
            EditorSceneManager.MarkSceneDirty(part1);
            EditorSceneManager.SaveScene(part1);
            EditorSceneManager.CloseScene(part1, true);
            AssetDatabase.SaveAssets();
        }

        private static Sprite[] Slice(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 106;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            var entries = new SpriteMetaData[36];
            for (int row = 0; row < 6; row++)
            for (int col = 0; col < 6; col++)
            {
                int left = Mathf.RoundToInt(col * width / 6f), right = Mathf.RoundToInt((col + 1) * width / 6f);
                int bottom = height - Mathf.RoundToInt((row + 1) * height / 6f), top = height - Mathf.RoundToInt(row * height / 6f);
                int index = row * 6 + col;
                entries[index] = new SpriteMetaData { name = "Doppelganger_" + (index + 1).ToString("00"), rect = new Rect(left, bottom, right-left, top-bottom), alignment = 9, pivot = new Vector2(.5f, .12f) };
            }
            importer.spritesheet = entries;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(x => x.name).ToArray();
        }

        private static Animator Enemy(Sprite[] frames)
        {
            var controller = AnimatorController.CreateAnimatorControllerAtPath(Art + "Doppelganger.controller");
            var machine = controller.layers[0].stateMachine;
            var idle = machine.AddState("Idle");
            idle.motion = SpriteClip("Doppelganger_Idle", frames, 0, 4, 8, true);
            var rules = new[] { ("Attack", 4, 14, 10), ("Hit", 18, 4, 10), ("Disappear", 22, 14, 10) };
            for (int i = 0; i < rules.Length; i++)
            {
                var rule = rules[i];
                controller.AddParameter(rule.Item1, AnimatorControllerParameterType.Trigger);
                var state = machine.AddState(rule.Item1);
                state.motion = SpriteClip("Doppelganger_" + rule.Item1, frames, rule.Item2, rule.Item3, rule.Item4, false);
                var transition = machine.AddAnyStateTransition(state);
                transition.AddCondition(AnimatorConditionMode.If, 0f, rule.Item1);
                transition.hasExitTime = false;
                transition.duration = 0f;
                transition.canTransitionToSelf = false;
                if (rule.Item1 == "Disappear") continue;
                var resume = state.AddTransition(idle);
                resume.hasExitTime = true;
                resume.exitTime = 1f;
                resume.duration = 0f;
                if (rule.Item1 == "Attack")
                {
                    controller.AddParameter("AttackSpeed", AnimatorControllerParameterType.Float);
                    controller.parameters = controller.parameters.Select(p => { if (p.name == "AttackSpeed") p.defaultFloat = 1f; return p; }).ToArray();
                    state.speedParameter = "AttackSpeed";
                    state.speedParameterActive = true;
                }
            }
            var copy = new GameObject("Doppelganger Copy", typeof(SpriteRenderer), typeof(Animator));
            copy.GetComponent<SpriteRenderer>().sprite = frames[0];
            copy.GetComponent<SpriteRenderer>().sortingOrder = 3;
            copy.transform.localPosition = new Vector3(0f, -1.1f);
            copy.GetComponent<Animator>().runtimeAnimatorController = controller;
            var asset = PrefabUtility.SaveAsPrefabAsset(copy, Root + "Prefabs/DoppelgangerCopy.prefab");
            UnityEngine.Object.DestroyImmediate(copy);
            return asset.GetComponent<Animator>();
        }

        public static void RefreshHallImport()
        {
            Slice(Art + "The Doppelgänger.png");
        }

        private static AnimationClip SpriteClip(string name, Sprite[] frames, int first, int count, int fps, bool loop)
        {
            var clip = new AnimationClip { frameRate = fps };
            var keys = Enumerable.Range(0, count + 1).Select(i => new ObjectReferenceKeyframe { time = (float)i / fps, value = frames[first + Mathf.Min(i, count - 1)] }).ToArray();
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, Art + name + ".anim");
            return clip;
        }

        private static AnimatorController MirrorController()
        {
            var controller = AnimatorController.CreateAnimatorControllerAtPath(Art + "HallMirror.controller");
            var machine = controller.layers[0].stateMachine;
            var intact = machine.AddState("Intact");
            var broken = machine.AddState("Shattered");
            var clip = new AnimationClip();
            clip.SetCurve("Glass/Placeholder Mirror Frame", typeof(SpriteRenderer), "m_Color.a", AnimationCurve.Linear(0, 1, .65f, .35f));
            for (int i = 0; i < 5; i++)
            {
                string child = "Glass/Pane " + i;
                float x = (i - 2f) * .42f;
                clip.SetCurve(child, typeof(Transform), "localPosition.x", AnimationCurve.Linear(0, x, .65f, x + (i - 2) * .35f));
                clip.SetCurve(child, typeof(Transform), "localPosition.y", AnimationCurve.EaseInOut(0, 0, .65f, -1.85f + i * .1f));
                clip.SetCurve(child, typeof(SpriteRenderer), "m_Color.a", AnimationCurve.Linear(0, 1, .65f, .05f));
            }
            AssetDatabase.CreateAsset(clip, Art + "Mirror_Shatter.anim");
            broken.motion = clip;
            Connect(controller, intact, broken, "Shatter");
            return controller;
        }

        private static AnimatorController LightController()
        {
            var controller = AnimatorController.CreateAnimatorControllerAtPath(Art + "MirrorHallLight.controller");
            var clip = new AnimationClip();
            clip.SetCurve("", typeof(SpriteRenderer), "m_Color.a", new AnimationCurve(new Keyframe(0, .04f), new Keyframe(.7f, .038f), new Keyframe(.86f, .01f), new Keyframe(1.04f, .048f), new Keyframe(2.8f, .04f)));
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, Art + "Hall_LightFlicker.anim");
            controller.AddMotion(clip);
            return controller;
        }

        private static void Connect(AnimatorController controller, AnimatorState from, AnimatorState to, string trigger)
        {
            controller.AddParameter(trigger, AnimatorControllerParameterType.Trigger);
            var transition = from.AddTransition(to);
            transition.AddCondition(AnimatorConditionMode.If, 0f, trigger);
            transition.hasExitTime = false;
            transition.duration = 0f;
        }

        private static Transform Child(Transform parent, string name, Vector2 position)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = position;
            return child;
        }

        private static SpriteRenderer Visual(Transform parent, string name, Vector2 position, Vector2 size, Color tint, int order, Sprite sprite = null)
        {
            var child = Child(parent, name, position);
            var renderer = child.gameObject.AddComponent<SpriteRenderer>();
            if (sprite) renderer.sprite = sprite;
            else renderer.sprite = pixel;
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = tint;
            renderer.sortingOrder = order;
            return renderer;
        }

        private static BoxCollider2D Box(Transform t, Vector2 size)
        {
            var cross = t.gameObject.AddComponent<BoxCollider2D>();
            cross.size = size;
            return cross;
        }

        internal static void StyleQte(QTEBar bar)
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(Root + "Art/Level04UI/QTE.png")
                .OfType<Sprite>().ToDictionary(sprite => sprite.name);
            var panel = (RectTransform)bar.panel.transform;
            panel.anchorMin = panel.anchorMax = new Vector2(.5f, 0f);
            panel.pivot = new Vector2(.5f, .5f);
            panel.sizeDelta = new Vector2(724f, 137f);
            panel.anchoredPosition = new Vector2(0f, 197f);
            SetQteImage(panel.GetComponent<Image>(), sprites["QTE Frame"]);

            bar.track.anchorMin = bar.track.anchorMax = new Vector2(.5f, .5f);
            bar.track.anchoredPosition = new Vector2(0f, -4f);
            bar.track.sizeDelta = new Vector2(574f, 39f);
            if (bar.track.TryGetComponent(out Image oldTrack)) oldTrack.enabled = false;

            bar.perfect.offsetMin = Vector2.zero;
            bar.perfect.offsetMax = Vector2.zero;
            SetQteImage(bar.perfect.GetComponent<Image>(), sprites["QTE Perfect Zone"]);
            bar.marker.anchoredPosition = Vector2.zero;
            bar.marker.sizeDelta = new Vector2(16f, 63f);
            SetQteImage(bar.marker.GetComponent<Image>(), sprites["QTE Shard"]);

            var crack = bar.track.Find("Disruption Artwork") as RectTransform;
            if (!crack) crack = UI(bar.track, "Disruption Artwork", new Vector2(552f, 55f), Vector2.zero);
            if (!crack.TryGetComponent(out Image crackImage)) crackImage = crack.gameObject.AddComponent<Image>();
            SetQteImage(crackImage, sprites["QTE Disruption"]);
            crack.SetSiblingIndex(1);
            crack.gameObject.SetActive(false);
            Set(bar, "disruptionArtwork", crack.gameObject);

            bar.label.rectTransform.anchoredPosition = new Vector2(0f, 85f);
            bar.label.fontSize = 28f;
            bar.label.color = new Color(.99f, .88f, .70f);
        }

        private static void SetQteImage(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.color = Color.white;
            image.type = UnityEngine.UI.Image.Type.Simple;
            image.preserveAspect = false;
            image.raycastTarget = false;
        }

        private static RectTransform UI(Transform parent, string name, Vector2 size, Vector2 offset)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = offset;
            return rect;
        }

        private static void Image(RectTransform rect, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        private static TMP_Text Label(Transform parent, string name, string contents, float size, TMP_FontAsset font)
        {
            var label = UI(parent, name, new Vector2(510, 44), Vector2.zero).gameObject.AddComponent<TextMeshProUGUI>();
            if (font) label.font = font;
            label.text = contents;
            label.fontSize = size;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            return label;
        }

        private static Vector2 Round(Vector2 value) => new Vector2(Mathf.Round(value.x), Mathf.Round(value.y));

        private static void Set(UnityEngine.Object component, params object[] entries)
        {
            var serialized = new SerializedObject(component);
            for (int i = 0; i < entries.Length; i += 2)
            {
                var property = serialized.FindProperty((string)entries[i]);
                object value = entries[i + 1];
                if (value is UnityEngine.Object[] array)
                {
                    property.arraySize = array.Length;
                    for (int j = 0; j < array.Length; j++) property.GetArrayElementAtIndex(j).objectReferenceValue = array[j];
                }
                else if (value is string text) property.stringValue = text;
                else property.objectReferenceValue = (UnityEngine.Object)value;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
