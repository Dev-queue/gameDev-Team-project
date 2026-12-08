using Distorted.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Levels.Level6
{
    public sealed class BedroomCollectionHint : MonoBehaviour
    {
        private StreetHintLayout layout;
        private GameplayHudPanels hud;
        private AudioSource audioPlayer;
        private AudioClip openSound, closeSound;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterWhiteRoom()
        {
            SceneManager.sceneLoaded -= AddWhiteRoomHint;
            SceneManager.sceneLoaded += AddWhiteRoomHint;
        }

        private static void AddWhiteRoomHint(Scene scene, LoadSceneMode mode)
        {
            if (scene.path != "Assets/Levels/Level_06/Scenes/WhiteRoom.unity")
                return;

            GameObject hint = new GameObject("White Room Hint");
            SceneManager.MoveGameObjectToScene(hint, scene);
            hint.AddComponent<BedroomCollectionHint>();
        }

        private void Start()
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                foreach (SpriteRenderer sprite in root.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    switch (sprite.name)
                    {
                        case "Golden Owl Hint Parchment Button":
                        case "Disabled owl parchment HUD button":
                        case "Hint-Box":
                        case "Interact_Key":
                            sprite.enabled = false;
                            break;
                    }
                }
            }

            layout = StreetHintCanvasSetup.CreateCanvas();
            SceneManager.MoveGameObjectToScene(layout.gameObject, gameObject.scene);
            hud = FindObjectOfType<GameplayHudPanels>();
            if (gameObject.scene.name == "WhiteRoom")
            {
                layout.paper.gameObject.SetActive(false);
                var owl = layout.owlButton.GetComponent<UnityEngine.UI.RawImage>();
                Texture2D disabledOwl = Resources.Load<Texture2D>("Level6/WhiteRoomDisabledOwl");
                if (disabledOwl != null)
                    owl.texture = disabledOwl;
                else
                    owl.color = Color.gray;
                layout.owlButton.interactable = false;
                return;
            }
            audioPlayer = gameObject.AddComponent<AudioSource>();
            audioPlayer.playOnAwake = false;
            openSound = Resources.Load<AudioClip>("Level6/BedroomHintOpen");
            closeSound = Resources.Load<AudioClip>("Level6/BedroomHintClose");
            layout.toolImage.enabled = gameObject.scene.name == "DistortedBedroom";
            switch (gameObject.scene.name)
            {
                case "DistortedBedroom":
                    layout.hintText.text = "Press to collect";
                    break;
                case "HouseOfMemories":
                    layout.hintText.text = "Approach the wall lamp to open the memory puzzle.";
                    break;
            }
            layout.paper.gameObject.SetActive(false);
            layout.owlButton.onClick.AddListener(Toggle);
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject events = new GameObject("Hint EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                SceneManager.MoveGameObjectToScene(events, gameObject.scene);
            }
        }

        private void LateUpdate()
        {
            layout.gameObject.SetActive(Time.timeScale > 0f && (hud == null || !hud.BlocksGameplay));
        }

        private void Toggle()
        {
            bool open = !layout.paper.gameObject.activeSelf;
            layout.paper.gameObject.SetActive(open);
            AudioClip clip = open ? openSound : closeSound;
            if (clip != null && PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                audioPlayer.PlayOneShot(clip);
        }
    }
}
