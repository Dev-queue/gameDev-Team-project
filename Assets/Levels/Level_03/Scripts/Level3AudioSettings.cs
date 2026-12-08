using Distorted.SystemUI;
using UnityEngine;

namespace Levels.Level3
{
    // Level 3's own sounds (Mira's steps, the Forgotten, branches, doors...) follow the game's
    // Sound Effects setting, like the shared HUD does. The music is the HUD's own music source,
    // which already follows the Music setting. Checked twice a second so a change in the
    // settings panel is heard straight away.
    public class Level3AudioSettings : MonoBehaviour
    {
        const string EffectsKey = "Distorted.SoundEffects";
        AudioSource[] sources;
        int applied = -1;
        float nextCheck;

        void Start()
        {
            sources = FindObjectsOfType<AudioSource>(true);
            Apply();
        }

        void Update()
        {
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + 0.5f;
            Apply();
        }

        void Apply()
        {
            int on = PlayerPrefs.GetInt(EffectsKey, 1);
            if (on == applied) return;
            applied = on;
            foreach (AudioSource source in sources)
            {
                if (!source || source.GetComponentInParent<GameplayUiAudio>(true)) continue; // the HUD handles its own
                source.mute = on == 0;
            }
        }
    }
}
