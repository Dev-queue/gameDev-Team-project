using UnityEngine;
using static Levels.Level3.SchoolSceneSetup;

namespace Levels.Level3
{
    // The playground route: the ground, the checkpoints, the swings and the hazards
    // (GDD obstacles: lake, moving swing, mud puddles, falling branches, wires, pens).
    public static partial class PlaygroundSceneSetup
    {
        static void BuildGround(Transform parent)
        {
            // The dirt path is painted in the backgrounds, so the ground itself is invisible.
            Solid(parent, "Ground", LeftEdge, RightEdge, Floor, 1f);
            Wall(parent, "Left Wall", LeftEdge + 0.3f);
            Wall(parent, "Right Wall", RightEdge - 0.3f);
            GameObject net = Trigger(parent, "Safety Net (under the world)", (LeftEdge + RightEdge) / 2f, -13f, RightEdge - LeftEdge + 10f, 2f);
            net.AddComponent<PlaygroundRespawnZone>();
        }

        static void BuildCheckpoints(Transform parent, PlaygroundStory story, params float[] xs)
        {
            for (int i = 0; i < xs.Length; i++)
            {
                GameObject point = Trigger(parent, "Checkpoint " + i, xs[i], Floor + 1.3f, 1f, 6f);
                point.AddComponent<Checkpoint>();
                if (i == 0) story.CurrentCheckpoint = point;
            }
        }

        static void BuildSwings(Transform equipment, Transform triggers, PlaygroundStory story)
        {
            SpriteRenderer frame = Place(equipment, "Swing Frame", PE + "Equipment/20_Swing_Frame.png", 6.5f, new Vector2(-11f, Floor + 0.35f), Bottom, "Props", 1);
            Dim(frame, 0.8f);
            CleanMatte(frame);
            float bar = frame.bounds.max.y - 0.3f;
            const string message = "The moving swing hit Mira.";
            story.leftSwing = Swing(equipment, "Left Swing", PE + "Equipment/21_Left_Swing_Seat.png", frame.bounds.center.x - 1.1f, bar, message, 52f, 2.3f);
            story.rightSwing = Swing(equipment, "Right Swing", PE + "Equipment/22_Right_Swing_Seat.png", frame.bounds.center.x + 1.1f, bar, message, 40f, 2.3f);
            Spot(triggers, "Swings and Laughter", PlaygroundSpot.Kind.Swings, "", -17f, 1f);
        }

        static PlaygroundObstacle Swing(Transform parent, string name, string art, float x, float bar, string message, float angle, float speed)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.position = new Vector3(x, bar, 0f);
            SpriteRenderer seat = Place(pivot, name + " Seat", art, 1.25f, new Vector2(x, bar), Top, "Props", 2);
            Dim(seat, 0.8f);
            CleanMatte(seat);
            var hit = new GameObject(name + " Hit");
            hit.transform.SetParent(pivot, false);
            hit.transform.position = new Vector3(x, seat.bounds.min.y + 0.35f, 0f);
            var box = hit.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1.1f, 0.7f);
            hit.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            var swing = hit.AddComponent<PlaygroundObstacle>();
            swing.kind = PlaygroundObstacle.Kind.Swing;
            swing.pivot = pivot;
            swing.swingAngle = angle;
            swing.swingSpeed = speed;
            swing.message = message;
            return swing;
        }

        const float StoneX = 12.1f, KeyLedgeX = 15.8f;
        // Where the ledge tops end up; the pickups on them are placed from these.
        static float KeyLedgeTop, SeesawLedgeTop, BulletLedgeTop;

        static void BuildHazards(Transform hazards, Transform triggers, PlaygroundStory story)
        {
            Branch(hazards, triggers, -8f, -4.5f);
            Mud(hazards, "Small Mud Puddle", PE + "Hazards/12_Small_Mud_Puddle.png", 1.8f, 2.4f);

            // The pond (water from x 9.7 to 15.3). Mira crosses it like stairs:
            // bank -> stepping stone -> the broken ledge with the key -> the far bank.
            // Her jump rises about 2 units, so each step is at most 1.3 higher than the last,
            // and the ledge (2.4 above the floor) can't be reached from the ground.
            SpriteRenderer pond = Place(hazards, "Pond", PE + "Hazards/10_Lake_Pond.png", 7.4f, new Vector2(12.5f, Floor - 0.15f), Center, "Ground", 2);
            Dim(pond, 0.85f);
            GameObject water = Trigger(hazards, "Pond Water", 12.5f, Floor - 0.25f, 5.6f, 0.9f);
            water.AddComponent<DeadlyDrop>().message = "Mira fell into the cold pond.";
            Ledge(hazards, "Stepping Stone", PE + "Ground/08_Broken_Ground_Platform_Left.png", StoneX, Floor + 1.1f, 1.75f);
            KeyLedgeTop = Ledge(hazards, "Broken Ledge", PE + "Ground/09_Broken_Ground_Platform_Right.png", KeyLedgeX, Floor + 2.4f, 2f);

            Mud(hazards, "Large Mud Puddle", PE + "Hazards/11_Large_Mud_Puddle.png", 29.5f, 3.4f);
            // Broken pieces of ground lying on the path: Mira jumps up onto them.
            SeesawLedgeTop = Ledge(hazards, "Seesaw Ledge", PE + "Ground/08_Broken_Ground_Platform_Left.png", 32.6f, 0f, 2.4f, true);

            // Hazards Mira jumps over. Her running jump clears about 4 units at 0.5-0.7 high,
            // so a hazard can be at most about 1.4 wide to leave a fair moment to jump.
            SpriteRenderer wires = Place(hazards, "Electrical Wires", PE + "Hazards/25_Electrical_Wires.png", 1.8f, new Vector2(48.5f, Floor - 0.05f), Bottom, "Props", 3);
            Dim(wires, 0.85f);
            Contact(hazards, "Electrical Wires Contact", wires.bounds, wires.bounds).message = "Mira touched the live wires.";
            BulletLedgeTop = Ledge(hazards, "Bullet Ledge", PE + "Ground/09_Broken_Ground_Platform_Right.png", 54f, 0f, 2.4f, true);

            Branch(hazards, triggers, 69f, 72.5f);
            SpriteRenderer pen1 = Place(hazards, "Harmful Pen", PE + "Hazards/26_Harmful_Pen.png", 0.6f, new Vector2(73.95f, Floor - 0.1f), Bottom, "Props", 3);
            SpriteRenderer pen2 = Place(hazards, "Harmful Pen (2)", PE + "Hazards/26_Harmful_Pen.png", 0.55f, new Vector2(74.5f, Floor - 0.1f), Bottom, "Props", 3);
            pen2.flipX = true;
            Dim(pen1, 0.85f);
            Dim(pen2, 0.85f);
            Contact(hazards, "Harmful Pens Contact", pen1.bounds, pen2.bounds).message = "Mira stepped on the sharp pens.";
        }

        // The DeadlyDrop zone over a hazard's art (from 'first' to 'last'): 80% of its width
        // and 75% of its height, standing on the floor, so it matches what the player sees.
        static DeadlyDrop Contact(Transform parent, string name, Bounds first, Bounds last)
        {
            float left = first.min.x, right = last.max.x;
            float height = Mathf.Max(first.max.y, last.max.y) - Floor;
            float width = (right - left) * 0.8f;
            return Trigger(parent, name, (left + right) / 2f, Floor + height * 0.375f, width, height * 0.75f).AddComponent<DeadlyDrop>();
        }

        // The equipment art has a white matte inside its holes; this material hides it.
        static void CleanMatte(SpriteRenderer sr)
        {
            sr.sharedMaterial = Asset<Material>(PE + "Equipment/EquipmentMatteCleanup.mat");
        }

        static void Wall(Transform parent, string name, float x)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = new Vector3(x, -3f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.4f, 14f);
        }

        // A broken piece of ground Mira can stand on (Lab 2 "Main Platform"): the art with a
        // BoxCollider2D of the same size on the Ground layer, so the whole brick is solid.
        // The art's grass line is 12% below its top edge; that line is where Mira stands.
        // onGround: the brick lies on the floor (top is ignored). Returns the brick's top.
        static float Ledge(Transform parent, string name, string art, float x, float top, float width, bool onGround = false)
        {
            SpriteRenderer sr = Place(parent, name, art, width, new Vector2(x, top), Top, "Props", 4);
            Dim(sr, 0.85f);
            Bounds b = sr.bounds;
            float grass = b.size.y * 0.12f;
            float artTop = onGround ? Floor - 0.1f + b.size.y : top + grass;
            sr.transform.position += new Vector3(x - b.center.x, artTop - b.max.y, 0f);
            b = sr.bounds;
            top = b.max.y - grass;
            float bottom = onGround ? Floor : b.min.y + b.size.y * 0.25f;
            Solid(parent, name + " Collider", b.min.x + b.size.x * 0.04f, b.max.x - b.size.x * 0.04f, top, top - bottom);
            return top;
        }

        static void Mud(Transform parent, string name, string art, float x, float width)
        {
            SpriteRenderer sr = Place(parent, name, art, width, new Vector2(x, Floor - 0.05f), Center, "Ground", 1);
            Dim(sr, 0.8f);
            Trigger(parent, name + " Contact", x, Floor + 0.2f, width * 0.8f, 0.6f).AddComponent<MudPuddle>();
        }

        // A branch up in the tree. When Mira walks under it, it shakes and falls.
        static void Branch(Transform hazards, Transform triggers, float dropX, float x)
        {
            SpriteRenderer art = Place(hazards, "Falling Branch", PE + "Hazards/11_large_fallen_branch.png", 2.4f, new Vector2(x, 1.3f), Center, "Props", 5);
            Dim(art, 0.8f);
            var body = art.gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 3f;
            var box = art.gameObject.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(box.size.x * 0.8f, box.size.y * 0.6f);
            var branch = art.gameObject.AddComponent<PlaygroundObstacle>();
            branch.kind = PlaygroundObstacle.Kind.FallingBranch;
            branch.branchBody = body;
            branch.groundY = Floor + (art.bounds.center.y - art.bounds.min.y) - 0.1f;
            branch.message = "A falling branch hit Mira.";
            branch.crack = art.gameObject.AddComponent<AudioSource>();
            branch.crack.playOnAwake = false;
            branch.crack.clip = Asset<AudioClip>(LevelAudio + "swing-moving-horror-sfx.wav");
            branch.crack.volume = 0.35f;
            Spot(triggers, "Branch Drop", PlaygroundSpot.Kind.BranchDrop, "", dropX, 1f).branch = branch;
        }
    }
}
