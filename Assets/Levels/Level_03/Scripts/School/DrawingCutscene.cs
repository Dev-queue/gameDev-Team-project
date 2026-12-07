using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Level3
{
    // Level 3 Cutscene "The Drawing" (GDD 5.2). Played with coroutines (Lab 9):
    // the last piece joins the others, the full drawing shows Mira and the boy,
    // her heartbeat races, the drawing falls, broken flashbacks flicker
    // (swings + laughter, a hand letting go + scream + "don't leave me", a car light),
    // the heartbeat stops, silence, a breath, and control returns.
    public class DrawingCutscene : MonoBehaviour
    {
        [Header("Screen")]
        public GameObject root;
        public RectTransform topBar, bottomBar;
        public Image darkOverlay, flashOverlay;
        public Text caption;

        [Header("Drawing")]
        public RectTransform drawingGroup;
        public RectTransform pieceOne, pieceTwo, pieceThree;
        public Image fullDrawing;

        [Header("Flashbacks")]
        public CanvasGroup swingsFlashback, handsFlashback, carFlashback;
        public RectTransform leftSeat, rightSeat, leftHand, rightHand, headlights;

        [Header("World")]
        public Camera sceneCamera;
        public CameraFollow follow;
        public Transform mira;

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
            normalSize = sceneCamera.orthographicSize;
            if (follow) follow.enabled = false;
            Vector3 cameraHome = sceneCamera.transform.position;
            root.SetActive(true);
            ResetScreen();
            if (pickup) effects.PlayOneShot(pickup);

            // The screen narrows and the camera moves in on Mira.
            yield return Over(0.8f, t =>
            {
                Bars(t);
                Frame(cameraHome, Vector3.Lerp(cameraHome, Focus(0.4f), t), Mathf.Lerp(normalSize, normalSize * 0.72f, t));
            });

            // She puts the last piece together with the others.
            drawingGroup.gameObject.SetActive(true);
            Vector2 a = pieceOne.anchoredPosition, b = pieceTwo.anchoredPosition, c = pieceThree.anchoredPosition;
            Say("Mira takes the last piece out of her locker and fits it to the others.");
            yield return Over(1.6f, t =>
            {
                float e = Smooth(t);
                pieceOne.anchoredPosition = Vector2.Lerp(a + new Vector2(-520f, 40f), a, e);
                pieceTwo.anchoredPosition = Vector2.Lerp(b + new Vector2(520f, -40f), b, e);
                pieceThree.anchoredPosition = Vector2.Lerp(c + new Vector2(0f, -420f), c, e);
                SetGroupAlpha(drawingGroup, e);
            });
            if (pageTurn) effects.PlayOneShot(pageTurn);
            yield return Over(1f, t =>
            {
                fullDrawing.color = new Color(1f, 1f, 1f, t);
                foreach (RectTransform piece in new[] { pieceOne, pieceTwo, pieceThree })
                    piece.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f - t);
            });
            Say("Herself... and a boy who looks just like her, holding hands.");
            yield return new WaitForSeconds(2.4f);

            // Her heartbeat grows louder and faster; her hands start to shake.
            StartCoroutine(Heartbeat());
            Say("Her heart is pounding. She can't breathe.");
            Vector2 drawingHome = drawingGroup.anchoredPosition;
            Vector3 focus = Focus(0.9f);
            yield return Over(4.5f, t =>
            {
                beatInterval = Mathf.Lerp(0.95f, 0.38f, t);
                beatVolume = Mathf.Lerp(0.45f, 0.9f, t);
                float shake = Mathf.Lerp(0f, 9f, t);
                drawingGroup.anchoredPosition = drawingHome + UnityEngine.Random.insideUnitCircle * shake;
                Frame(cameraHome, Vector3.Lerp(Focus(0.4f), focus, t), Mathf.Lerp(normalSize * 0.72f, normalSize * 0.5f, t));
            });

            // The drawing falls from her hands.
            Say("");
            yield return Over(1f, t =>
            {
                drawingGroup.anchoredPosition = drawingHome + new Vector2(t * 60f, -t * t * 700f);
                drawingGroup.localEulerAngles = new Vector3(0f, 0f, -t * 28f);
                SetGroupAlpha(drawingGroup, 1f - t);
            });
            drawingGroup.gameObject.SetActive(false);

            // Broken flashbacks, each blurry and gone before she can understand it.
            beatInterval = 0.34f;
            if (laughter) effects.PlayOneShot(laughter, 0.7f);
            yield return Flashback(swingsFlashback, 1.9f, t =>
            {
                float swing = Mathf.Sin(t * 9f) * 18f;
                leftSeat.localEulerAngles = new Vector3(0f, 0f, swing);
                rightSeat.localEulerAngles = new Vector3(0f, 0f, swing);
            });
            yield return Black(0.25f);

            if (scream) effects.PlayOneShot(scream, 0.8f);
            if (whisper) effects.PlayOneShot(whisper, 0.55f);
            Vector2 left = leftHand.anchoredPosition, right = rightHand.anchoredPosition;
            yield return Flashback(handsFlashback, 1.7f, t =>
            {
                float apart = Mathf.Max(0f, t - 0.35f) * 260f;
                leftHand.anchoredPosition = left + new Vector2(-apart, 0f);
                rightHand.anchoredPosition = right + new Vector2(apart, -apart * 0.15f);
            });
            yield return Black(0.25f);

            beatInterval = 0.3f;
            yield return Flashback(carFlashback, 1.3f, t =>
            {
                headlights.localScale = Vector3.one * Mathf.Lerp(0.35f, 1.8f, t * t);
                flashOverlay.color = new Color(1f, 1f, 1f, Mathf.Clamp01((t - 0.75f) * 4f));
            });
            flashOverlay.color = new Color(1f, 1f, 1f, 0f);

            // The heartbeat reaches its loudest point and stops. Silence.
            beatVolume = 1f;
            darkOverlay.color = Color.black;
            yield return new WaitForSeconds(0.9f);
            beating = false;
            heartSource.Stop();
            effects.Stop();
            yield return new WaitForSeconds(1.6f);

            // A torn breath, and Mira is back.
            if (breath) effects.PlayOneShot(breath, 0.9f);
            Say("Mira gasps for air.");
            Vector3 from = sceneCamera.transform.position;
            float size = sceneCamera.orthographicSize;
            yield return Over(1.4f, t =>
            {
                darkOverlay.color = new Color(0f, 0f, 0f, 1f - t);
                Bars(1f - t);
                Frame(cameraHome, Vector3.Lerp(from, CameraOnMira(cameraHome), t), Mathf.Lerp(size, normalSize, t));
            });
            Say("");
            root.SetActive(false);
            sceneCamera.orthographicSize = normalSize;
            if (follow) follow.enabled = true;
            Playing = false;
            if (done != null) done();
        }

        IEnumerator Flashback(CanvasGroup group, float seconds, Action<float> animate)
        {
            group.gameObject.SetActive(true);
            RectTransform rect = (RectTransform)group.transform;
            Vector2 home = rect.anchoredPosition;
            yield return Over(seconds, t =>
            {
                // Flickering, unsteady and soft at the edges of the moment.
                float visible = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
                float flicker = UnityEngine.Random.value < 0.12f ? 0.25f : 1f;
                group.alpha = visible * flicker * 0.85f;
                rect.anchoredPosition = home + UnityEngine.Random.insideUnitCircle * 6f;
                darkOverlay.color = new Color(0f, 0f, 0f, 0.92f);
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
            fullDrawing.color = new Color(1f, 1f, 1f, 0f);
            foreach (RectTransform piece in new[] { pieceOne, pieceTwo, pieceThree })
                piece.GetComponent<Image>().color = Color.white;
            foreach (CanvasGroup group in new[] { swingsFlashback, handsFlashback, carFlashback })
            {
                group.alpha = 0f;
                group.gameObject.SetActive(false);
            }
            darkOverlay.color = new Color(0f, 0f, 0f, 0f);
            flashOverlay.color = new Color(1f, 1f, 1f, 0f);
            Bars(0f);
            Say("");
        }

        void Bars(float t)
        {
            float height = Mathf.Lerp(0f, 110f, Smooth(t));
            topBar.sizeDelta = new Vector2(topBar.sizeDelta.x, height);
            bottomBar.sizeDelta = new Vector2(bottomBar.sizeDelta.x, height);
        }

        Vector3 Focus(float up)
        {
            return new Vector3(mira.position.x, mira.position.y + up, sceneCamera.transform.position.z);
        }

        Vector3 CameraOnMira(Vector3 home)
        {
            if (!follow) return home;
            return new Vector3(Mathf.Clamp(mira.position.x, follow.minX, follow.maxX),
                Mathf.Clamp(mira.position.y, follow.minY, follow.maxY), home.z);
        }

        void Frame(Vector3 home, Vector3 position, float size)
        {
            sceneCamera.transform.position = new Vector3(position.x, position.y, home.z);
            sceneCamera.orthographicSize = size;
        }

        void Say(string words)
        {
            bool subtitles = PlayerPrefs.GetInt("Distorted.Subtitles", 1) == 1;
            caption.text = subtitles ? words : "";
        }

        static void SetGroupAlpha(RectTransform group, float alpha)
        {
            CanvasGroup canvasGroup = group.GetComponent<CanvasGroup>();
            if (canvasGroup) canvasGroup.alpha = alpha;
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
