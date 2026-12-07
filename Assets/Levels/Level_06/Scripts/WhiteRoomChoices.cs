using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level6
{
    public sealed class WhiteRoomChoices : MonoBehaviour
    {
        [SerializeField] private Sprite blankButton;
        [SerializeField, Min(0.1f)] private float blankDuration = 0.5f;

        public void ShowBlank(Button choice)
        {
            if (choice != null && choice.interactable)
                StartCoroutine(ShowBlankTemporarily(choice));
        }

        private IEnumerator ShowBlankTemporarily(Button choice)
        {
            Sprite originalSprite = choice.image.sprite;
            choice.interactable = false;
            choice.image.sprite = blankButton;

            yield return new WaitForSecondsRealtime(blankDuration);

            if (choice != null)
            {
                choice.image.sprite = originalSprite;
                choice.interactable = true;
            }
        }
    }
}
