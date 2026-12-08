using UnityEngine;
using UnityEngine.UI;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(Button))]
    public sealed class PuzzleSymbolButton : MonoBehaviour
    {
        public PuzzlePanelUI panel;
        public int symbolIndex;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayUiClick();

            if (panel != null)
                panel.AddSymbol(symbolIndex);
        }
    }
}
