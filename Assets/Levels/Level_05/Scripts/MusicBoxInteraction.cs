using UnityEngine;

namespace Levels.Level5
{
    public class MusicBoxInteraction : MonoBehaviour
    {
        public GameObject wardMist;
        public AudioSource musicBoxAudio;
        [SerializeField] private WardEnding ward;
        public bool Played { get; private set; }
        private SpriteRenderer mistSprite;

        private void Start()
        {
            if (wardMist != null) mistSprite = wardMist.GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (Played || mistSprite == null) return;
            var tint = mistSprite.color;
            tint.a = 0.86f + 0.12f * Mathf.Sin(Time.time * 0.9f);
            mistSprite.color = tint;
        }

        public void PlayMusicBox()
        {
            if (Played || wardMist == null) return;
            Played = true;
            if (musicBoxAudio != null) musicBoxAudio.Play();
            wardMist.SetActive(false);
            if (ward != null) ward.ShowStatus("Mist cleared.");
        }
    }
}