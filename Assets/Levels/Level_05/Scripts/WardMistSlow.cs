using UnityEngine;

namespace Levels.Level5
{
    public sealed class WardMistSlow : MonoBehaviour
    {
        private PlayerControl mira;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<PlayerControl>(out var player)) return;
            mira = player;
            mira.SetMovementSlow(this, true);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (mira != null && other.gameObject == mira.gameObject) Release();
        }

        private void OnDisable() => Release();

        private void Release()
        {
            if (mira != null) mira.SetMovementSlow(this, false);
            mira = null;
        }
    }
}