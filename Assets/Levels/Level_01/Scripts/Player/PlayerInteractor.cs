using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class PlayerInteractor : MonoBehaviour
    {
        public float interactRange = 2.1f;
        public float searchInterval = 0.15f;
        public float worldPromptHeight = 0.55f;
        public float worldPromptScale = 0.042f;   
        public string worldPromptFormat = "[E] {0}";

        private PlayerController2D player;
        private InteractableBase current;
        private float searchTimer;
        private GameObject worldPrompt;
        private TextMesh worldPromptText;
        private MeshRenderer worldPromptRenderer;

        private void Awake()
        {
            player = GetComponent<PlayerController2D>();
            CreateWorldPrompt();
        }

        private void Update()
        {
            if (player == null || LevelHud.Instance == null)
                return;

            if (LevelHud.Instance.BlocksGameplay || player.IsCaptured)
            {
                ClearCurrent();
                return;
            }

            searchTimer -= Time.deltaTime;
            if (searchTimer <= 0f)
            {
                searchTimer = searchInterval;
                FindClosestInteractable();
            }

            if (current != null)
                UpdateWorldPromptPosition();

            if (current != null && Input.GetKeyDown(KeyCode.E))
                current.Interact(player);
        }

        private void FindClosestInteractable()
        {
            InteractableBase[] all = FindObjectsOfType<InteractableBase>();
            InteractableBase best = null;
            float bestDistance = interactRange;

            for (int i = 0; i < all.Length; i++)
            {
                InteractableBase candidate = all[i];
                if (candidate == null || !candidate.CanInteract(player))
                    continue;

                float distance = Vector2.Distance(transform.position, candidate.InteractPoint);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            if (best != current)
            {
                current = best;
                
                if (LevelHud.Instance != null)
                    LevelHud.Instance.HidePrompt();

                if (current == null)
                    HideWorldPrompt();
                else
                    ShowWorldPrompt(string.Format(worldPromptFormat, current.prompt));
            }
        }

        private void ClearCurrent()
        {
            if (current == null)
                return;

            current = null;
            HideWorldPrompt();
            if (LevelHud.Instance != null)
                LevelHud.Instance.HidePrompt();
        }

        private void CreateWorldPrompt()
        {
            worldPrompt = new GameObject("World Interaction Prompt");
            worldPrompt.transform.SetParent(transform, false); 
            worldPrompt.SetActive(false);

            worldPromptText = worldPrompt.AddComponent<TextMesh>();
            worldPromptText.fontSize = 32;
            worldPromptText.characterSize = worldPromptScale;
            worldPromptText.fontStyle = FontStyle.Normal;
            worldPromptText.anchor = TextAnchor.LowerCenter;
            worldPromptText.alignment = TextAlignment.Center;
            worldPromptText.color = new Color(1f, 0.94f, 0.78f, 1f);

            worldPromptRenderer = worldPrompt.GetComponent<MeshRenderer>();
            if (worldPromptRenderer != null)
                worldPromptRenderer.sortingOrder = 45;

            worldPrompt.transform.localScale = Vector3.one;
        }

        private void ShowWorldPrompt(string text)
        {
            if (worldPrompt == null)
                CreateWorldPrompt();

            if (worldPromptText != null)
                worldPromptText.text = text;

            worldPrompt.SetActive(true);
            UpdateWorldPromptPosition();
        }

        private void HideWorldPrompt()
        {
            if (worldPrompt != null)
                worldPrompt.SetActive(false);
        }

        private void UpdateWorldPromptPosition()
        {
            if (worldPrompt == null || current == null)
                return;

            if (worldPrompt.transform.parent != null)
                worldPrompt.transform.SetParent(null, true);

            worldPrompt.transform.position = current.InteractPoint + Vector3.up * worldPromptHeight;
            worldPrompt.transform.rotation = Quaternion.identity;
            worldPrompt.transform.localScale = Vector3.one;

            if (worldPromptText != null)
                worldPromptText.characterSize = worldPromptScale;
        }
    }
}
