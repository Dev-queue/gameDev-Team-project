using Distorted.Hints;
using UnityEngine;

namespace Levels.Level3
{
    // The Watcher's hint in an area is only offered while it fits Mira's current goal.
    public class PlaygroundHintWindow : MonoBehaviour
    {
        public PlaygroundStory story;
        public PlaygroundStory.Goal first, last;
        public DistortedHintArea area;

        void Update()
        {
            area.available = story.CurrentGoal >= first && story.CurrentGoal <= last;
        }
    }
}
