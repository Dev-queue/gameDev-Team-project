using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level3
{
    // The Skip button for the cutscenes and the talks (Lab 8/9 UI: a Button on a Canvas,
    // shown and hidden by a script). It is only shown while one of them is playing.
    // Skipping covers the screen, mutes the sound and runs the scene very fast until it
    // ends, clicking through the dialogue on the way, so everything ends up exactly as if
    // the player had watched it (Mira's position, the doors, the checkpoints...).
    public class CutsceneSkip : MonoBehaviour
    {
        public PlaygroundStory playground; // set in the playground
        public SchoolStory school;         // set in the school
        public GameObject skipButton;
        public GameObject cover;           // black screen with "Skipping..."
        public float fastForward = 20f;
        public KeyCode skipKey = KeyCode.Tab;

        private bool skipping;

        bool Playing
        {
            get
            {
                if (playground) return playground.InCutscene;
                if (school) return school.InCutscene;
                return false;
            }
        }

        SchoolDialogue Dialogue
        {
            get { return playground ? playground.dialogue : (school ? school.dialogue : null); }
        }

        void Start()
        {
            skipButton.SetActive(false);
            cover.SetActive(false);
        }

        void Update()
        {
            bool paused = Time.timeScale == 0f; // the pause menu or Game Over
            if (skipping)
            {
                if (!Playing) StopSkipping();
                else if (!paused)
                {
                    Time.timeScale = fastForward;
                    if (Dialogue && Dialogue.IsOpen) Dialogue.NextSentence();
                }
            }
            skipButton.SetActive(Playing && !skipping && !paused);
            if (Playing && !skipping && !paused && Input.GetKeyDown(skipKey)) Skip();
        }

        // Called by the Skip button (OnClick) and the Tab key.
        public void Skip()
        {
            if (skipping || !Playing) return;
            skipping = true;
            cover.SetActive(true);
            AudioListener.volume = 0f;
        }

        void StopSkipping()
        {
            skipping = false;
            if (Time.timeScale > 0f) Time.timeScale = 1f;
            cover.SetActive(false);
            AudioListener.volume = 1f;
        }

        // A skipped ending loads the next scene: don't leave the game fast or muted.
        void OnDestroy()
        {
            if (skipping) StopSkipping();
        }
    }
}
