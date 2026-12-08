#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level6
{
    internal static class StreetSceneSetup
    {
        private const string Art = "Assets/Levels/Level_06/Art/";
        private const string Menu = "Level 6/Show Editable Street Objects";

        [MenuItem(Menu, true)]
        private static bool CanCreate()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode &&
                SceneManager.GetActiveScene().path == AccidentStreetAudio.ScenePath;
        }

        [MenuItem(Menu)]
        private static void Create()
        {
            Sprite mira = FindMiraSprite(Art + "Animated Mira/Mira_Idle.png") ??
                FindMiraSprite("Assets/Shared/Prefabs/Animated Mira/Mira_Idle.png");
            Sprite manhole = ImportSprite("ManholeClosedPreview", 300f, new Vector2(.5f, .5f));
            Sprite distortion = ImportSprite("DistortionIdlePreview", 55f, new Vector2(.5f, 8f / 161f));
            GameObject door = GameObject.Find("House_Exit_Door");
            GameObject road = GameObject.Find("Asphalt");
            GameObject car = GameObject.Find("Overturned_Crashed_Car");
            GameObject lamp = GameObject.Find("Streetlamp (3)");
            GameObject bossLamp = GameObject.Find("Streetlamp (5)");
            if (mira == null || manhole == null || distortion == null || door == null ||
                road == null || car == null || lamp == null || bossLamp == null ||
                !road.TryGetComponent(out BoxCollider2D asphalt))
            {
                EditorUtility.DisplayDialog("Accident Street", "The street art or scene anchors are missing.", "OK");
                return;
            }

            float floor = asphalt.bounds.center.y;
            GameObject spawn = CreateArtwork("Mira Street Spawn", mira,
                new Vector3(door.transform.position.x + 1f, floor + mira.bounds.extents.y * 1.65f, 0f),
                14, 1.65f, new Color(.82f, .91f, 1f));
            CreateArtwork("Street Manhole", manhole, new Vector3(lamp.transform.position.x, floor, 0f),
                9, 1f, Color.white);
            GameObject boss = CreateArtwork("Distortion", distortion,
                new Vector3(bossLamp.transform.position.x, floor, 0f), 14, 1f, Color.white);
            Undo.RecordObject(boss.transform, "Move Distortion to Streetlamp");
            boss.transform.position = new Vector3(bossLamp.transform.position.x, floor, 0f);
            if (boss.TryGetComponent(out SpriteRenderer bossRenderer))
            {
                if (!boss.TryGetComponent(out BoxCollider2D box))
                    box = Undo.AddComponent<BoxCollider2D>(boss);
                Undo.RecordObject(box, "Fit Distortion Collider");
                StreetRatEncounter.FitDistortionCollider(bossRenderer);
            }
            Selection.activeGameObject = spawn;
            SceneView.lastActiveSceneView?.FrameSelected();
        }

        private static Sprite FindMiraSprite(string path)
        {
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
                .FirstOrDefault(sprite => sprite.name == "Mira_Idle_0");
        }

        private static Sprite ImportSprite(string name, float pixelsPerUnit, Vector2 pivot)
        {
            string path = Art + "Resources/Level6/" + name + ".png";
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
                return null;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureType = TextureImporterType.Sprite;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spritePixelsPerUnit = pixelsPerUnit;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static GameObject CreateArtwork(string name, Sprite sprite, Vector3 position,
            int order, float scale, Color color)
        {
            GameObject existing = GameObject.Find(name);
            if (existing == null && name == "Distortion")
                existing = GameObject.Find("DistortionIdlePreview");
            if (existing != null)
                return existing;

            GameObject item = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(item, "Add " + name);
            item.transform.position = position;
            item.transform.localScale = Vector3.one * scale;
            SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.color = color;
            return item;
        }
    }
}
#endif
