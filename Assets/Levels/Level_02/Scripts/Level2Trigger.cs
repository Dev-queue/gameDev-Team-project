using UnityEngine;

namespace Levels.Level2
{
    // *One script for every trigger in the level(checkpoint, airplane,bracelet, nightstart, memory parts, fallzone...etc all in enums). Pick what it is with "Kind" in the Inspector.
    public class Level2Trigger : MonoBehaviour
    {
        //*enum holding all things that has trigger
        public enum Kind { Checkpoint, FallZone, Bracelet, PaperAirplane, NightStart, DrawingPiece, MemoryFragment, ToyHeartgun, PocketWatch }
        public Kind kind; //*kind type shows as a drop down in the inspector
        [TextArea] public string message;   // *text shown when Mira touches something, so depeding on what it touches we will show a specific message
        
        //*priv atts
        Vector3 startPos; //*x y z where the obj position started
        bool used; //*flag
        float glintTimer; //*used as a count down

//*awake runs before all starts but generally they are used interchangeblly
        void Awake()
        {
            startPos = transform.position; //*hold the start 
        }

        //* for things Mira can pick up (they float and sparkle)
        //*just answers with (true or false)
        bool IsPickup()
        {
            return kind != Kind.Checkpoint && kind != Kind.FallZone && kind != Kind.NightStart; //*if the selected kind in the inspector is non of those therefore its an item can be picked up
        }

        void Update()
        {
            if (!IsPickup()) return; //* if its not a pickup there for its a kind thats invibile in game(ex checkpoint...etc) so there is no effects and stuff

        //*now we want a pickable items like memory fragment,bracelet, airplane...
        //*to give effect of moving like slowly at place and also make a sparkling colors 
            // *Moving up and down
            float bob = Mathf.Sin(Time.time * 2.5f + startPos.x) * 0.12f; //*calculation using the sin so it gaves like values up and down giving a slow up and down move effeect
            transform.position = startPos + new Vector3(0f, bob, 0f); //actually move the thing



            //*sparkles
            // a little sparkle every second or so
            glintTimer -= Time.deltaTime; //*it tracks how much time til the next sparkle
            if (glintTimer <= 0f)
            {
                glintTimer = Random.Range(0.6f, 1.4f);
                Color color = new Color(1f, 0.9f, 0.6f); //*sparkles color hex
                if (kind == Kind.MemoryFragment) color = new Color(1f, 0.7f, 0.8f); //*if its a memory fragment then we will use another sparkle color
                Vector3 offset = Random.insideUnitCircle * 0.3f; //*offest a bit so that the sparkle is a bit far from the item
                Level2FX.Instance.Sparkle(transform.position + offset, color, 3); //*a function in the level2fx script that makes three saprkles of a givencolor
                //*the sparkle() take the postion to make spakle at, the color and the number
            }
        }

        void OnTriggerEnter2D(Collider2D other) //*since everything that has this script has a triggered box collider 2d
        {
            Level2PlayerMovement player = other.GetComponent<Level2PlayerMovement>(); //*if the thing that triggered me is mira hold her in var
            if (player == null) return;   //*if not, then return


            Level2Manager manager = Level2Manager.Instance; //*just a shorter name for the level2 manager we will use only manager
            Level2AudioManager sound = Level2AudioManager.Instance; //*shorter name for level2audio manager we will use sound

            if (kind == Kind.Checkpoint) //*if kind is  a check point
            {
                player.SetCheckpoint(transform.position); //*use a fucntino in mira that will tell her that this is her spawn point
                if (!used) //*if mira didnt already been through it
                {
                    sound.PlaySFX(sound.checkpoint, 0.8f); //*play sound (0.8f is the volume)
                    manager.ShowMessage(message, 2.5f); //*show message (2.5 seconds)
                }
                used = true; //*mark checkpoint as used
            }



            else if (kind == Kind.FallZone)
            {
                manager.PlayerHurt("Mira fell..."); //*player hurt is the function from the levelmanager so it calls it and sends a msg to it and it will handle hearts
            }



            else if (kind == Kind.Bracelet) //*if its braclet thats sleected in kind
            {
                player.Heal(1); //*call function that will add up a heart to mira
                sound.PlaySFX(sound.pickup);//*sound
                manager.ShowMessage(message, 3f); //*msg
                manager.Collected(this); //*telling the levelmanager i collected this so liek handle the hidiing and bringing back of it
                //*cause actually after collecting the bracelet or an airplane they will be brang back to scene after a small period
            }



            else if (kind == Kind.PaperAirplane)
            {
                player.StartBoost(5f); //*calling the func in mira to make her faster
                sound.PlaySFX(sound.pickup); //*sound
                manager.ShowMessage(message, 2.5f); //*messgae
                manager.Collected(this);//*telling the levelmanager i collected this so liek handle the hidiing and bringing back of it
                //*cause actually after collecting the bracelet or an airplane they will be brang back to scene after a small period
            }


            else if (used) //*this is for hte below thnigs that can triggered once, so if they are alrready got triggered(used) it will get it out adn not conitnue again
            {
                return;   // everything below can only happen once therefore get out now
            }


            else if (kind == Kind.NightStart)
            {
                used = true; //*this is the flag that will get caught up in the else if before
                manager.StartNight(message); //*tellig hte level manager we reached the car at the end so that it plays the cutscne and switch to night
            }


            else if (kind == Kind.MemoryFragment)
            {
                used = true;
                manager.FragmentFound(this); //*tellng thelevel manager to add up one to the count of fragments 1
            }


            else if (kind == Kind.ToyHeartgun)
            {
                used = true;
                player.GetComponent<Level2Tools>().GiveGun(); //*get the tools script in mira and give her the gun
                manager.Claim(this, message, new Color(1f, 0.55f, 0.7f)); //*telling the manager to celebrate with making a sparkling effect and message 
            }

            //*same idea as the else if before
            else if (kind == Kind.PocketWatch)
            {
                used = true;
                player.GetComponent<Level2Tools>().GiveWatch(); 
                manager.Claim(this, message, new Color(1f, 0.82f, 0.4f));
            }


            else if (kind == Kind.DrawingPiece)
            {
                used = true;
                manager.LevelComplete(message); //*tell level manager i reached end of level
                gameObject.SetActive(false); //*the object that the script is on it right now
            }
        }

        // Used when the level restarts.
        //*reset everything (for a clean start afterwards)
        public void ResetTrigger()
        {
            used = false;
            transform.position = startPos;
            gameObject.SetActive(true);//*the object that the script is on it right now
        }
    }
}
