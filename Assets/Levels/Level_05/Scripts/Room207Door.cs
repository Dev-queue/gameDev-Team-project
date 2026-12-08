using UnityEngine;

namespace Levels.Level5
{
    public class Room207Door : MonoBehaviour
    {
        public GameObject wardMist;
        public WardEnding wardEnding;

        public void TryEnter()
        {
            if (wardEnding.RoomEntered) return;
            if (wardMist.activeInHierarchy)
            {
                wardEnding.ShowStatus("Play the music box to clear the mist.");
                return;
            }
            wardEnding.EnterRoom();
        }
    }
}