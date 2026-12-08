using System.Collections; //*we will use couroutine
using UnityEngine;

namespace Levels.Level2
{
    // the Shadow (Mira's fear). It follows Mira in the dark and sometimes dashes at her
    // it can't go into lamp light and can't be killed
    // the Toy Heartgun stuns it, the Pocket Watch slows it down
    // if a lamp blocks it for too long, it fades away and comes back in the dark behind Mira
    
    
    public class Level2Shadow : MonoBehaviour
    {
        public Level2PlayerMovement player;
        public float speed = 4f;
        public float touchDistance = 0.8f;   // *closer than 0.8, mira will get hurt
        public float appearBehind = 7f;      //* how far behind Mira it comes back
        public float giveUpAfter = 1.2f;     // *the time it will wait for and if mira stays liek there is a light between here and the shadow therefore shadow will give up and the um appear behin mira
        public float fadeTime = 0.45f; //*time of fadin in and out

        [Header("Lunge (a quick dash at Mira)")] //*this is just a header that appers in inspector, its for the sudden quick attack it does
        public float lungeRange = 3.2f;      // starts a lunge when Mira is this close
        public float lungeSpeed = 9f;
        public float lungeTime = 0.35f;      // how long the dash lasts
        public float telegraphTime = 0.45f;  // warning time before the dash (it turns red)
        public float lungeCooldown = 2.8f;   // wait time between dashes

        public SpriteRenderer body;
        public Animator anim;                // parameters: isReaching, isBlocked

        [HideInInspector] public float stunTimer;   // above 0 = stunned by the heart

        bool active; //*true at night
        bool fading; //is it fading out or in right now?
        float groundY;
        float alpha = 1f; //*1 is visible and 0 is unvisible
        float hurtCooldown;       // so it doesn't hurt Mira every single frame
        float stuckTimer;         // how long a lamp has been blocking it
        float warningTimer; //* when it turns red to warnnn
        float lungeTimer;
        float lungeCooldownTimer; //*time til it can dash again

        void Awake()
        {
            groundY = transform.position.y; //*just to hold the start height so it always stay on ground
        }

        // Called when the night starts.
        public void Activate()
        {
            active = true; //*night came
            gameObject.SetActive(true); //*appears
            stunTimer = 0f; //*initialize
            warningTimer = 0f;
            lungeTimer = 0f;
            StartCoroutine(Reform()); //*defined down
        }

        public void Deactivate() //*called at day
        {
            active = false;
            fading = false;
            StopAllCoroutines();
            gameObject.SetActive(false);
        }

        // *Used after Mira respawns. so the shadow would appear
        public void PlaceBehindPlayer()
        {
            StopAllCoroutines(); //*to stop any fades and stuff
            //*resetting things
            fading = false; 
            stunTimer = 0f;
            warningTimer = 0f;
            lungeTimer = 0f;
            lungeCooldownTimer = lungeCooldown;
            stuckTimer = 0f;
            alpha = 1f;
            transform.position = new Vector3(FindDarkSpot(), groundY, 0f); //*defined below
        }

        // Called by the heart shot to stun the shadow for some time
        public void Stun(float seconds)
        {
            stunTimer = seconds; //*amount of time it will stay stunned(passed by heart shot)
            //*no warnings or dashes needed
            warningTimer = 0f;
            lungeTimer = 0f;
            Level2FX.Instance.Sparkle(transform.position + Vector3.up, new Color(0.7f, 0.85f, 1f), 30); //*this will make the blue sparkles that appear when it gets shot
        }

        // Finds a dark place behind Mira (not inside any lamp light).
        //*called later. it returns x position
        float FindDarkSpot()
        {
            float miraX = player.transform.position.x; //*where mira is
            float x = miraX - appearBehind; //*appear a bit behinde her (7f at the begin)

            // if that spot is lit, first try a bit closer to Mira...getting closer to mira
            while (Level2Streetlamp.AnyContains(x) && miraX - x > 2.5f) x += 0.5f; //*calling the func at the street lamp that checks the lamps list
           


            // ...and if it is still lit, go further back
            for (int i = 0; i < 80; i++)
            {
                if (!Level2Streetlamp.AnyContains(x)) break; //*okay the line below make it goes back so once it finds a dark space so t breaks outta loop 
                x -= 0.5f; //*going back using the x axis
            }
            return x; //*return back the position x
        }

        // Fade out, move behind Mira, fade back in.
        IEnumerator Reform()
        {
            fading = true; //*when true there is no chasing cause i am fading now
            for (float t = 0f; t < fadeTime; t += Time.deltaTime) //*fading out (calcualtion)
            {
                alpha = 1f - t / fadeTime; //*this change in alpha makes the fade
                yield return null; //*means show this frame
            }

            transform.position = new Vector3(FindDarkSpot(), groundY, 0f); //*now its invisible so now find the dark spot and teleport to it
            Level2FX.Instance.Sparkle(transform.position + Vector3.up, new Color(0.35f, 0.3f, 0.45f), 14); //*for the effect that happens when it appears purple sparkles

            for (float t = 0f; t < fadeTime; t += Time.deltaTime) //*appear back fading in
            {
                alpha = t / fadeTime; //*when alpha is 1f then its fully visible
                yield return null;
            }
            alpha = 1f;//*when alpha is 1f then its fully visible
            stuckTimer = 0f;
            lungeCooldownTimer = lungeCooldown * 0.5f; //*wait before i can dash
            fading = false; //*i am not fading therefore i can chase
        }

        void Update()
        {
            if (!active) return; //*during day

            // the Pocket Watch makes this smaller therefore slow motioned
            float dt = Time.deltaTime * Level2Tools.EnemyTimeScale;

            float distance = player.transform.position.x - transform.position.x;   // *this calcualtion determines if mira on right or left (+ve or -ve)
            float dir = Mathf.Sign(distance); //*built in
            bool miraInLight = Level2Streetlamp.AnyContains(player.transform.position.x); //*is mira stading in light?? so i pass miras x
//*two bools are passed later to thte animation conditon
            bool reaching = false;
            bool blocked = false;
            Color color = Color.white; //*this holds liek the color on the pictur of the shsadow so white means nothing on it like just u see it normally

            if (stunTimer > 0f)
            {
                //  stunned: can't move, blinks blue 
                stunTimer -= Time.deltaTime; //* time it stays stunned
                blocked = true; //*to pass to animation
                color = new Color(0.7f, 0.85f, 1f); //*put a blue color
            }
            else if (!fading) //*means i am not stunned or fading
            {
                if (warningTimer > 0f) // *give a warning
                {
                    //  warning: stands still and turns red, then dashes 
                    warningTimer -= dt; //*count down
                    reaching = true; //*for animation
                    color = new Color(1f, 0.75f, 0.75f); //*red color
                    if (warningTimer <= 0f) lungeTimer = lungeTime; //*it ends then start the dash
                }
                else
                {
                    //  chasing 
                    float currentSpeed = speed; //*starting with normal speed

                    //*now we dashing
                    if (lungeTimer > 0f)
                    {
                        currentSpeed = lungeSpeed; //*sped up
                        lungeTimer -= dt; //*time
                        reaching = true; //*animation
                    }
                    lungeCooldownTimer -= dt; //*counting down til next dash is allowed

                    // is there lamp light right in front of it?
                    float nextX = transform.position.x + dir * (currentSpeed * dt + 0.6f); //*next go to point
                    if (Level2Streetlamp.AnyContains(nextX)) //*now check if it has a light
                    {
                        blocked = true; //*animation
                        lungeTimer = 0f;
                        stuckTimer += dt;
                        // stuck too long and Mira already went ahead -> come back behind her
                        if (stuckTimer > giveUpAfter && !miraInLight && Mathf.Abs(distance) > 4f) StartCoroutine(Reform()); //*its stuckk at a point liek light betweeen mira dn the shadow so it fases away and then appear behind it
                    }
                    else //*this means the spot ahead is not lit
                    {
                        stuckTimer = 0f; //*reset, i m free now
                        if (Mathf.Abs(distance) > 0.2f) transform.position += new Vector3(dir * currentSpeed * dt, 0f, 0f); //*walking towards mira

                        // close to Mira -> start the warning before a dash
                        bool closeEnough = Mathf.Abs(distance) < lungeRange && Mathf.Abs(distance) > 1f; //*this checks if mira is at  a good distance to dash her
                        if (lungeCooldownTimer <= 0f && closeEnough && !miraInLight) //*the wait since the last is over
                        {
                            warningTimer = telegraphTime; //*
                            lungeCooldownTimer = lungeCooldown; //*reset teh dash wait so it cant dash right away
                            Level2FX.Instance.Sparkle(transform.position + new Vector3(0f, 1.3f, 0f), Color.white, 6); //*its abotu to dash effect
                        }
                    }
                }

                // ---------- touching Mira = hurt ----------
                bool touching = Mathf.Abs(distance) < touchDistance && player.transform.position.y < groundY + 1.5f;
                if (touching && hurtCooldown <= 0f && !miraInLight)
                {
                    hurtCooldown = 1.1f;
                    Level2Manager.Instance.PlayerHurt("The Shadow caught Mira...");
                }
            }

            if (hurtCooldown > 0f)
            {
                hurtCooldown -= Time.deltaTime;
                reaching = true;
            }

            // ---------- picture + animation ----------
            body.flipX = distance > 0f;   // the drawing faces left, so flip it to face right
            body.color = new Color(color.r, color.g, color.b, alpha);
            anim.SetBool("isReaching", reaching);
            anim.SetBool("isBlocked", blocked && !reaching);
            anim.speed = Level2Tools.EnemyTimeScale;   // slow motion for the animation too if the pocket watch got pressd
        }
    }
}
