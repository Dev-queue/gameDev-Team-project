using System;
using UnityEngine;

namespace Levels.Level4
{
    public enum LevelItem { Watch, FragmentOne, FragmentTwo, HandMirror }

    public sealed class Inventory : MonoBehaviour
    {
        private readonly System.Collections.Generic.HashSet<LevelItem> collected = new System.Collections.Generic.HashSet<LevelItem>();
        private readonly System.Collections.Generic.HashSet<LevelItem> carried = new System.Collections.Generic.HashSet<LevelItem>();
        public event Action Changed;
        public bool Watch => Has(LevelItem.Watch);
        public bool Has(LevelItem item) => carried.Contains(item);

        public bool Add(LevelItem item)
        {
            if (!collected.Add(item)) return false;
            carried.Add(item);
            Changed?.Invoke();
            return true;
        }

        public bool Use(LevelItem item)
        {
            if (!carried.Remove(item)) return false;
            Changed?.Invoke();
            return true;
        }
    }
}
