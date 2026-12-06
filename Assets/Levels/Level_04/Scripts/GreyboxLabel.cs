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
                PlayerPrefs.SetInt(VisibilityKey, value ? 1 : 0);
                foreach (var label in Resources.FindObjectsOfTypeAll<GreyboxLabel>())
                    if (label.gameObject.scene.isLoaded)
                        label.Refresh();
            }
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void Refresh()
        {
            GetComponent<MeshRenderer>().enabled = Visible;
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
