using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level6
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Level 6/Street Hint Layout")]
    public sealed class StreetHintLayout : MonoBehaviour
    {
        [Tooltip("Percent of the Game view height.")]
        [Range(4f, 30f)] public float owlSize = 15f;
        [Range(12f, 90f)] public float paperWidth = 53f;
        [Range(5f, 30f)] public float paperHeight = 15f;
        [Range(0f, 20f)] public float rightMargin = 3.5f;
        [Range(0f, 25f)] public float bottomMargin = 7f;
        [Tooltip("Font size at a Game view height of 1080 pixels.")]
        [Range(10, 80)] public int fontSize = 47;
        public Button owlButton;
        public RawImage paper;
        public RawImage toolImage;
        public Text hintText;
    }
}
