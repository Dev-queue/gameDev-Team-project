using UnityEngine;

namespace Distorted.LevelOne
{
    
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public sealed class PostFxVignette : MonoBehaviour
    {
        public Shader shader;
        [Range(0f, 1.5f)] public float vignetteStrength = 0.55f;
        [Range(0f, 1f)] public float vignetteInner = 0.45f;
        [Range(0.5f, 1.5f)] public float vignetteOuter = 1.05f;
        [Range(0f, 0.2f)] public float grainAmount = 0.035f;
        public Color tint = new Color(0.18f, 0.08f, 0.24f, 1f);
        [Range(0f, 0.5f)] public float tintAmount = 0.12f;
        public float pulse;

        private Material material;

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (shader == null)
                shader = Shader.Find("Distorted/VignetteGrain");

            if (shader == null || !shader.isSupported)
            {
                Graphics.Blit(source, destination);
                return;
            }

            if (material == null)
                material = new Material(shader);

            material.SetFloat("_VignetteStrength", vignetteStrength + pulse * 0.25f);
            material.SetFloat("_VignetteInner", vignetteInner);
            material.SetFloat("_VignetteOuter", vignetteOuter);
            material.SetFloat("_GrainAmount", grainAmount);
            material.SetColor("_Tint", tint);
            material.SetFloat("_TintAmount", tintAmount + pulse * 0.1f);

            Graphics.Blit(source, destination, material);
        }

        private void Update()
        {
            pulse = Mathf.MoveTowards(pulse, 0f, Time.unscaledDeltaTime * 0.8f);
        }

        public void SetChaseIntensity(float amount)
        {
            vignetteStrength = Mathf.Lerp(0.55f, 0.8f, amount);
            grainAmount = Mathf.Lerp(0.035f, 0.07f, amount);
            tintAmount = Mathf.Lerp(0.12f, 0.24f, amount);
        }

        private void OnDisable()
        {
            if (material != null)
                DestroyImmediate(material);
        }
    }
}
