using UnityEngine;
using UnityEngine.UI;

namespace Distorted.SystemUI
{
    [RequireComponent(typeof(RawImage))]
    public sealed class MiraHearts : MonoBehaviour
    {
        public const int MaxHearts = MiraHealth.MaxHearts;
        [SerializeField, Range(0, MaxHearts)] private int currentHearts = MaxHearts;

        [SerializeField] private MiraHealth miraHealth;
        private MiraHealth subscribedHealth;

        private void OnEnable()
        {
            subscribedHealth = miraHealth != null ? miraHealth : FindObjectOfType<MiraHealth>();
            if (subscribedHealth != null)
            {
                subscribedHealth.HeartsChanged += SetHearts;
                SetHearts(subscribedHealth.Hearts);
            }
            else
                SetHearts(currentHearts);
        }

        private void OnDisable()
        {
            if (subscribedHealth != null)
                subscribedHealth.HeartsChanged -= SetHearts;
            subscribedHealth = null;
        }

        public void SetHearts(int hearts)
        {
            currentHearts = Mathf.Clamp(hearts, 0, MaxHearts);
            // The atlas stacks the four health states from empty at the bottom to full at the top.
            GetComponent<RawImage>().uvRect = GetArtworkRect(currentHearts);
        }

        public static Rect GetArtworkRect(int hearts) => new Rect(32f / 628f,
            (Mathf.Clamp(hearts, 0, MaxHearts) * 256f + 39f) / 1024f, 564f / 628f, 178f / 1024f);
    }
}
