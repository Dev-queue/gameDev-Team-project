using System.Collections.Generic; //*needed for List
using UnityEngine;

namespace Levels.Level2
{
    //*this script is on all streetlamps in the night
    // A streetlamp. When it's on, its light is a safe zone: the Shadow can't go in.
    public class Level2Streetlamp : MonoBehaviour
    {
        //* a list of every lamp in the scene, so the Shadow can ask "is this spot lit? therefore it checks this list"
        public static List<Level2Streetlamp> All = new List<Level2Streetlamp>(); //*static cause its shared between all lamps

        public bool works = true;   //*inspector checkbox, that if unticked then its a dark place in the street
        public bool flickers;   //*check box in the inspector
        public float lightRadius = 1.8f;   // *half the width of the safe zone, so the safe zone is 3.6, this how much it streches
        public SpriteRenderer lampSprite; //*the spriterenderer that draws the pic on scene
        public Sprite onSprite; //*img itself of the lamp light on
        public Sprite offSprite;//*img itself of the lamp light off
        public GameObject lightVisual;     //* the glow + light cone those are two seperate sprites on top of the lamp sprite

        [HideInInspector] public bool isOn; //*public so that other scripts would be able to see it but hidden in inspector
        bool powered; //*flag of is lamp switched or not
        float flickerTimer; //*timer for the flickering lamps

        // add / remove this lamp from the list
        void OnEnable() { All.Add(this); } //*called when night starts to add the lamp to the 'All' List
        void OnDisable() { All.Remove(this); } //*when night ends, remove it from the list

        public void SetOn(bool on) //*its public so the levelmanager can call it
        {
            powered = on && works; //*the manager decides the on and the works is from inspector
            flickerTimer = Random.Range(0f, 2f);   // *using random so that not all flickering lamps would flicker at same time
            ShowLight(powered); //*defined down
        }

        void ShowLight(bool lit) //*got its lit value from above
        {
            isOn = lit;  //*hold the value of the lit in the isOn att
            if (lit) lampSprite.sprite = onSprite; //*swap pics (if light make it dark if dark make it light)
            else lampSprite.sprite = offSprite; // * cont. 



            lightVisual.SetActive(lit); //*this will show or hide the light glow and cone imgs
        }

        void Update()
        {
            if (!powered || !flickers) return; //*i want only the powered flickring lamps to continue

            // every 6.5 seconds: 3.8s on, 1s flickering, 1.7s dark
            flickerTimer += Time.deltaTime; //*flickering timer count up
            float t = flickerTimer % 6.5f; //* the % makes a loop
            bool lit;
            if (t < 3.8f) lit = true; //*for the first 3.8f secs its on
            else if (t < 4.8f) lit = Random.value > 0.45f; //*from 3.8 to 4.8   flicker(thorugh the radom number and then a conditon on this random umber so like the lit is on and off and in the update func it runs so many times per second therefore we see this flickery effect)
            else lit = false; //*from 4.8 to 6.5 u stay dark therefore shadow can get in

            if (lit != isOn) ShowLight(lit); //*double check
//             *lit = what the lamp should be now (just decided)
//             *isOn = what the lamp is showing right now
//            *"Only change the lamp if what it should be is different from what it's showing."
        }


//*those below function are used by the shadow (therefore they are public)
        //*before the shadow attack mira it asks is this spot lit?

        // is x inside this lamp's light?
        //*called below
        public bool Contains(float x) //*gets the x axis value
        {
            return isOn && Mathf.Abs(x - transform.position.x) <= lightRadius; //* using the abs and the <= to check if its inside ht elight radius or not and using the is on to see is it even lighting or not
        }




        // is x inside ANY lamp's light?
        //*Static because it belongs to all lamps not a specifc lamp
        public static bool AnyContains(float x) //*x is a spot to check if its inside light or not
        {
            for (int i = 0; i < All.Count; i++) //*goind thorught the lsit of lamps
            {
                if (All[i].Contains(x)) return true; //*asking each lamp is this x in your light? (using the above func)
            }
            return false; //*we will reach here only if no lamp said yes its in my light area
        }
    }
}
