using UnityEngine;

namespace Levels.Level4
{
    public sealed class DoppelgangerCopySpawner : MonoBehaviour
    {
        [SerializeField] private MirrorSlot[] slots;
        [SerializeField] private Animator copyPrefab;
        private Animator opponent;
        public MirrorSlot[] Slots => slots;
        public Vector3 Position => opponent.transform.position;

        public void MoveTo(int slot)
        {
            var mirror = slots[slot].transform;
            if (!opponent)
            {
                opponent = Instantiate(copyPrefab, mirror, false);
                opponent.name = "Doppelgänger";
                return;
            }
            opponent.transform.SetParent(mirror, false);
        }

        public void Signal(string parameter) => opponent.SetTrigger(parameter);
        public void AttackSpeed(float speed) => opponent.SetFloat("AttackSpeed", speed);
        public void Shatter()
        {
            foreach (var slot in slots) slot.Shatter();
            Signal("Disappear");
        }
    }
}
