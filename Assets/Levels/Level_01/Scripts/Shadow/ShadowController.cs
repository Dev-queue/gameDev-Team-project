using UnityEngine;

namespace Distorted.LevelOne
{
    
    public sealed class ShadowController : MonoBehaviour
    {
        public enum ShadowState
        {
            Dormant,
            Patrol,
            Alert,
            Investigate,
            Chase,
            Stunned
        }

        [Header("References")]
        public PlayerController2D player;
        public Animator animator;
        public SpriteAnimator2D frameAnimator; 
        public SpriteRenderer spriteRenderer;
        public Transform visual;
        public GameObject alertMark;
        public GameObject dustPuffPrefab;

        [Header("Fallback frames")]
        public Sprite[] idleFrames;
        public Sprite[] alertFrames;
        public Sprite[] chaseFrames;
        public Sprite[] stunFrames;

        [Header("Movement")]
        public float patrolSpeed = 1.8f;
        public float chaseSpeed = 5.2f;
        public float verticalSpeed = 4.5f;
        public float captureDistance = 1.25f;
        public float patrolMinX = -7.2f;
        public float patrolMaxX = -5.8f;
        public float alertDuration = 0.9f;
        public bool startPatrolling;

        public ShadowState State { get; private set; }
        public bool IsAwake { get { return State != ShadowState.Dormant && State != ShadowState.Stunned; } }

        private float patrolDirection = 1f;
        private float patrolTimer;
        private float alertTimer;
        private float stunTimer;
        private bool capturing;
        private bool animatorHasParameters;
        private float lastX;
        private float actualSpeed;
        private ShadowState lastAnimatedState = ShadowState.Dormant;

        private void Start()
        {
            if (player == null)
                player = FindObjectOfType<PlayerController2D>();

            if (visual == null)
                visual = transform;

            if (alertMark != null)
                alertMark.SetActive(false);

            animatorHasParameters = HasAnimatorParameter("State") && HasAnimatorParameter("Speed");
            lastX = transform.position.x;

            if (startPatrolling)
            {
                State = ShadowState.Patrol;
            }
            else
            {
                State = ShadowState.Dormant;
                SetVisible(false);
            }

            UpdateAnimation(0f);
        }

        private bool HasAnimatorParameter(string parameterName)
        {
            if (animator == null || animator.runtimeAnimatorController == null)
                return false;

            AnimatorControllerParameter[] parameters = animator.parameters;
            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].name == parameterName)
                    return true;
            }

            return false;
        }

        private void Update()
        {
            if (player == null || capturing)
                return;

            switch (State)
            {
                case ShadowState.Patrol:
                    UpdatePatrol();
                    break;
                case ShadowState.Alert:
                    UpdateAlert();
                    break;
                case ShadowState.Investigate:
                    UpdateInvestigate();
                    break;
                case ShadowState.Chase:
                    UpdateChase();
                    break;
                case ShadowState.Stunned:
                    UpdateStunned();
                    break;
            }

            BobVisual();

            float movement = transform.position.x - lastX;
            actualSpeed = Mathf.Abs(movement) / Mathf.Max(0.0001f, Time.deltaTime);
            UpdateFacing(movement);
            UpdateAnimation(actualSpeed);
            lastX = transform.position.x;
        }

        private void UpdateFacing(float movement)
        {
            if (spriteRenderer == null)
                return;

            if (movement > 0.0005f)
                spriteRenderer.flipX = true;
            else if (movement < -0.0005f)
                spriteRenderer.flipX = false;
        }

        private void UpdatePatrol()
        {
            patrolTimer += Time.deltaTime;

            Vector3 position = transform.position;
            position.x += patrolDirection * patrolSpeed * Time.deltaTime;

            if (position.x >= patrolMaxX)
            {
                position.x = patrolMaxX;
                patrolDirection = -1f;
            }
            else if (position.x <= patrolMinX)
            {
                position.x = patrolMinX;
                patrolDirection = 1f;
            }

            position.y = Mathf.MoveTowards(position.y, player.transform.position.y + 0.9f, verticalSpeed * Time.deltaTime);
            transform.position = position;

            if (patrolTimer > 1.3f && player.transform.position.x > patrolMaxX + 0.8f)
                EnterAlert();
        }

        private void EnterAlert()
        {
            State = ShadowState.Alert;
            alertTimer = alertDuration;
            if (alertMark != null)
                alertMark.SetActive(true);
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayChaserAlert();
        }

        private void UpdateAlert()
        {
            alertTimer -= Time.deltaTime;
            if (alertTimer <= 0f)
            {
                if (alertMark != null)
                    alertMark.SetActive(false);
                State = ShadowState.Chase;
            }
        }

        private void UpdateInvestigate()
        {
            LightZone zone = FindLightZoneForPlayer();
            if (zone == null || !player.IsInLightZone)
            {
                State = ShadowState.Chase;
                return;
            }

            Bounds bounds = zone.WorldBounds;
            float targetX = transform.position.x < player.transform.position.x
                ? bounds.min.x - 0.7f
                : bounds.max.x + 0.7f;

            MoveTowards(targetX, chaseSpeed * 0.85f);
        }

        private void UpdateChase()
        {
            if (player.IsInLightZone)
            {
                State = ShadowState.Investigate;
                return;
            }

            MoveTowards(player.transform.position.x, chaseSpeed);

            if (Vector2.Distance(transform.position, player.transform.position + Vector3.up * 0.9f) <= captureDistance)
                CapturePlayer();
        }

        private void UpdateStunned()
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f)
                State = ShadowState.Chase;
        }

        private void MoveTowards(float targetX, float speed)
        {
            Vector3 position = transform.position;
            float maxStep = Mathf.Max(0.01f, speed) * Time.deltaTime;

            position.x = Mathf.MoveTowards(position.x, targetX, maxStep);
            position.y = Mathf.MoveTowards(
                position.y,
                player.transform.position.y + 0.9f,
                verticalSpeed * Time.deltaTime);

            transform.position = position;
        }

        private void BobVisual()
        {
            if (visual == null)
                return;

            Vector3 local = visual.localPosition;
            local.y = Mathf.Sin(Time.time * 2.6f) * 0.07f;
            visual.localPosition = local;
        }

        private void CapturePlayer()
        {
            if (capturing || player.IsCaptured)
                return;

            capturing = true;
            State = ShadowState.Dormant;
            player.Capture(transform);

            if (RoomSequenceController.Instance != null)
                RoomSequenceController.Instance.OnPlayerCaught();
            if (ChaseSequenceController.Instance != null)
                ChaseSequenceController.Instance.OnPlayerCaught();
        }

        public void ActivateChase()
        {
            capturing = false;
            SetVisible(true);
            State = ShadowState.Alert;
            alertTimer = 0.7f;
            if (alertMark != null)
                alertMark.SetActive(true);
            if (LevelOneAudio.Instance != null)
                LevelOneAudio.Instance.PlayChaserAlert();
        }

        public void ActivatePatrol()
        {
            capturing = false;
            SetVisible(true);
            State = ShadowState.Patrol;
            patrolTimer = 0f;
        }

        public void Stun(float seconds)
        {
            if (capturing)
                return;

            State = ShadowState.Stunned;
            stunTimer = seconds;
            if (alertMark != null)
                alertMark.SetActive(false);
            SpawnDust();
        }

        public void Freeze()
        {
            State = ShadowState.Dormant;
            if (alertMark != null)
                alertMark.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            if (visual != null)
                visual.gameObject.SetActive(visible);
            else if (spriteRenderer != null)
                spriteRenderer.enabled = visible;

            if (alertMark != null)
                alertMark.SetActive(false);
        }

        private LightZone FindLightZoneForPlayer()
        {
            LightZone[] zones = FindObjectsOfType<LightZone>();
            Vector3 targetPoint = player.transform.position + Vector3.up * 0.9f;
            for (int i = 0; i < zones.Length; i++)
            {
                if (zones[i].WorldBounds.Contains(targetPoint))
                    return zones[i];
            }

            return null;
        }

        private void SpawnDust()
        {
            if (dustPuffPrefab == null)
                return;

            GameObject puff = Instantiate(dustPuffPrefab, transform.position + Vector3.up * 0.8f, Quaternion.identity);
            ParticleSystem particles = puff.GetComponent<ParticleSystem>();
            if (particles != null)
                particles.Play();
            Destroy(puff, 1.5f);
        }

        private void UpdateAnimation(float speed)
        {
            if (animator != null && animatorHasParameters)
            {
                animator.SetInteger("State", (int)State);
                animator.SetFloat("Speed", speed);
                animator.speed = State == ShadowState.Chase
                    ? Mathf.Clamp(speed / Mathf.Max(0.01f, chaseSpeed), 0.55f, 1.5f)
                    : 1f;
                return;
            }

            if (frameAnimator == null)
                return;

            if (lastAnimatedState == State)
                return;

            lastAnimatedState = State;

            switch (State)
            {
                case ShadowState.Alert:
                    frameAnimator.Play(alertFrames, 6f, true);
                    break;
                case ShadowState.Chase:
                    frameAnimator.Play(chaseFrames, 8f, true);
                    break;
                case ShadowState.Stunned:
                    frameAnimator.Play(stunFrames, 8f, true);
                    break;
                default:
                    frameAnimator.Play(idleFrames, 6f, true);
                    break;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.6f, 0.2f, 0.8f, 0.5f);
            Gizmos.DrawLine(new Vector3(patrolMinX, transform.position.y, 0f), new Vector3(patrolMaxX, transform.position.y, 0f));
        }
    }
}
