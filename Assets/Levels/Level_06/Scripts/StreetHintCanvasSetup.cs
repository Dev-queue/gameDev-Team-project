#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Levels.Level6
{
    internal static class StreetHintCanvasSetup
    {
#if UNITY_EDITOR
        private const string Menu = "Level 6/Add Editable Street Hint";

        [MenuItem(Menu, true)]
        private static bool CanAdd() => !EditorApplication.isPlayingOrWillChangePlaymode &&
            SceneManager.GetActiveScene().path == AccidentStreetAudio.ScenePath;

        [MenuItem(Menu)]
        private static void Add()
        {
            StreetHintLayout existing = Object.FindObjectOfType<StreetHintLayout>();
            if (existing != null && existing.owlButton != null)
            {
                Selection.activeGameObject = existing.gameObject;
                return;
            }

            StreetHintLayout layout = CreateCanvas();
            Undo.RegisterCreatedObjectUndo(layout.gameObject, "Add Editable Street Hint");
            EditorSceneManager.MarkSceneDirty(layout.gameObject.scene);
            Selection.activeGameObject = layout.gameObject;
        }
#endif

        internal static StreetHintLayout CreateCanvas()
        {
            GameObject root = new GameObject("Street Hint Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(StreetHintLayout));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            root.GetComponent<Canvas>().sortingOrder = 8;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1f;
            StreetHintLayout layout = root.GetComponent<StreetHintLayout>();

            RectTransform paper = AddElement<RawImage>("Hint Paper", root.transform,
                new Vector2(-79.099f, 83.496f), new Vector2(788.222f, 147.007f));
            layout.paper = paper.GetComponent<RawImage>();
            layout.paper.texture = Resources.Load<Texture2D>("Level6/StreetHintBox");
            layout.paper.raycastTarget = false;
            RectTransform owl = AddElement<RawImage>("Owl Button", root.transform,
                new Vector2(-37f, 76f), new Vector2(162f, 162f));
            RawImage owlImage = owl.GetComponent<RawImage>();
            owlImage.texture = Resources.Load<Texture2D>("Level6/StreetHintOwl");
            layout.owlButton = owl.gameObject.AddComponent<Button>();
            layout.owlButton.targetGraphic = owlImage;
            layout.owlButton.transition = Selectable.Transition.None;

            RectTransform icon = AddElement<RawImage>("Key or Tool", paper,
                new Vector2(28f, 0f), new Vector2(82f, 82f));
            icon.anchorMin = icon.anchorMax = new Vector2(0f, .5f);
            icon.pivot = new Vector2(0f, .5f);
            layout.toolImage = icon.GetComponent<RawImage>();
            layout.toolImage.texture = Resources.Load<Texture2D>("Level6/StreetHintInteractKey");
            layout.toolImage.raycastTarget = false;
            RectTransform text = AddElement<Text>("Hint Text", paper, Vector2.zero, Vector2.zero);
            text.anchorMin = Vector2.zero;
            text.anchorMax = Vector2.one;
            text.offsetMin = new Vector2(116f, 14f);
            text.offsetMax = new Vector2(-26f, -14f);
            layout.hintText = text.GetComponent<Text>();
            layout.hintText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            layout.hintText.fontStyle = FontStyle.Bold;
            layout.hintText.fontSize = 47;
            layout.hintText.resizeTextForBestFit = true;
            layout.hintText.resizeTextMinSize = 18;
            layout.hintText.resizeTextMaxSize = 47;
            layout.hintText.alignment = TextAnchor.MiddleCenter;
            layout.hintText.color = new Color(.22f, .12f, .07f);
            layout.hintText.text = "Press to place an item";
            layout.hintText.raycastTarget = false;
            return layout;
        }

        private static RectTransform AddElement<T>(string name, Transform parent, Vector2 position, Vector2 size)
            where T : Graphic
        {
            GameObject item = new GameObject(name, typeof(RectTransform), typeof(T));
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }
    }
}
