using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level3
{
    // Lab 9 DialogueManager: types each sentence letter by letter with a coroutine,
    // freezes Mira while the box is open, and moves on with the continue button
    // (or E / Enter / Space).
    public class SchoolDialogue : MonoBehaviour
    {
        public Text textDisplay, speakerLabel;
        public GameObject dialogueBox, continueButton;
        public float typingSpeed = 0.035f;
        public Rigidbody2D playerRB;
        public PlayerControl movement;
        public AudioSource typeSound;

        string[] dialogueSentences;
        int index;
        bool typing;
        Action finished;

        public bool IsOpen { get { return dialogueBox.activeSelf; } }

        void Start()
        {
            dialogueBox.SetActive(false);
            continueButton.SetActive(false);
            Button button = continueButton.GetComponent<Button>();
            if (button) button.onClick.AddListener(NextSentence);
        }

        public void Begin(string[] sentences, Action done)
        {
            dialogueSentences = sentences;
            index = 0;
            finished = done;
            movement.inputLocked = true;
            playerRB.velocity = Vector2.zero;
            playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
            StartCoroutine(TypeDialogue());
        }

        IEnumerator TypeDialogue()
        {
            typing = true;
            dialogueBox.SetActive(true);
            continueButton.SetActive(false);
            string line = dialogueSentences[index];
            int split = line.IndexOf(':');
            speakerLabel.text = split > 0 ? line.Substring(0, split) : "";
            string words = split > 0 ? line.Substring(split + 1).Trim() : line;
            textDisplay.text = "";
            foreach (char letter in words)
            {
                if (!typing) break;
                textDisplay.text += letter;
                if (typeSound && letter != ' ' && textDisplay.text.Length % 3 == 0) typeSound.Play();
                yield return new WaitForSeconds(typingSpeed);
            }
            textDisplay.text = words;
            typing = false;
            continueButton.SetActive(true);
        }

        void Update()
        {
            if (!IsOpen || Time.timeScale == 0f) return;
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                if (typing) typing = false; // show the whole sentence at once
                else NextSentence();
            }
        }

        public void NextSentence()
        {
            if (typing || !IsOpen) return;
            continueButton.SetActive(false);
            if (index < dialogueSentences.Length - 1)
            {
                index++;
                StartCoroutine(TypeDialogue());
                return;
            }
            textDisplay.text = "";
            speakerLabel.text = "";
            dialogueBox.SetActive(false);
            dialogueSentences = null;
            index = 0;
            playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
            movement.inputLocked = false;
            Action done = finished;
            finished = null;
            if (done != null) done();
        }
    }
}
