using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using Distorted.Hints;

public static class HintPrefabAuthoring
{
    const string Folder = "Assets/Gaming System/Distorted-Hint/";
    static Sprite Art(string name)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Folder + "Sprites/" + name + ".png");
        if (!sprite) throw new System.Exception("Missing hint sprite " + name);
        return sprite;
    }

    static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = min;
        r.anchorMax = max;
        r.offsetMin = r.offsetMax = Vector2.zero;
        return r;
    }

    static Image Image(RectTransform rect, string art)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = Art(art);
        return image;
    }

    static Button Button(RectTransform rect, string art)
    {
        var image = Image(rect, art);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        return button;
    }

    static Text Label(string name, Transform parent, string words, Vector2 min, Vector2 max, int size)
    {
        var text = Rect(name, parent, min, max).gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 15;
        text.resizeTextMaxSize = size;
        text.text = words;
        text.color = new Color(.19f,.12f,.08f);
        text.raycastTarget = false;
        return text;
    }

    public static void Create()
    {
        if (!AssetDatabase.IsValidFolder(Folder+"Prefabs"))
            AssetDatabase.CreateFolder(Folder.TrimEnd('/'), "Prefabs");
        var root = new GameObject("Distorted Hint HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var area = new GameObject("Hint Area", typeof(BoxCollider2D), typeof(DistortedHintArea));
        try
        {
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 3;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600,900);
            scaler.matchWidthOrHeight = .5f;
            var hud = root.AddComponent<DistortedHintHud>();
            var owl = Rect("Owl Hint Button",root.transform,Vector2.one,Vector2.one);
            owl.pivot = new Vector2(1,1);
            owl.anchoredPosition = new Vector2(-132,-18);
            owl.sizeDelta = new Vector2(104,104);
            hud.owl = Button(owl,"Disabled owl parchment HUD button");
            hud.owl.transition = Selectable.Transition.None;
            hud.owl.interactable = false;
            hud.activeOwl = Art("Golden Owl Hint Parchment Button");
            hud.disabledOwl = Art("Disabled owl parchment HUD button");
            var panel = Rect("Hint Parchment", root.transform,new Vector2(.16f,.045f),new Vector2(.84f,.40f));
            Image(panel,"Hint-Box");
            hud.parchment = panel.gameObject;
            Label("Speaker",panel,"The Echo",new Vector2(.09f,.62f),new Vector2(.88f,.80f),37);
            hud.hintLabel = Label("Hint Text",panel,"",new Vector2(.09f,.27f),new Vector2(.90f,.61f),36);
            var close = Rect("Close",panel,new Vector2(.945f,.84f),new Vector2(1f,1f));
            hud.close = Button(close,"Close");
            var next = Rect("Next",panel,new Vector2(.82f,.075f),new Vector2(.95f,.31f));
            hud.next = Button(next,"Next-Blank");
            Label("Next Label",next,"Next",new Vector2(.1f,.08f),new Vector2(.9f,.92f),30).alignment = TextAnchor.MiddleCenter;
            panel.gameObject.SetActive(false);
            area.GetComponent<BoxCollider2D>().isTrigger = true;
            area.GetComponent<BoxCollider2D>().size = new Vector2(6,5);
            area.GetComponent<DistortedHintArea>().hintText = "Look closely at what Mira can interact with here.";
            PrefabUtility.SaveAsPrefabAsset(root,Folder+"Prefabs/Distorted Hint HUD.prefab");
            PrefabUtility.SaveAsPrefabAsset(area,Folder+"Prefabs/Hint Area.prefab");
        }
        finally { Object.DestroyImmediate(root); Object.DestroyImmediate(area); }
    }
}
