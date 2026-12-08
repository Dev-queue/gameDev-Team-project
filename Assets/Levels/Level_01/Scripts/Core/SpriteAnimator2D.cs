using UnityEngine;

namespace Distorted.LevelOne
{
    
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteAnimator2D : MonoBehaviour
    {
        public SpriteRenderer target;
        public Sprite[] frames = new Sprite[0];
        public float framesPerSecond = 10f;
        public bool loop = true;

        private float timer;
        private int frameIndex;
        private bool playing;

        private void Awake()
        {
            if (target == null)
                target = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            if (frames != null && frames.Length > 0)
                SetFrame(0);
        }

        public void Play(Sprite[] newFrames, float newFps, bool shouldLoop)
        {
            if (newFrames == null || newFrames.Length == 0)
                return;

            bool sameClip = frames == newFrames && Mathf.Approximately(framesPerSecond, newFps) && loop == shouldLoop;
            if (sameClip && playing)
                return;

            frames = newFrames;
            framesPerSecond = Mathf.Max(1f, newFps);
            loop = shouldLoop;
            frameIndex = 0;
            timer = 0f;
            playing = true;
            SetFrame(0);
        }

        public void SetFrame(int index)
        {
            if (frames == null || frames.Length == 0 || target == null)
                return;

            frameIndex = Mathf.Clamp(index, 0, frames.Length - 1);
            target.sprite = frames[frameIndex];
        }

        private void Update()
        {
            if (!playing || frames == null || frames.Length <= 1)
                return;

            timer += Time.deltaTime;
            float secondsPerFrame = 1f / Mathf.Max(1f, framesPerSecond);

            while (timer >= secondsPerFrame)
            {
                timer -= secondsPerFrame;
                frameIndex++;

                if (frameIndex >= frames.Length)
                {
                    if (loop)
                        frameIndex = 0;
                    else
                    {
                        frameIndex = frames.Length - 1;
                        playing = false;
                    }
                }

                SetFrame(frameIndex);
            }
        }
    }
}
