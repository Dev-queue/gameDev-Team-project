using Distorted.Hints;
using UnityEngine;

namespace Levels.Level3
{
    public class PlaygroundHintWindow : MonoBehaviour
    {
        public PlaygroundStory story;
        public PlaygroundStory.Stage first, last;
        public DistortedHintArea area;

        void Update()
        {
            area.available = story.CurrentStage >= first && story.CurrentStage <= last;
        }
    }
}
