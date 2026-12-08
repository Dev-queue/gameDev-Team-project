using UnityEngine;

namespace Levels.Level4
{
    public sealed class DoppelgangerCopySpawner : MonoBehaviour
    {
        public MirrorSlot[] slots;
        public Animator copyPrefab;
        private Animator opponent;
        private SpriteRenderer opponentVisual;
        public MirrorSlot[] Slots => slots;
        public Vector3 Position => opponent.transform.position;

        public void MoveTo(int slot, float miraX)
        {
            var mirror = slots[slot].transform;
            if (!opponent)
            {
                opponent = Instantiate(copyPrefab, mirror, false);
                opponent.name = "Doppelgänger";
                opponentVisual = opponent.GetComponent<SpriteRenderer>();
            }
            else opponent.transform.SetParent(mirror, false);

            if (opponentVisual) opponentVisual.flipX = miraX > Position.x;
        }

        public void Signal(string parameter) => opponent.SetTrigger(parameter);
        public void AttackSpeed(float speed) => opponent.SetFloat("AttackSpeed", speed);
        public void Shatter()
        {
            for (int i = 0; i < slots.Length; i++)
                slots[i].Shatter();
            Signal("Disappear");
            var audio = AudioManager.Instance;
            if (audio) audio.PlayMusicSFX(audio.mirrorsShatter);
        }
    }
}
