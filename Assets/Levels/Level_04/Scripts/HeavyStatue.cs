using UnityEngine;

namespace Levels.Level4
{
    public sealed class HeavyStatue : MonoBehaviour
    {
        public Rigidbody2D body;
        public Rigidbody2D replacement;
        public Transform spawn;
        public LoopManager loop;
        public CameraFollow cameraFollow;
        public RoomBounds home;
        public float holdDuration = .75f;
        private const float BelowWorld = -1.5f;
        private bool stageActive, resetPending;
        private float held;
        private RoomBounds positionRoom;
        private Vector2 roomOffset;
        private Rigidbody2D playerBody;

        public Rigidbody2D Body => body;
        public PressurePlate LockedPlate { get; private set; }

        private void OnEnable()
        {
            if (!loop) return;
            loop.BeforeRecycle += RememberPosition;
            loop.RoomRecycled += MoveWithRoom;
        }

        private void OnDisable()
        {
            if (!loop) return;
            loop.BeforeRecycle -= RememberPosition;
            loop.RoomRecycled -= MoveWithRoom;
        }

        public void StartStage()
        {
            if (stageActive || !spawn) return;
            stageActive = true;
            MoveToSpawn();
        }

        public bool TryLock(PressurePlate plate, Rigidbody2D player)
        {
            if (!stageActive || !body || !player || !plate || LockedPlate || !body.simulated) return false;
            LockedPlate = plate;
            playerBody = player;
            resetPending = false;
            var position = body.position;
            position.x += plate.transform.position.x - body.worldCenterOfMass.x;
            SetPosition(position, plate.transform);
            ApplyLock();
            RememberPosition();
            return true;
        }

        private void ApplyLock()
        {
            body.bodyType = RigidbodyType2D.Kinematic;
            body.velocity = Vector2.zero;
            body.angularVelocity = 0f;
            if (!playerBody) return;
            IgnorePlayerCollision();
            SortBehindPlayer();
        }

        private void IgnorePlayerCollision()
        {
            var statueColliders = body.GetComponentsInChildren<Collider2D>();
            for (int i = 0; i < statueColliders.Length; i++)
            {
                var playerColliders = playerBody.GetComponentsInChildren<Collider2D>();
                for (int j = 0; j < playerColliders.Length; j++)
                {
                    if (!statueColliders[i].isTrigger && !playerColliders[j].isTrigger)
                        Physics2D.IgnoreCollision(statueColliders[i], playerColliders[j]);
                }
            }
        }

        private void SortBehindPlayer()
        {
            var statueRenderers = body.GetComponentsInChildren<SpriteRenderer>();
            for (int i = 0; i < statueRenderers.Length; i++)
            {
                var renderer = statueRenderers[i];
                var playerRenderers = playerBody.GetComponentsInChildren<SpriteRenderer>();
                for (int j = 0; j < playerRenderers.Length; j++)
                {
                    var visual = playerRenderers[j];
                    if (renderer.sortingLayerID == visual.sortingLayerID)
                        renderer.sortingOrder = Mathf.Min(renderer.sortingOrder, visual.sortingOrder - 1);
                }
            }
        }

        public bool CanPush(Vector2 position, float axis, float playerSize)
        {
            if (LockedPlate || !body || !body.gameObject.activeInHierarchy || !body.simulated || Mathf.Abs(axis) < .1f) return false;
            var difference = body.position - position;
            return Mathf.Abs(difference.x) < 1.09f + .26f * playerSize && Mathf.Abs(difference.y) < .64f + .56f * playerSize && Mathf.Sign(difference.x) == Mathf.Sign(axis);
        }

        private void FixedUpdate()
        {
            if (!LockedPlate && body && body.gameObject.activeInHierarchy && body.simulated)
                body.velocity = new Vector2(Mathf.MoveTowards(body.velocity.x,0,.27f),body.velocity.y);
        }

        private void LateUpdate()
        {
            if (!stageActive) return;
            if (!LockedPlate)
            {
                if (!Input.GetKey(KeyCode.R)) held = 0;
                else if (held < holdDuration && (held += Time.deltaTime) >= holdDuration) resetPending = true;
                if (resetPending && (!cameraFollow || !cameraFollow.Shows(home)))
                {
                    MoveToSpawn();
                    resetPending = false;
                }
            }

            if (!body || body.position.y < BelowWorld)
            {
                if (positionRoom && (!cameraFollow || !cameraFollow.Shows(positionRoom)))
                    RecoverPosition();
                return;
            }

            RememberPosition();
        }

        private void RememberPosition()
        {
            if (!stageActive || !loop || !body || body.position.y < BelowWorld) return;
            var room = loop.RoomAt(body.position.x);
            if (!room) return;
            positionRoom = room;
            roomOffset.x = body.position.x - room.Room.position.x;
            if (LockedPlate)
                roomOffset.y = body.position.y - room.Room.position.y;
            else if (body.position.y >= spawn.position.y - .1f)
                roomOffset.y = body.position.y - room.Room.position.y;
            if (!LockedPlate && body.transform.parent != room.Room)
                body.transform.SetParent(room.Room, true);
        }

        private void MoveWithRoom(Transform room)
        {
            if (!positionRoom || positionRoom.Room != room || !body) return;
            var position = body.position;
            position.x = room.position.x + roomOffset.x;
            SetPosition(position, GetStatueParent(room));
        }

        private void MoveToSpawn()
        {
            positionRoom = home;
            Transform room = null;
            if (home) room = home.Room;
            Vector3 roomPosition = Vector3.zero;
            if (room) roomPosition = room.position;
            roomOffset = spawn.position - roomPosition;
            PlaceBody(spawn.position, room);
        }

        private void RecoverPosition()
        {
            var room = positionRoom.Room;
            PlaceBody((Vector2)room.position + roomOffset, GetStatueParent(room));
            if (LockedPlate && body) ApplyLock();
        }

        private Transform GetStatueParent(Transform room)
        {
            if (LockedPlate) return LockedPlate.transform;
            return room;
        }

        private void PlaceBody(Vector2 position, Transform parent)
        {
            if (!body && replacement) body = Instantiate(replacement);
            if (!body) return;
            SetPosition(position, parent);
            body.rotation = 0f;
            body.velocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.gameObject.SetActive(true);
            body.simulated = true;
        }

        private void SetPosition(Vector2 position, Transform parent)
        {
            if (body.transform.parent != parent) body.transform.SetParent(parent, true);
            var worldPosition = body.transform.position;
            body.transform.position = new Vector3(position.x, position.y, worldPosition.z);
            body.position = position;
        }
    }
}
