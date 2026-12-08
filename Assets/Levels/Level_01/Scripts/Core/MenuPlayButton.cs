using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Distorted.LevelOne
{
    
    public sealed class MenuPlayButton : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void RegisterMenuInjection()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            InjectIntoScene(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InjectIntoScene(scene);
        }

        private static void InjectIntoScene(Scene scene)
        {
            if (scene.name != "MainMenu")
                return;
            if (FindObjectOfType<MenuPlayButton>() != null)
                return;

            GameObject controller = new GameObject("Level One Menu Controller");
            controller.AddComponent<MenuPlayButton>();
        }

        private void Start()
        {
            LevelOneProgress.ResetForNewRun();
            WireSpriteButtons();
            WireUiButtons();
        }

        private void WireSpriteButtons()
        {
            SpriteRenderer[] sprites = FindObjectsOfType<SpriteRenderer>();
            for (int i = 0; i < sprites.Length; i++)
            {
                string buttonName = sprites[i].name.ToLowerInvariant();
                if (!buttonName.Contains("parchment"))
                    continue;

                if (buttonName.Contains("play"))
                    AddSpriteAction(sprites[i].gameObject, MenuSpriteButton.MenuAction.Play);
                else if (buttonName.Contains("exit"))
                    AddSpriteAction(sprites[i].gameObject, MenuSpriteButton.MenuAction.Quit);
            }
        }

        private static void AddSpriteAction(GameObject target, MenuSpriteButton.MenuAction action)
        {
            if (target.GetComponent<MenuSpriteButton>() != null)
                return;

            MenuSpriteButton button = target.AddComponent<MenuSpriteButton>();
            button.action = action;
        }

        private void WireUiButtons()
        {
            Button[] buttons = FindObjectsOfType<Button>();
            for (int i = 0; i < buttons.Length; i++)
            {
                string buttonName = buttons[i].name.ToLowerInvariant();

                if (buttonName.Contains("play"))
                    buttons[i].onClick.AddListener(Play);
                else if (buttonName.Contains("exit"))
                    buttons[i].onClick.AddListener(Quit);
            }
        }

        private void Play()
        {
            LevelOneProgress.ResetForNewRun();
            SceneManager.LoadScene("Level1_TheRoom");
        }

        private void Quit()
        {
            Application.Quit();
        }
    }
}
