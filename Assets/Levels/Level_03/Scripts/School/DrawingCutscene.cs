using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level3
{
    // Level 3 Cutscene "The Drawing" (GDD 5.2), played with coroutines (Lab 9):
    //  1. Mira passes her locker; it slowly opens and the camera zooms on the last piece.
    //  2. She walks up and takes it out, then puts it together with the other two pieces.
    //  3. The full drawing: herself and a boy who looks just like her, holding hands.
    //  4. The camera zooms on her face, her heartbeat grows louder and faster, she shakes,
    //     holds her chest and the drawing falls from her hands.
    //  5. Short, blurry flashbacks: two swings (her and someone blurry) with laughter;
    //     a small hand letting go of hers, a scream and the "don't leave me" whisper;
    //     a car light in the dark.
    //  6. The heartbeat peaks and stops. Silence. A tearful breath.
    //  7. Control returns as she runs past the classroom.
    public class DrawingCutscene : MonoBehaviour
    {
        [Header("Screen")]
        public GameObject root;
        public RectTransform topBar, bottomBar;
        public Image darkOverlay, flashOverlay;

        [Header("Speech")]
        public GameObject speechBox;
        public Text speechName, speechText;

        [Header("Drawing")]
        public RectTransform drawingGroup;
        public RectTransform pieceOne, pieceTwo, pieceThree;

        [Header("Flashbacks")]
        public CanvasGroup swingsFlashback, handsFlashback, carFlashback;
        public RectTransform leftSeat, rightSeat, leftHand, rightHand, headlights;

        [Header("World")]
        public Camera sceneCamera;
        public CameraFollow follow;
        public Rigidbody2D miraBody;
        public MiraMotion miraMotion;
        public SpriteRenderer miraSprite;
        public SchoolLocker locker;
        [Tooltip("After the cutscene Mira runs on to this x position (past the classroom).")]
        public float runPastTo = 33f;

        [Header("Sound")]
        public AudioSource heartSource, effects;
        public AudioClip pickup, pageTurn, laughter, scream, whisper;

        AudioClip heartbeat, breath;
        bool beating;
        float beatInterval = 1f, beatVolume = 0.4f;
        float normalSize;

        public bool Playing { get; private set; }

        void Awake()
        {
            root.SetActive(false);
            heartbeat = SchoolSounds.Heartbeat();
            breath = SchoolSounds.Breath();
        }

        public void Play(Action done)
        {
            if (!Playing) StartCoroutine(Run(done));
        }

        IEnumerator Run(Action done)
        {
            Playing = true;
            Transform mira = miraBody.transform;
            normalSize = sceneCamera.orthographicSize;
            if (follow) follow.enabled = false;
            Vector3 start = sceneCamera.transform.position;
            root.SetActive(true);
            ResetScreen();

            // 1. Her locker slowly opens, and the camera moves in on the piece inside.
            Vector3 lockerView = new Vector3(locker.transform.position.x - 1f, locker.transform.position.y + 2.6f, start.z);
            locker.OpenSlowly();
            yield return Over(1.2f, t =>
            {
                Bars(t);
                Frame(Vector3.Lerp(start, lockerView, Smooth(t)), Mathf.Lerp(normalSize, normalSize * 0.7f, Smooth(t)));
            });
            float wait = 0f;
            while (!locker.IsOpen && wait < 5f) { wait += Time.deltaTime; yield return null; }
            Vector3 piece = locker.drawingPiece.transform.position;
            Vector3 pieceView = new Vector3(piece.x, piece.y, start.z);
            yield return Over(1.3f, t => Frame(Vector3.Lerp(lockerView, pieceView, Smooth(t)), Mathf.Lerp(normalSize * 0.7f, normalSize * 0.32f, Smooth(t))));
            yield return new WaitForSeconds(0.9f);

            // 2. She approaches and takes it out.
            Vector3 walkView = new Vector3((mira.position.x + piece.x) / 2f, mira.position.y + 1f, start.z);
            yield return Over(0.9f, t => Frame(Vector3.Lerp(pieceView, walkView, Smooth(t)), Mathf.Lerp(normalSize * 0.32f, normalSize * 0.55f, Smooth(t))));
            yield return WalkTo(locker.transform.position.x - 0.7f, 2.4f, 4f);
            miraSprite.flipX = false;
            if (pickup) effects.PlayOneShot(pickup);
            locker.TakePiece();
            yield return new WaitForSeconds(0.5f);

            // 3. She puts it together with the others and looks at the full drawing.
            Vector3 faceView = new Vector3(mira.position.x + 0.3f, mira.position.y + 0.6f, start.z);
            StartCoroutine(Over(1f, t => Frame(Vector3.Lerp(walkView, faceView, Smooth(t)), Mathf.Lerp(normalSize * 0.55f, normalSize * 0.5f, t))));
            drawingGroup.gameObject.SetActive(true);
            Vector2 home = drawingGroup.anchoredPosition;
            yield return Over(1.1f, t =>
            {
                float e = Smooth(t);
                pieceOne.anchoredPosition = Vector2.Lerp(new Vector2(380f, 260f), Vector2.zero, e);
                pieceTwo.anchoredPosition = Vector2.Lerp(new Vector2(420f, -300f), Vector2.zero, e);
                pieceOne.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(-14f, 0f, e));
                pieceTwo.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(11f, 0f, e));
                SetAlpha(pieceOne, e);
                SetAlpha(pieceTwo, e);
            });
            yield return new WaitForSeconds(0.3f);
            yield return Over(1.2f, t =>
            {
                float e = Smooth(t);
                pieceThree.anchoredPosition = Vector2.Lerp(new Vector2(-520f, -60f), Vector2.zero, e);
                pieceThree.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(20f, 0f, e));
                SetAlpha(pieceThree, e);
            });
            if (pageTurn) effects.PlayOneShot(pageTurn);
            yield return Over(0.25f, t => flashOverlay.color = new Color(1f, 1f, 1f, 0.35f * (1f - t)));
            yield return new WaitForSeconds(0.8f);
            yield return Speak("Mira", "Who... is that?", 1.4f);
            yield return Speak("Mira", "He looks just like me...", 1.6f);

            // 4. Her heartbeat races, she shakes and holds her chest; the drawing falls.
            StartCoroutine(Heartbeat());
            miraBody.constraints = RigidbodyConstraints2D.FreezeAll;
            Vector3 miraHome = mira.position;
            Vector3 miraScale = mira.localScale;
            Vector3 closeUp = new Vector3(mira.position.x, mira.position.y + 0.85f, start.z);
            StartCoroutine(Speak("Mira", "I can't... breathe...", 2.6f));
            yield return Over(4.6f, t =>
            {
                beatInterval = Mathf.Lerp(0.95f, 0.36f, t);
                beatVolume = Mathf.Lerp(0.45f, 0.95f, t);
                drawingGroup.anchoredPosition = home + UnityEngine.Random.insideUnitCircle * Mathf.Lerp(1f, 10f, t);
                mira.position = miraHome + (Vector3)(UnityEngine.Random.insideUnitCircle * Mathf.Lerp(0f, 0.04f, t));
                mira.localScale = new Vector3(miraScale.x, miraScale.y * Mathf.Lerp(1f, 0.95f, t), miraScale.z); // curls over, hand on her chest
                Frame(Vector3.Lerp(faceView, closeUp, Smooth(t)), Mathf.Lerp(normalSize * 0.5f, normalSize * 0.3f, Smooth(t)));
            });
            mira.position = miraHome;
            HideSpeech();
            yield return Over(1f, t =>
            {
                drawingGroup.anchoredPosition = home + new Vector2(t * 70f, -t * t * 760f);
                drawingGroup.localEulerAngles = new Vector3(0f, 0f, -t * 30f);
                SetGroupAlpha(1f - t);
            });
            drawingGroup.gameObject.SetActive(false);

            // 5. Broken flashbacks, each blurry and gone before she can understand it.
            beatInterval = 0.33f;
            if (laughter) effects.PlayOneShot(laughter, 0.75f);
            yield return Flashback(swingsFlashback, 2f, t =>
            {
                float swing = Mathf.Sin(t * 9f) * 16f;
                leftSeat.localEulerAngles = new Vector3(0f, 0f, swing);
                rightSeat.localEulerAngles = new Vector3(0f, 0f, swing);
            });
            yield return Black(0.3f);

            Vector2 left = leftHand.anchoredPosition, right = rightHand.anchoredPosition;
            bool screamed = false;
            yield return Flashback(handsFlashback, 1.9f, t =>
            {
                float apart = Mathf.Max(0f, t - 0.4f) * 300f;
                leftHand.anchoredPosition = left + new Vector2(-apart * 0.3f, 0f);
                rightHand.anchoredPosition = right + new Vector2(apart, -apart * 0.2f);
                if (!screamed && t > 0.45f)
                {
                    screamed = true;
                    if (scream) effects.PlayOneShot(scream, 0.85f);
                    if (whisper) effects.PlayOneShot(whisper, 0.5f);
                }
            });
            yield return Black(0.3f);

            beatInterval = 0.28f;
            yield return Flashback(carFlashback, 1.4f, t =>
            {
                headlights.localScale = Vector3.one * Mathf.Lerp(0.3f, 1.9f, t * t);
                flashOverlay.color = new Color(1f, 1f, 1f, Mathf.Clamp01((t - 0.75f) * 4f));
            });
            flashOverlay.color = new Color(1f, 1f, 1f, 0f);

            // 6. The heartbeat at its loudest... then it stops. Silence. A tearful breath.
            beatVolume = 1f;
            darkOverlay.color = Color.black;
            yield return new WaitForSeconds(0.9f);
            beating = false;
            heartSource.Stop();
            effects.Stop();
            yield return new WaitForSeconds(1.7f);
            if (breath) effects.PlayOneShot(breath, 1f);
            mira.localScale = miraScale;
            miraBody.constraints = RigidbodyConstraints2D.FreezeRotation;
            Vector3 from = sceneCamera.transform.position;
            float size = sceneCamera.orthographicSize;
            Vector3 back = CameraOnMira(start);
            yield return Over(1.5f, t =>
            {
                darkOverlay.color = new Color(0f, 0f, 0f, 1f - t);
                Bars(1f - t);
                Frame(Vector3.Lerp(from, back, Smooth(t)), Mathf.Lerp(size, normalSize, Smooth(t)));
            });
            root.SetActive(false);
            sceneCamera.orthographicSize = normalSize;
            if (follow) follow.enabled = true;

            // 7. She runs on, past the classroom, and the player takes over.
            yield return WalkTo(runPastTo, 7f, 2.5f);
            Playing = false;
            if (done != null) done();
        }

        // Moves Mira with her own walk/run animations and footsteps.
        IEnumerator WalkTo(float x, float speed, float maxSeconds)
        {
            miraMotion.scripted = true;
            float time = 0f;
            while (Mathf.Abs(x - miraBody.position.x) > 0.15f && time < maxSeconds)
            {
                float dir = Mathf.Sign(x - miraBody.position.x);
                miraBody.velocity = new Vector2(dir * speed, miraBody.velocity.y);
                miraSprite.flipX = dir < 0f;
                time += Time.deltaTime;
                yield return null;
            }
            miraBody.velocity = new Vector2(0f, miraBody.velocity.y);
            yield return null;
            miraMotion.scripted = false;
        }

        IEnumerator Speak(string speaker, string words, float hold)
        {
            speechBox.SetActive(true);
            speechName.text = speaker;
            speechText.text = "";
            foreach (char letter in words)
            {
                speechText.text += letter;
                yield return new WaitForSeconds(0.045f);
            }
            yield return new WaitForSeconds(hold);
            if (speechText.text == words) HideSpeech();
        }

        void HideSpeech()
        {
            speechBox.SetActive(false);
        }

        IEnumerator Flashback(CanvasGroup group, float seconds, Action<float> animate)
        {
            group.gameObject.SetActive(true);
            RectTransform rect = (RectTransform)group.transform;
            Vector2 home = rect.anchoredPosition;
            yield return Over(seconds, t =>
            {
                float visible = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
                float flicker = UnityEngine.Random.value < 0.14f ? 0.2f : 1f;
                group.alpha = visible * flicker * 0.8f;
                rect.anchoredPosition = home + UnityEngine.Random.insideUnitCircle * 7f;
                darkOverlay.color = new Color(0f, 0f, 0f, 0.94f);
                animate(t);
            });
            rect.anchoredPosition = home;
            group.alpha = 0f;
            group.gameObject.SetActive(false);
        }

        IEnumerator Black(float seconds)
        {
            darkOverlay.color = Color.black;
            yield return new WaitForSeconds(seconds);
        }

        IEnumerator Heartbeat()
        {
            beating = true;
            while (beating)
            {
                heartSource.PlayOneShot(heartbeat, beatVolume);
                yield return new WaitForSeconds(beatInterval);
            }
        }

        static IEnumerator Over(float seconds, Action<float> step)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                step(t);
                yield return null;
            }
            step(1f);
        }

        void ResetScreen()
        {
            drawingGroup.gameObject.SetActive(false);
            drawingGroup.localEulerAngles = Vector3.zero;
            SetGroupAlpha(1f);
            foreach (RectTransform piece in new[] { pieceOne, pieceTwo, pieceThree })
            {
                piece.anchoredPosition = Vector2.zero;
                piece.localEulerAngles = Vector3.zero;
                SetAlpha(piece, 0f);
            }
            foreach (CanvasGroup group in new[] { swingsFlashback, handsFlashback, carFlashback })
            {
                group.alpha = 0f;
                group.gameObject.SetActive(false);
            }
            darkOverlay.color = new Color(0f, 0f, 0f, 0f);
            flashOverlay.color = new Color(1f, 1f, 1f, 0f);
            HideSpeech();
            Bars(0f);
        }

        void Bars(float t)
        {
            float height = Mathf.Lerp(0f, 110f, Smooth(t));
            topBar.sizeDelta = new Vector2(topBar.sizeDelta.x, height);
            bottomBar.sizeDelta = new Vector2(bottomBar.sizeDelta.x, height);
        }

        Vector3 CameraOnMira(Vector3 home)
        {
            Vector3 mira = miraBody.transform.position;
            if (!follow) return home;
            return new Vector3(Mathf.Clamp(mira.x, follow.minX, follow.maxX), Mathf.Clamp(mira.y, follow.minY, follow.maxY), home.z);
        }

        void Frame(Vector3 position, float size)
        {
            sceneCamera.transform.position = new Vector3(position.x, position.y, sceneCamera.transform.position.z);
            sceneCamera.orthographicSize = size;
        }

        static void SetAlpha(RectTransform piece, float alpha)
        {
            Graphic graphic = piece.GetComponent<Graphic>();
            if (graphic) graphic.color = new Color(graphic.color.r, graphic.color.g, graphic.color.b, alpha);
        }

        void SetGroupAlpha(float alpha)
        {
            CanvasGroup group = drawingGroup.GetComponent<CanvasGroup>();
            if (group) group.alpha = alpha;
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
