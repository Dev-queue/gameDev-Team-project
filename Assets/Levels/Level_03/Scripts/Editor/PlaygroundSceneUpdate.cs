using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using static Levels.Level3.SchoolSceneSetup;

namespace Levels.Level3
{
    // The school entrance (the code in blood, the locked doors and their code lock) and the
    // playground's screen UI: the caption line, the fade to black, and the code lock panel.
    public static partial class PlaygroundSceneSetup
    {
        const float DoorX = 94f;

        static void BuildSchoolEntrance(Transform parent, Transform triggers, PlaygroundStory story)
        {
            SpriteRenderer facade = Place(parent, "School Facade", PE + "School Entrance/01_school_exterior_facade.png", 17.5f, new Vector2(DoorX, Floor + 1.8f), Bottom, "Background", 5);
            Dim(facade, 0.7f);
            story.doors = Place(parent, "School Doors", PE + "School Entrance/02_school_entrance_double_door.png", 2.9f, new Vector2(DoorX, Floor + 1.4f), Bottom, "Scenery", 2);
            Dim(story.doors, 0.85f);
            story.openDoor = Asset<Sprite>(LevelArt + "School/Doors/11_school_door_open.png");
            SpriteRenderer panel = Place(parent, "Code Lock Panel", PE + "Interactables/05_Code_Lock_Panel.png", 0.75f, new Vector2(DoorX + 2f, Floor + 3.2f), Center, "Scenery", 3);
            Dim(panel, 0.9f);
            // The facade art has its own lanterns; these markers give them a flickering glow.
            Lantern(parent, DoorX - 1.9f);
            Lantern(parent, DoorX + 2.1f);

            // Until the code is entered the doors are a wall.
            var locked = new GameObject("Locked Doors");
            locked.transform.SetParent(parent, false);
            locked.transform.position = new Vector3(DoorX + 0.6f, -3f, 0f);
            var lockedBox = locked.AddComponent<BoxCollider2D>();
            lockedBox.size = new Vector2(0.4f, 14f);
            story.lockedDoor = lockedBox;

            // GDD: the numbers of the code are written in blood near the school entrance.
            SpriteRenderer blood = Place(parent, "Code Written In Blood", PE + "Interactables/04_Blood_Code_Clue_19-09-2016.png", 2.8f, new Vector2(84f, -3.4f), Center, "Scenery", 4);
            Dim(blood, 0.9f);
            Spot(triggers, "Code In Blood", PlaygroundSpot.Kind.Clue, "", 84f, 3f);

            Spot(triggers, "School Code Lock", PlaygroundSpot.Kind.Lock, "Code lock", DoorX - 0.6f, 4f);
            Spot(triggers, "School Doors (way in)", PlaygroundSpot.Kind.SchoolDoor, "", DoorX - 0.2f, 1.2f);
        }

        static void Lantern(Transform parent, float x)
        {
            var marker = new GameObject("Wall Lantern");
            marker.transform.SetParent(parent, false);
            marker.transform.position = new Vector3(x, -2.7f, 0f);
        }

        static void BuildScreen(PlaygroundStory story)
        {
            Canvas canvas = NewCanvas("Playground Canvas", 70, true);
            canvas.transform.SetParent(story.transform, false);
            Sprite parchment = Asset<Sprite>("Assets/Shared/UI/Gaming System/Distorted-Hint/Sprites/Hint-Box.png");

            // The caption line at the top of the screen (Lab 8: UI text that scripts update).
            RectTransform captionRect = UIRect("Caption", canvas.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1100f, 90f), new Vector2(0.5f, 1f)); // below the HUD icon row
            var captionBack = captionRect.gameObject.AddComponent<Image>();
            captionBack.color = new Color(0.02f, 0.02f, 0.05f, 0.72f);
            captionBack.raycastTarget = false;
            story.caption = Label("Text", captionRect, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 28, TextAnchor.MiddleCenter, new Color(0.93f, 0.9f, 0.84f));
            story.caption.rectTransform.offsetMin = new Vector2(24f, 8f);
            story.caption.rectTransform.offsetMax = new Vector2(-24f, -8f);
            story.captionBox = captionRect.gameObject;

            // The code lock panel (Lab 9: a panel with text and buttons, hidden at the start).
            var codeLock = canvas.gameObject.AddComponent<CodeLock>();
            codeLock.story = story;
            RectTransform lockPanel = UIRect("Code Lock", canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 420f));
            var back = lockPanel.gameObject.AddComponent<Image>();
            back.sprite = parchment;
            Text title = Label("Title", lockPanel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(620f, 50f), 34, TextAnchor.MiddleCenter, new Color(0.45f, 0.1f, 0.07f));
            title.text = "The School Doors Are Locked";
            title.fontStyle = FontStyle.Bold;
            codeLock.message = Label("Message", lockPanel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -125f), new Vector2(620f, 44f), 26, TextAnchor.MiddleCenter, new Color(0.2f, 0.13f, 0.09f));

            RectTransform field = UIRect("Code Field", lockPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 5f), new Vector2(420f, 70f));
            var fieldBack = field.gameObject.AddComponent<Image>();
            fieldBack.color = new Color(0.1f, 0.06f, 0.05f, 0.85f);
            Text typed = Label("Text", field, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 38, TextAnchor.MiddleCenter, new Color(0.95f, 0.88f, 0.75f));
            typed.supportRichText = false;
            Text hint = Label("Placeholder", field, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 34, TextAnchor.MiddleCenter, new Color(0.7f, 0.62f, 0.55f, 0.5f));
            hint.text = "DD/MM/YYYY";
            hint.fontStyle = FontStyle.Italic;
            var input = field.gameObject.AddComponent<InputField>();
            input.targetGraphic = fieldBack;
            input.textComponent = typed;
            input.placeholder = hint;
            input.characterLimit = 10;
            codeLock.codeInput = input;

            Button unlock = UIButton("Unlock", lockPanel, new Vector2(-120f, -110f));
            Button close = UIButton("Back", lockPanel, new Vector2(120f, -110f));
            UnityEventTools.AddPersistentListener(unlock.onClick, codeLock.Submit);
            UnityEventTools.AddPersistentListener(close.onClick, codeLock.Close);
            codeLock.panel = lockPanel.gameObject;
            codeLock.sound = story.gameObject.GetComponent<AudioSource>();
            codeLock.wrong = Asset<AudioClip>(SharedSounds + "click-error.wav");
            story.codeLock = codeLock;
            lockPanel.gameObject.SetActive(false);

            // Fade to black when Mira goes into the school (drawn above everything else).
            story.fade = Fill("Fade", canvas.transform, new Color(0f, 0f, 0f, 0f));
        }

        static Button UIButton(string name, Transform parent, Vector2 position)
        {
            RectTransform rect = UIRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(200f, 60f));
            var image = rect.gameObject.AddComponent<Image>();
            image.color = new Color(0.25f, 0.1f, 0.07f, 0.85f);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            Label("Label", rect, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 28, TextAnchor.MiddleCenter, new Color(0.95f, 0.9f, 0.82f)).text = name;
            return button;
        }
    }
}
