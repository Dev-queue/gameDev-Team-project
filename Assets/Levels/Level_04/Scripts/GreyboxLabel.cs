using UnityEngine;

namespace Levels.Level4
{
    [ExecuteAlways]
    [RequireComponent(typeof(TextMesh))]
    public sealed class GreyboxLabel : MonoBehaviour
    {
        private const string VisibilityKey = "Level4.GreyboxLabelsVisible";

        public static bool Visible
        {
            get => PlayerPrefs.GetInt(VisibilityKey, 1) == 1;
            set
            {
                int visibility = 0;
                if (value) visibility = 1;
                PlayerPrefs.SetInt(VisibilityKey, visibility);

                var labels = Resources.FindObjectsOfTypeAll<GreyboxLabel>();
                for (int i = 0; i < labels.Length; i++)
                {
                    if (labels[i].gameObject.scene.isLoaded)
                        labels[i].Refresh();
                }
            }
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void Refresh()
        {
            bool visible = Visible;
            GetComponent<MeshRenderer>().enabled = visible;

            var backing = transform.Find("Text Backing");
            if (backing)
                backing.GetComponent<SpriteRenderer>().enabled = visible;
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("Level 4/Toggle Greybox Labels")]
        private static void Toggle()
        {
            Visible = !Visible;
        }
#endif
    }
}
