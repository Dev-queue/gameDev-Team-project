using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level3
{
    // The code lock on the school doors. Like the Lab 9 dialogue box it is a UI panel
    // that is hidden at the start, and its buttons call Submit() and Close() from their
    // OnClick lists. The code is the twins' birthday written in blood: 19/09/2016.
    public class CodeLock : MonoBehaviour
    {
        public PlaygroundStory story;
        public GameObject panel;
        public InputField codeInput;
        public Text message;
        public string code = "19092016";
        public AudioSource sound;
        public AudioClip wrong;

        public bool IsOpen { get { return panel.activeSelf; } }

        void Start()
        {
            panel.SetActive(false);
        }

        void Update()
        {
            if (!IsOpen) return;
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) Submit();
        }

        public void Open()
        {
            panel.SetActive(true);
            message.text = "Enter the date   (DD / MM / YYYY)";
            codeInput.text = "";
            codeInput.ActivateInputField();
            story.movement.inputLocked = true;
            story.playerBody.velocity = new Vector2(0f, story.playerBody.velocity.y);
        }

        public void Close()
        {
            panel.SetActive(false);
            story.movement.inputLocked = false;
        }

        public void Submit()
        {
            // Only the digits count, so 19/09/2016, 19.09.2016 and 19092016 all work.
            string digits = "";
            foreach (char c in codeInput.text)
                if (char.IsDigit(c)) digits += c;

            if (digits == code)
            {
                Close();
                story.CodeAccepted();
                return;
            }
            message.text = "The lock doesn't move. That isn't the date.";
            codeInput.text = "";
            codeInput.ActivateInputField();
            if (sound && wrong) sound.PlayOneShot(wrong);
        }
    }
}
