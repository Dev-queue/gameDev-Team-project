using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal sealed class WarmCharacterColors : AssetPostprocessor
{
    private const string SharedCharacters = "Assets/Shared/Prefabs/Characters/";
    private const string BookPortraits = "Assets/Shared/UI/Gaming System/Distorted-Scrapbook-Updated/Distorted-Scrapbook-Updated/Characters/";

    private void OnPostprocessTexture(Texture2D texture)
    {
        bool sharedCharacter = assetPath.StartsWith(SharedCharacters, StringComparison.Ordinal);
        bool bookPortrait = string.Equals(Path.GetDirectoryName(assetPath)?.Replace('\\', '/') + "/",
            BookPortraits, StringComparison.Ordinal);
        if ((!sharedCharacter && !bookPortrait) ||
            !assetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            return;

        Color32[] pixels = texture.GetPixels32();
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i].g = (byte)Mathf.RoundToInt(pixels[i].g * .93f);
            pixels[i].b = (byte)Mathf.RoundToInt(pixels[i].b * .84f);
        }
        texture.SetPixels32(pixels);
        texture.Apply();
    }
}
