using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Levels.Level4
{
    public static class Part1AssetUpdates
    {
        private const string Level = "Assets/Levels/Level_04";
        private const string Art = Level + "/Art/Gaming System Assets - Copy/Gaming System Assets";
        private const string Items = Art + "/HUD/Distorted-Scrapbook-Updated/Distorted-Scrapbook-Updated/Inventory";
        private const string Preview = Level + "/Scenes/EndlessHouse_Preview.unity";

        [MenuItem("Level 4/Apply Part 1 Asset Updates")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var preview = SceneManager.GetSceneByPath(Preview);
            var original = SceneManager.GetActiveScene();
            if ((preview.IsValid() && preview.isDirty) || (string.IsNullOrEmpty(original.path) && original.isDirty))
            {
                Debug.LogError("Save the open scene changes before applying the Part 1 asset update.");
                return;
            }

            var fragmentOne = ImportSprite(Items + "/Mirror-Fragment-I.png");
            var fragmentTwo = ImportSprite(Items + "/Mirror-Fragment-II.png");
            var pocketWatch = ImportSprite(Items + "/Pocket-Watch.png");
            var mirror = ImportSprite(Items + "/Cracked-Hand-Mirror.png");
            var textureGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { Art });
            for (int i = 0; i < textureGuids.Length; i++)
                ConfigureTexture(AssetDatabase.GUIDToAssetPath(textureGuids[i]), false);

            EditPrefab("Room_01", room => ApplySprite(room, "Variant_Clock/ClockCabinet/Fragment1", fragmentOne));
            EditPrefab("Room_02_ExitDoor", room =>
            {
                ApplySprite(room, "ExitDoor/SlotA", fragmentOne);
                ApplySprite(room, "ExitDoor/SlotB", fragmentTwo);
            });
            EditPrefab("Room_03", room =>
            {
                AlignPlate(room.transform);
                ApplySprite(room, "Variant_Watch/Table - placeholder/PocketWatch", pocketWatch);
                ApplySprite(room, "Variant_Cage/Cage/Fragment2", fragmentTwo);
            });
            EditPrefab("EndlessHouseHUD", root =>
            {
                SetLayout(root);
                SetIcon(root, "Inventory Bar/FRAGMENT I Slot/Item Sprite", fragmentOne);
                SetIcon(root, "Inventory Bar/FRAGMENT II Slot/Item Sprite", fragmentTwo);
                SetIcon(root, "Inventory Bar/MIRROR Slot/Item Sprite", mirror);
            });

            bool opened = !preview.IsValid() || !preview.isLoaded;
            bool replaceUntitled = opened && string.IsNullOrEmpty(original.path);
            if (opened)
            {
                var openMode = OpenSceneMode.Additive;
                if (replaceUntitled) openMode = OpenSceneMode.Single;
                preview = EditorSceneManager.OpenScene(Preview, openMode);
            }
            var stages = preview.GetRootGameObjects();
            for (int i = 0; i < stages.Length; i++)
            {
                var stage = stages[i];
                var first = stage.transform.Find("Room_01");
                var second = stage.transform.Find("Room_02_ExitDoor");
                var third = stage.transform.Find("Room_03");
                if (first) ApplySprite(first.gameObject, "Variant_Clock/ClockCabinet/Fragment1", fragmentOne);
                if (second)
                {
                    ApplySprite(second.gameObject, "ExitDoor/SlotA", fragmentOne);
                    ApplySprite(second.gameObject, "ExitDoor/SlotB", fragmentTwo);
                }
                if (third)
                {
                    AlignPlate(third);
                    ApplySprite(third.gameObject, "Variant_Watch/Table - placeholder/PocketWatch", pocketWatch);
                    ApplySprite(third.gameObject, "Variant_Cage/Cage/Fragment2", fragmentTwo);
                }
            }
            EditorSceneManager.MarkSceneDirty(preview);
            EditorSceneManager.SaveScene(preview);
            if (opened && !replaceUntitled) EditorSceneManager.CloseScene(preview, true);
            AssetDatabase.SaveAssets();
        }

        private static Sprite ImportSprite(string path)
        {
            ConfigureTexture(path, true);
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (!sprite) throw new InvalidOperationException("Missing Sprite at " + path);
            return sprite;
        }

        private static void ConfigureTexture(string path, bool single)
        {
            var texture = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!texture) return;
            texture.textureType = TextureImporterType.Sprite;
            if (single) texture.spriteImportMode = SpriteImportMode.Single;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
            texture.filterMode = FilterMode.Bilinear;
            texture.mipmapEnabled = false;
            texture.spritePixelsPerUnit = 100;
            string[] platforms = { "Standalone", "Android", "iPhone", "WebGL" };
            for (int i = 0; i < platforms.Length; i++)
            {
                string platform = platforms[i];
                var platformSettings = texture.GetPlatformTextureSettings(platform);
                if (!platformSettings.overridden) continue;
                platformSettings.textureCompression = TextureImporterCompression.Uncompressed;
                platformSettings.format = TextureImporterFormat.RGBA32;
                texture.SetPlatformTextureSettings(platformSettings);
            }
            if (single)
            {
                var settings = new TextureImporterSettings();
                texture.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                texture.SetTextureSettings(settings);
            }
            EditorUtility.SetDirty(texture);
            texture.SaveAndReimport();
        }

        private static void EditPrefab(string name, Action<GameObject> edit)
        {
            string path = Level + "/Prefabs/" + name + ".prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                edit(root);
                if (!PrefabUtility.SaveAsPrefabAsset(root, path))
                    throw new InvalidOperationException("Could not save " + path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void AlignPlate(Transform room)
        {
            var plate = room.Find("Variant_Cage/PressurePlate - placeholder");
            if (!plate) return;
            var position = plate.localPosition;
            position.x = PressurePlate.OriginalRoomX;
            plate.localPosition = position;
            var text = room.Find("Variant_Cage/Label - PRESSURE PLATE");
            if (!text) return;
            position = text.localPosition;
            position.x = plate.localPosition.x;
            text.localPosition = position;
        }

        private static void SetLayout(GameObject root)
        {
            var canvas = root.GetComponent<Canvas>();
            var scaler = root.GetComponent<CanvasScaler>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            float factor = 1920f / Mathf.Max(1f, scaler.referenceResolution.x);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            var rects = root.GetComponentsInChildren<RectTransform>(true);
            for (int i = 0; i < rects.Length; i++)
            {
                var rect = rects[i];
                if (rect == root.transform) continue;
                rect.anchoredPosition = Round(rect.anchoredPosition * factor);
                rect.sizeDelta = Round(rect.sizeDelta * factor);
                rect.localScale = Vector3.one;
            }
            var labels = root.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < labels.Length; i++)
                labels[i].fontSize = Mathf.RoundToInt(labels[i].fontSize * factor);
        }

        private static Vector2 Round(Vector2 v) => new Vector2(Mathf.Round(v.x), Mathf.Round(v.y));

        private static void ApplySprite(GameObject root, string path, Sprite sprite)
        {
            var child = root.transform.Find(path);
            if (child && child.TryGetComponent(out SpriteRenderer renderer)) renderer.sprite = sprite;
        }

        private static void SetIcon(GameObject root, string path, Sprite sprite)
        {
            var child = root.transform.Find(path);
            if (child && child.TryGetComponent(out Image icon)) icon.sprite = sprite;
        }
    }
}
