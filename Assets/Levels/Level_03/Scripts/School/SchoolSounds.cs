using UnityEngine;

namespace Levels.Level3
{
    // There is no heartbeat or breath recording in the project, so the cutscene
    // and the chase build these two short clips when the scene starts.
    public static class SchoolSounds
    {
        const int Rate = 44100;

        public static AudioClip Heartbeat()
        {
            int length = (int)(Rate * 0.75f);
            var data = new float[length];
            Thump(data, 0f, 0.9f);
            Thump(data, 0.22f, 0.65f);
            var clip = AudioClip.Create("Heartbeat", length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static void Thump(float[] data, float start, float volume)
        {
            int first = (int)(start * Rate);
            int count = (int)(0.16f * Rate);
            for (int i = 0; i < count && first + i < data.Length; i++)
            {
                float t = i / (float)Rate;
                float envelope = Mathf.Exp(-t * 28f) * Mathf.Min(1f, t * 400f);
                float tone = Mathf.Sin(2f * Mathf.PI * 52f * t) + 0.45f * Mathf.Sin(2f * Mathf.PI * 95f * t);
                data[first + i] += tone * envelope * volume * 0.8f;
            }
        }

        // A short shaky intake of breath: soft filtered noise that swells and stops.
        public static AudioClip Breath()
        {
            int length = (int)(Rate * 1.3f);
            var data = new float[length];
            var random = new System.Random(19092016);
            float smooth = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)length;
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                smooth += (noise - smooth) * 0.08f;
                float swell = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.7f));
                float tremble = 0.75f + 0.25f * Mathf.Sin(t * 70f);
                data[i] = smooth * swell * tremble * 0.9f;
            }
            var clip = AudioClip.Create("Breath", length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // An electric crackle for the falling wires: buzzing hum with random sharp snaps.
        public static AudioClip Zap(float seconds = 0.6f, int seed = 7)
        {
            int length = (int)(Rate * seconds);
            var data = new float[length];
            var random = new System.Random(seed);
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)Rate;
                float fade = 1f - i / (float)length;
                float hum = 0.25f * Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 100f * t));
                float snap = random.NextDouble() < 0.02 ? (float)(random.NextDouble() * 2.0 - 1.0) : 0f;
                float hiss = (float)(random.NextDouble() * 2.0 - 1.0) * 0.18f;
                data[i] = (hum + hiss) * fade * 0.5f + snap * 0.9f;
            }
            var clip = AudioClip.Create("Zap", length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
