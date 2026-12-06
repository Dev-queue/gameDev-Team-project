using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Distorted.SystemUI
{
    public sealed class SystemPreviewControls : MonoBehaviour
    {
        [SerializeField] private MiraHealth mira;
        [SerializeField] private AudioClip loseHeart;
        [SerializeField] private Texture2D bossArtwork;
        [SerializeField] private AudioClip loseBossHeart;
        private GameplayHudPanels hud;
        private RawImage bossHeartsView;
        private int bossHearts = MiraHealth.MaxHearts;
        private AudioSource effects;

        private void Start()
        {
            hud = FindObjectOfType<GameplayHudPanels>();
            effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            effects.volume = 0.3f;
            if (hud == null || bossArtwork == null)
                return;

            var display = new GameObject("Boss Hearts", typeof(RawImage));
            display.transform.SetParent(hud.transform, false);
            display.transform.SetAsFirstSibling();
            bossHeartsView = display.GetComponent<RawImage>();
            bossHeartsView.texture = bossArtwork;
            bossHeartsView.raycastTarget = false;
            var rect = bossHeartsView.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -20f);
            rect.sizeDelta = new Vector2(156f, 49.23f);
            SetBossHearts(bossHearts);
        }

        private void OnGUI()
        {
            if (hud == null || hud.BlocksGameplay)
                return;

            float width = Mathf.Min(320f, Screen.width - 24f);
            GUILayout.BeginArea(new Rect((Screen.width - width) / 2f, Screen.height / 2f - 90f, width, 190f), GUI.skin.box);
            GUILayout.Label("System Preview");
            GUILayout.Label(Time.timeScale == 0f ? "Paused" : "Playing");
            if (GUILayout.Button("Lose one heart") && mira.Hearts > 0)
            {
                mira.TakeDamage(1);
                if (PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                    effects.PlayOneShot(loseHeart);
            }
            if (GUILayout.Button("Restore hearts"))
                mira.Heal(MiraHealth.MaxHearts);
            if (bossHeartsView != null)
            {
                if (GUILayout.Button("Damage boss") && bossHearts > 0)
                {
                    SetBossHearts(bossHearts - 1);
                    if (loseBossHeart != null && PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                        effects.PlayOneShot(loseBossHeart, 0.8f);
                }
                if (GUILayout.Button("Restore boss hearts"))
                    SetBossHearts(MiraHealth.MaxHearts);
            }
            if (GUILayout.Button("Back to main menu"))
                SceneManager.LoadScene("Assets/Shared/Scenes/MainMenu.unity");
            GUILayout.EndArea();
        }

        private void SetBossHearts(int hearts)
        {
            bossHearts = hearts;
            bossHeartsView.uvRect = MiraHearts.GetArtworkRect(hearts);
        }
    }
}
