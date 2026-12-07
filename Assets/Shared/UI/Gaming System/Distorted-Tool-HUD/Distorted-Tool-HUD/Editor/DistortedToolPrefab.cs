using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Distorted.SystemUI;

public static class DistortedToolPrefab
{
    static readonly string Local = "Assets/Gaming System/Distorted-Tool-HUD/Distorted-Tool-HUD/";
    static string Path { get { return AssetDatabase.IsValidFolder(Local.TrimEnd('/')) ? Local : "Assets/Shared/UI/Gaming System/Distorted-Tool-HUD/Distorted-Tool-HUD/"; } }
    public static string Prefab { get { return Path + "Distorted Tool HUD.prefab"; } }

    static Sprite Art(string path) { return AssetDatabase.LoadAssetAtPath<Sprite>(Path + path + ".png"); }

    static Image Slot(Transform parent, string name, float x, float width)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        var rect = image.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(x, 18);
        rect.sizeDelta = new Vector2(width, 72);
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.gameObject.SetActive(false);
        return image;
    }

    [MenuItem("Tools/Distorted/Create Tool HUD Prefab")]
    public static void Create()
    {
        var root = Build();
        try { PrefabUtility.SaveAsPrefabAsset(root, Prefab); }
        finally { Object.DestroyImmediate(root); }
    }

    public static GameObject Build()
    {
        var root = new GameObject("Distorted Tool HUD", typeof(RectTransform), typeof(Canvas));
        try
        {
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var hud = root.AddComponent<DistortedToolHud>();
            hud.heartgun = Slot(root.transform, "Heartgun · F", 22, 215);
            hud.watch = Slot(root.transform, "Pocket Watch · Q", 248, 172);
            hud.airplane = Slot(root.transform, "Paper Airplane · T", 430, 210);
            hud.ammoArt = new Sprite[3];
            for (int i = 0; i < 3; i++) hud.ammoArt[i] = Art("Toy-Heartgun/Ammo-" + i);
            hud.watchArt = new[] { Art("Pocket-Watch/Ready"), Art("Pocket-Watch/Cooldown-Start"), Art("Pocket-Watch/Cooldown-Half") };
            hud.airplaneArt = new Sprite[6];
            for (int i = 0; i < 6; i++) hud.airplaneArt[i] = Art("Paper-Airplane/Speed-Boost-" + i + "s");
            foreach (var art in new[] { hud.ammoArt, hud.watchArt, hud.airplaneArt })
                foreach (var sprite in art)
                    if (!sprite) throw new System.InvalidOperationException("Import the Tool HUD artwork as sprites first.");
            return root;
        }
        catch { Object.DestroyImmediate(root); throw; }
    }
}
