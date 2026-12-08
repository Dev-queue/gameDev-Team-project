using Distorted.SystemUI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Levels.Level6
{
    public sealed class AccidentStreetAudio : MonoBehaviour
    {
        internal const string ScenePath = "Assets/Levels/Level_06/Scenes/AccidentStreet.unity";
        private AudioSource wind;
        private AudioSource music;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ListenForStreet()
        {
            SceneManager.sceneLoaded -= AddStreetAudio;
            SceneManager.sceneLoaded += AddStreetAudio;
        }

        private static void AddStreetAudio(Scene scene, LoadSceneMode mode)
        {
            if (scene.path == ScenePath)
            {
#if UNITY_EDITOR
                if (FindObjectOfType<MiraHealth>() == null)
                    BedroomPreviewMovement.SpawnStreetPreview(scene);
#endif
                AccidentStreetAudio street = GetOrCreate(scene);
                street.gameObject.AddComponent<StreetRatEncounter>();
                street.gameObject.AddComponent<AccidentCutscene>();
                street.gameObject.AddComponent<StreetItemPlacement>();
            }
            else if (scene.path == "Assets/Levels/Level_06/Scenes/WhiteRoom.unity")
            {
                GetSharedHud(scene);
                foreach (GameObject root in scene.GetRootGameObjects())
                    foreach (SpriteRenderer sprite in root.GetComponentsInChildren<SpriteRenderer>(true))
                        if (sprite.name == "Mira")
                            sprite.color = BedroomPreviewMovement.WarmMiraColor;
            }
        }

        internal static GameplayHudPanels GetSharedHud(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.TryGetComponent(out GameplayHudPanels panels))
                    return panels;

#if UNITY_EDITOR
            GameObject prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Shared/Prefabs/GamePlayHUD.prefab");
            if (prefab != null)
                return ((GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, scene))
                    .GetComponent<GameplayHudPanels>();
#endif
            return null;
        }

        internal static AccidentStreetAudio GetOrCreate(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.TryGetComponent(out AccidentStreetAudio existing))
                    return existing;

            GameObject audio = new GameObject("Accident Street Audio");
            SceneManager.MoveGameObjectToScene(audio, scene);
            return audio.AddComponent<AccidentStreetAudio>();
        }

        private void Awake()
        {
            AudioClip clip = Resources.Load<AudioClip>("Level6/StreetWind");
            if (clip == null)
                return;
            wind = CreateLoop(clip, .22f);
            Update();
            wind.Play();
        }

        internal void ResumeMusic(AudioClip clip, int sample, float volume)
        {
            if (clip == null)
                return;
            AudioSource sharedMusic = BedroomExitPuzzle.FindBackgroundMusic(gameObject.scene);
            if (sharedMusic != null)
            {
                if (sharedMusic.clip == clip)
                    sharedMusic.timeSamples = Mathf.Clamp(sample, 0, clip.samples - 1);
                return;
            }
            music = CreateLoop(clip, volume);
            music.timeSamples = Mathf.Clamp(sample, 0, clip.samples - 1);
            Update();
            music.Play();
        }

        internal void UseHudMusic()
        {
            if (music == null)
                return;
            AudioSource sharedMusic = BedroomExitPuzzle.FindBackgroundMusic(gameObject.scene);
            if (sharedMusic == null)
                return;
            if (sharedMusic.clip == music.clip)
                sharedMusic.timeSamples = music.timeSamples;
            music.Stop();
            Destroy(music);
            music = null;
        }

        private AudioSource CreateLoop(AudioClip clip, float volume)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.clip = clip;
            source.volume = volume;
            return source;
        }

        private void Update()
        {
            if (wind != null)
                wind.mute = PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 0;
            if (music != null)
                music.mute = PlayerPrefs.GetInt("Distorted.Music", 1) == 0;
        }
    }
}
