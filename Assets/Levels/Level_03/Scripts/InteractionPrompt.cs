using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level3
{
    // Shows an "E" interaction prompt (the art from Shared/UI/Gaming System/Distorted Tool HUD/
    // Interaction-Prompts, and Level 3 prompts made in the same style) above the thing Mira
    // can use. Like the Lab 8 HUD it is an Image on a Canvas that scripts update.
    public class InteractionPrompt : MonoBehaviour
    {
        public Image image;
        public float height = 1.6f; // world units above the target

        private Transform target;
        private Camera sceneCamera;
        private RectTransform canvasRect;

        void Start()
        {
            sceneCamera = Camera.main;
            canvasRect = (RectTransform)image.canvas.transform;
            image.enabled = false;
        }

        public void Show(Transform where, Sprite prompt)
        {
            if (where == null || prompt == null)
            {
                Hide();
                return;
            }
            target = where;
            image.sprite = prompt;
        }

        public void Hide()
        {
            target = null;
            image.enabled = false;
        }

        void LateUpdate()
        {
            if (target == null || !target.gameObject.activeInHierarchy || Time.timeScale == 0f)
            {
                image.enabled = false;
                return;
            }
            Vector3 screen = sceneCamera.WorldToScreenPoint(target.position + Vector3.up * height);
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out local);
            // Keep the whole prompt on screen.
            Vector2 half = canvasRect.rect.size / 2f - image.rectTransform.sizeDelta / 2f;
            local.x = Mathf.Clamp(local.x, -half.x, half.x);
            local.y = Mathf.Clamp(local.y, -half.y, half.y);
            image.rectTransform.anchoredPosition = local;
            image.enabled = true;
        }
    }
}
