using UnityEngine;
using static Levels.Level3.SchoolSceneSetup;

namespace Levels.Level3
{
    // The things Mira finds (GDD Level 3 key items and tools) and the music box puzzle:
    // the broken music box, its key above the pond, two heavy sparkly objects for the
    // seesaw, the mechanism under the seesaw, the wooden stand, the heartgun, one heart
    // bullet (the second is in the school) and the pocket watch.
    public static partial class PlaygroundSceneSetup
    {
        const string MusicBox = "Assets/Levels/Level_03/MusicBox/";

        static void BuildPickupsAndPuzzle(Transform pickups, Transform equipment, Transform triggers, PlaygroundStory story)
        {
            Pickup(pickups, "Music Box Key", PlaygroundPickup.Kind.MusicBoxKey, MusicBox + "WindingKey.png", 0.9f, KeyLedgeX, KeyLedgeTop + 0.55f);
            Pickup(pickups, "Broken Music Box", PlaygroundPickup.Kind.BrokenMusicBox, MusicBox + "MusicBox.png", 1f, 20f, Floor + 0.55f);
            Pickup(pickups, "Heavy Sparkly Object", PlaygroundPickup.Kind.HeavyObject, PE + "Interactables/13_heavy_collectible.png", 0.75f, 23.5f, Floor + 0.5f);
            Pickup(pickups, "Heavy Sparkly Object (2)", PlaygroundPickup.Kind.HeavyObject, PE + "Interactables/13_heavy_collectible.png", 0.75f, 32.6f, SeesawLedgeTop + 0.5f);
            Pickup(pickups, "Toy Heartgun", PlaygroundPickup.Kind.Heartgun, PE + "Interactables/01_Toy_Heartgun.png", 0.85f, 43f, Floor + 0.55f);
            Pickup(pickups, "Heart Bullet", PlaygroundPickup.Kind.HeartBullet, PE + "Interactables/02_Heart_Bullet.png", 0.45f, 54f, BulletLedgeTop + 0.5f);
            Pickup(pickups, "Pocket Watch", PlaygroundPickup.Kind.PocketWatch, PE + "Interactables/03_Pocket_Watch.png", 0.55f, 64.5f, Floor + 0.5f);

            // The seesaw: the left side is down, the raised right side needs two heavy objects.
            const float seesawX = 37.5f;
            SpriteRenderer stand = Place(equipment, "Seesaw Base", PE + "Equipment/23_Seesaw_Base.png", 2.4f, new Vector2(seesawX, Floor - 0.05f), Bottom, "Props", 1);
            Dim(stand, 0.8f);
            CleanMatte(stand);
            var pivot = new GameObject("Seesaw Plank Pivot").transform;
            pivot.SetParent(equipment, false);
            pivot.position = new Vector3(seesawX, stand.bounds.max.y - 0.25f, 0f);
            SpriteRenderer plank = Place(pivot, "Seesaw Plank", PE + "Equipment/24_Seesaw_Plank.png", 5.2f, new Vector2(seesawX, pivot.position.y), Center, "Props", 2);
            Dim(plank, 0.8f);
            CleanMatte(plank);
            story.placedWeights = new GameObject[2];
            for (int i = 0; i < 2; i++)
            {
                SpriteRenderer weight = Place(pivot, "Placed Weight " + (i + 1), PE + "Interactables/13_heavy_collectible.png", 0.6f,
                    new Vector2(seesawX + 1.7f + i * 0.55f, plank.bounds.center.y + 0.15f), Bottom, "Props", 3);
                story.placedWeights[i] = weight.gameObject;
                weight.gameObject.SetActive(false);
            }
            pivot.localRotation = Quaternion.Euler(0f, 0f, 14f);
            story.seesawPlank = pivot;
            GameObject mechanism = Pickup(pickups, "Music Box Mechanism", PlaygroundPickup.Kind.Mechanism, MusicBox + "Clockwork.png", 0.8f, seesawX + 1.6f, Floor + 0.45f);
            mechanism.SetActive(false);
            story.mechanism = mechanism;
            Spot(triggers, "Seesaw", PlaygroundSpot.Kind.Seesaw, "Seesaw", seesawX, 5f);

            // The wooden stand where the repaired music box is played.
            const float standX = 60.5f;
            SpriteRenderer wood = Place(equipment, "Music Box Stand", MusicBox + "WoodenStand.png", 1.5f, new Vector2(standX, Floor - 0.05f), Bottom, "Props", 2);
            Dim(wood, 0.85f);
            SpriteRenderer box = Place(equipment, "Repaired Music Box", MusicBox + "MusicBox.png", 0.95f, new Vector2(standX, wood.bounds.max.y - 0.05f), Bottom, "Props", 3);
            box.gameObject.SetActive(false);
            story.repairedBox = box.gameObject;
            Spot(triggers, "Music Box Stand", PlaygroundSpot.Kind.Stand, "Music box stand", standX, 3f);
        }

        // Lab 7 pickup: a triggered collider, a sparkle so it can be seen in the dark.
        static GameObject Pickup(Transform parent, string name, PlaygroundPickup.Kind kind, string art, float width, float x, float y)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = new Vector3(x, y, 0f);
            SpriteRenderer sr = Place(obj.transform, name + " Art", art, width, new Vector2(x, y), Center, "Props", 8);
            SpriteRenderer glow = new GameObject("Sparkle").AddComponent<SpriteRenderer>();
            glow.transform.SetParent(obj.transform, false);
            glow.sprite = Asset<Sprite>(GeneratedArt + "Glow.png");
            float size = Mathf.Max(sr.bounds.size.x, sr.bounds.size.y) * 2.2f;
            glow.transform.localScale = Vector3.one * size / glow.sprite.bounds.size.x;
            glow.color = new Color(1f, 0.9f, 0.6f, 0.5f);
            glow.sortingLayerName = "Props";
            glow.sortingOrder = 7;
            var box = obj.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(Mathf.Max(0.8f, sr.bounds.size.x), Mathf.Max(0.8f, sr.bounds.size.y));
            var pickup = obj.AddComponent<PlaygroundPickup>();
            pickup.kind = kind;
            pickup.sparkle = glow;
            return obj;
        }
    }
}
