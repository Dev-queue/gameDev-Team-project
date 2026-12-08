using UnityEngine;
using UnityEngine.UI;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Button))]
    public sealed class HudButton : MonoBehaviour
    {
        public enum HudAction
        {
            Resume,
            Retry,
            MainMenu,
            ToggleMusic,
            ToggleSfx
        }

        public LevelHud hud;
        public HudAction action;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayUiClick();

            if (hud == null)
                return;

            switch (action)
            {
                case HudAction.Resume:
                    hud.Resume();
                    break;
                case HudAction.Retry:
                    hud.Retry();
                    break;
                case HudAction.MainMenu:
                    hud.GoToMainMenu();
                    break;
                case HudAction.ToggleMusic:
                    hud.ToggleMusic();
                    break;
                case HudAction.ToggleSfx:
                    hud.ToggleSfx();
                    break;
            }
        }
    }
}
