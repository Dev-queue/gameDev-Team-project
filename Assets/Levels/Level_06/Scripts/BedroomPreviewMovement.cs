using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;
using Distorted.SystemUI;

namespace Levels.Level6
{
    public sealed class BedroomPreviewMovement : MonoBehaviour
    {
        [SerializeField] private float speed = 4.5f;
        [SerializeField] private Vector2 minimum = new Vector2(-7.25f, -3.8f);
        [SerializeField] private Vector2 maximum = new Vector2(7.25f, 0.1f);

        [SerializeField] private Camera followCamera;
        [SerializeField] private Vector2 bedroomCameraEdges;
        [SerializeField] private float jumpSpeed = 8.4f;
        [SerializeField] private GameplayHudPanels hud;
        [SerializeField] private Animator miraAnimator;
        [SerializeField] private SpriteRenderer miraSprite;
        [FormerlySerializedAs("jumpSound")]
        [SerializeField] private AudioClip runningSound;
        [SerializeField] private AudioClip footstepsSound;
        private AudioSource movementAudio;
        private AudioClip landingSound;
        private AudioSource landingAudio;
        private float initialCameraX;
        private bool wasFalling;
        private bool running;
        private string animationState;
        public bool IsHudOpen => hud != null && hud.BlocksGameplay;
        internal void UseSharedHud(GameplayHudPanels panels) => hud = panels;
        private Rigidbody2D body;
        private float horizontalInput;
        private bool jumpRequested;
        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
        private Collider2D streetPlayerCollider;
        private bool alignStreetSprite;
        private float streetCameraBottom;
        private bool inAccidentStreet;
        internal static readonly Color WarmMiraColor = new Color(1f, .93f, .84f);
        private static readonly Color CoolMiraColor = new Color(.82f, .91f, 1f);
        internal float HeightAboveStreet => transform.position.y - minimum.y;
        internal SpriteRenderer StreetArtwork => miraSprite;

        internal void SetCameraEdges(float left, float right)
        {
            bedroomCameraEdges = new Vector2(left, right);
        }

#if UNITY_EDITOR
        internal static MiraHealth SpawnStreetPreview(Scene scene)
        {
            const string art = "Assets/Levels/Level_06/Art/Animated Mira/";
            const string audio = "Assets/Levels/Level_06/Audio/";
            var controller = UnityEditor.AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(art + "Mira.controller");
            if (controller == null)
                controller = UnityEditor.AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                    "Assets/Shared/Prefabs/Animated Mira/Mira.controller");
            if (controller == null)
                return null;

            GameObject player = new GameObject("Mira (Street Preview)");
            player.SetActive(false);
            SceneManager.MoveGameObjectToScene(player, scene);
            player.tag = "Player";
            player.transform.localScale = Vector3.one * 1.65f;
            Rigidbody2D previewBody = player.AddComponent<Rigidbody2D>();
            previewBody.gravityScale = 2.4f;
            previewBody.constraints = RigidbodyConstraints2D.FreezeRotation;
            BoxCollider2D collider = player.AddComponent<BoxCollider2D>();
            collider.offset = new Vector2(0f, -.95f);
            collider.size = new Vector2(.36f, .66f);
            GameObject visual = new GameObject("Animated Mira");
            visual.transform.SetParent(player.transform, false);
            SpriteRenderer sprite = visual.AddComponent<SpriteRenderer>();
            sprite.sortingOrder = 14;
            sprite.color = CoolMiraColor;
            Animator animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            MiraHealth health = player.AddComponent<MiraHealth>();
            BedroomPreviewMovement movement = player.AddComponent<BedroomPreviewMovement>();
            movement.speed = 7f;
            movement.miraAnimator = animator;
            movement.miraSprite = sprite;
            movement.footstepsSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(audio + "Mira Footsteps.mp3");
            movement.runningSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(audio + "Mira Jump.mp3");
            player.SetActive(true);
            Physics2D.SyncTransforms();
            movement.EnterAccidentStreet(scene);
            return health;
        }
#endif

        internal void EnterAccidentStreet(Scene scene)
        {
            if (gameObject.scene != scene)
                SceneManager.MoveGameObjectToScene(gameObject, scene);
            GameObject[] roots = scene.GetRootGameObjects();
            GameObject door = System.Array.Find(roots, root => root.name == "House_Exit_Door");
            GameObject asphalt = System.Array.Find(roots, root => root.name == "Asphalt");
            followCamera = Camera.main;
            if (door == null || asphalt == null || followCamera == null ||
                !asphalt.TryGetComponent(out BoxCollider2D asphaltCollider))
                return;

            // The street walking lane runs through the asphalt, below the curb.
            Vector2 roadSize = asphaltCollider.size;
            asphaltCollider.offset -= Vector2.up * (roadSize.y * .25f);
            asphaltCollider.size = new Vector2(roadSize.x, roadSize.y * .5f);
            Physics2D.SyncTransforms();
            Bounds ground = asphaltCollider.bounds;
            inAccidentStreet = true;
            streetCameraBottom = asphalt.GetComponent<SpriteRenderer>().bounds.min.y + .12f;
            if (miraSprite != null)
                miraSprite.color = CoolMiraColor;
            Collider2D playerCollider = GetComponent<Collider2D>();
            streetPlayerCollider = playerCollider;
            alignStreetSprite = playerCollider != null && miraSprite != null && miraSprite.transform != transform;
            if (playerCollider != null)
            {
                foreach (GameObject root in roots)
                {
                    if ((root.name == "Sidewalk" || root.name == "Curb") &&
                        root.TryGetComponent(out Collider2D raisedSurface))
                        Physics2D.IgnoreCollision(playerCollider, raisedSurface);
                }
            }
            float feetOffset = playerCollider != null ? transform.position.y - playerCollider.bounds.min.y : 0f;
            GameObject spawn = System.Array.Find(roots, root => root.name == "Mira Street Spawn");
            float startX = spawn != null ? spawn.transform.position.x : door.transform.position.x + 1f;
            if (spawn != null && spawn.TryGetComponent(out SpriteRenderer spawnArtwork))
                spawnArtwork.enabled = false;
            float groundY = ground.max.y + feetOffset + .02f;
            minimum = new Vector2(ground.min.x + .4f, groundY);
            maximum = new Vector2(ground.max.x - .4f, groundY);
            SetCameraEdges(ground.min.x, ground.max.x);
            initialCameraX = startX;
            transform.position = new Vector3(startX, groundY, 0f);
            if (body != null)
            {
                body.position = transform.position;
                body.velocity = Vector2.zero;
            }
            horizontalInput = 0f;
            jumpRequested = false;
            wasFalling = false;
            SetMovementSound(null);
            AudioClip streetSteps = Resources.Load<AudioClip>("Level6/StreetFootsteps");
            AudioClip streetRunning = Resources.Load<AudioClip>("Level6/StreetRunning");
            if (streetSteps != null)
                footstepsSound = streetSteps;
            if (streetRunning != null)
                runningSound = streetRunning;
            CreateMovementAudio();
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (miraSprite != null && (gameObject.scene.name == "DistortedBedroom" ||
                gameObject.scene.name == "HouseOfMemories"))
                miraSprite.color = WarmMiraColor;
            if (followCamera != null)
                initialCameraX = followCamera.transform.position.x;
            if (hud != null)
            {
                landingSound = Resources.Load<AudioClip>("Level6/Mira Fall");
                if (landingSound != null)
                {
                    landingAudio = gameObject.AddComponent<AudioSource>();
                    landingAudio.playOnAwake = false;
                    landingAudio.volume = .25f;
                }
            }
            CreateMovementAudio();
        }

        private void CreateMovementAudio()
        {
            if (movementAudio == null && (footstepsSound != null || runningSound != null))
            {
                movementAudio = gameObject.AddComponent<AudioSource>();
                movementAudio.playOnAwake = false;
                movementAudio.loop = true;
                movementAudio.volume = .5f;
            }
        }

        internal void ShowStreetHit()
        {
            if (miraSprite != null)
                StartCoroutine(FlashStreetHit());
        }

        private System.Collections.IEnumerator FlashStreetHit()
        {
            miraSprite.color = new Color(1f, .44f, .44f);
            yield return new WaitForSeconds(.18f);
            miraSprite.color = CoolMiraColor;
        }

        private void LateUpdate()
        {
            if (alignStreetSprite && miraSprite.sprite != null)
            {
                // The house collider extends below the shoes. Match the artwork to the feet collider here.
                float difference = streetPlayerCollider.bounds.min.y - miraSprite.bounds.min.y;
                miraSprite.transform.position += Vector3.up * difference;
                alignStreetSprite = false;
            }

            if (followCamera == null)
                return;

            Vector3 cameraPosition = followCamera.transform.position;
            if (inAccidentStreet && followCamera.orthographic)
                cameraPosition.y = streetCameraBottom + followCamera.orthographicSize;
            cameraPosition.x = body != null && miraAnimator != null
                ? Mathf.Max(initialCameraX, transform.position.x)
                : transform.position.x;
            if (bedroomCameraEdges.y > bedroomCameraEdges.x && followCamera.orthographic)
            {
                float left = bedroomCameraEdges.x;
                float right = bedroomCameraEdges.y;
                float halfWidth = followCamera.orthographicSize * followCamera.aspect;
                cameraPosition.x = halfWidth * 2f >= right - left
                    ? (left + right) * .5f
                    : Mathf.Clamp(cameraPosition.x, left + halfWidth, right - halfWidth);
            }
            followCamera.transform.position = cameraPosition;
        }

        private void Update()
        {
            if (IsHudOpen || Time.timeScale == 0f ||
                PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 0)
                SetMovementSound(null);

            if (IsHudOpen)
            {
                horizontalInput = 0f;
                jumpRequested = false;
                PlayAnimation("Mira_Idle");
                return;
            }

            running = miraAnimator != null &&
                (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
            if (body != null)
            {
                horizontalInput = Input.GetAxisRaw("Horizontal");
                if (movementAudio != null && movementAudio.isPlaying &&
                    (horizontalInput == 0f || movementAudio.clip != (running ? runningSound : footstepsSound)))
                    SetMovementSound(null);
                if (Input.GetKeyDown(KeyCode.Space))
                    jumpRequested = true;
                return;
            }

            var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Vector3 previousPosition = transform.position;
            float movementSpeed = running ? speed / .7f : speed;
            Vector3 position = previousPosition + (Vector3)Vector2.ClampMagnitude(input, 1f) * movementSpeed * Time.deltaTime;
            position.x = Mathf.Clamp(position.x, minimum.x, maximum.x);
            position.y = Mathf.Clamp(position.y, minimum.y, maximum.y);
            transform.position = position;
            if (miraAnimator != null)
            {
                if (input.x != 0f)
                    miraSprite.flipX = input.x < 0f;
                bool moving = (position - previousPosition).sqrMagnitude > 0f;
                PlayAnimation(!moving ? "Mira_Idle" : running ? "Mira_Run" : "Mira_walk");
                UpdateMovementSound(moving);
            }
        }

        private void FixedUpdate()
        {
            if (body == null)
                return;

            Vector2 position = body.position;
            float leftLimit = minimum.x;
            if (miraAnimator != null && miraSprite != null && followCamera != null && followCamera.orthographic)
            {
                float cameraLeft = initialCameraX - followCamera.orthographicSize * followCamera.aspect;
                float spriteLeftOffset = transform.position.x - miraSprite.bounds.min.x;
                leftLimit = Mathf.Clamp(cameraLeft + spriteLeftOffset, minimum.x, maximum.x);
            }
            position.x = Mathf.Clamp(position.x, leftLimit, maximum.x);
            if (position != body.position)
                body.position = position;

            Vector2 velocity = body.velocity;
            velocity.x = horizontalInput * speed * (miraAnimator != null && !running ? .7f : 1f);
            velocity.x = Mathf.Max(velocity.x, (leftLimit - position.x) / Time.fixedDeltaTime);
            bool grounded = false;
            if (jumpRequested || miraAnimator != null || movementAudio != null)
            {
                int count = body.GetContacts(contacts);
                for (int i = 0; i < count; i++)
                {
                    if (contacts[i].normal.y < .5f)
                        continue;
                    grounded = true;
                    break;
                }
            }
            if (grounded && wasFalling && landingAudio != null &&
                PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1)
                landingAudio.PlayOneShot(landingSound);
            wasFalling = !grounded && velocity.y < -.5f;

            if (jumpRequested && grounded)
                velocity.y = jumpSpeed;
            jumpRequested = false;
            body.velocity = velocity;
            UpdateMovementSound(grounded && velocity.y <= .05f && Mathf.Abs(velocity.x) > .01f);

            if (miraAnimator != null)
            {
                if (horizontalInput != 0f)
                    miraSprite.flipX = horizontalInput < 0f;
                bool airborne = !grounded || velocity.y > .05f;
                bool moving = Mathf.Abs(velocity.x) > .01f;
                PlayAnimation(airborne ? "Mira_Jump" :
                    !moving ? "Mira_Idle" : running ? "Mira_Run" : "Mira_walk");
            }
        }

        private void PlayAnimation(string state)
        {
            if (miraAnimator == null || animationState == state)
                return;
            animationState = state;
            miraAnimator.Play(state, 0, 0f);
        }

        private void OnDisable()
        {
            StopMovementSound();
            jumpRequested = false;
            horizontalInput = 0f;
            PlayAnimation("Mira_Idle");
            if (body != null)
                body.velocity = Vector2.zero;
        }

        public void StopMovementSound()
        {
            wasFalling = false;
            SetMovementSound(null);
        }

        private void SetMovementSound(AudioClip clip)
        {
            if (movementAudio == null || movementAudio.clip == clip)
                return;

            movementAudio.Stop();
            movementAudio.clip = clip;
            if (clip != null)
                movementAudio.Play();
        }

        private void UpdateMovementSound(bool moving)
        {
            bool soundEnabled = PlayerPrefs.GetInt("Distorted.SoundEffects", 1) == 1;
            SetMovementSound(moving && soundEnabled ? (running ? runningSound : footstepsSound) : null);
        }
    }
}
