using Distorted.Hints;
using UnityEngine;

namespace Levels.Level3
{
    // Shows a shared hint area only during the school stages it belongs to.
    public class SchoolHintWindow : MonoBehaviour
    {
        public SchoolStory story;
        public SchoolStory.Stage first, last;
        public DistortedHintArea area;

        void Update()
        {
            area.available = story.CurrentStage >= first && story.CurrentStage <= last;
        }
    }
}
