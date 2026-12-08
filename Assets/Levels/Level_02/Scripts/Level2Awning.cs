using System.Collections; //*needed for couroutine
using UnityEngine;

namespace Levels.Level2
{
    // Shop awning.
    // Bouncy: throws Mira up high.
    // Falling: shakes when Mira lands on it, then falls, and comes back after a few seconds.

//*IMP REMINEDER: i didnt use the bouncy material because part of how high is thet jump is the falling speed
//but we want it to be like a fixed jump

    public class Level2Awning : MonoBehaviour
    {
        //*4 variables that take their valeus form the inspector
        public bool bouncy = true; //* checked in inspector if it bouncy and left unchecked if its falling
        public float bounceForce = 17f;  //* how hard it bounces mira up
        public float fallDelay = 0.6f;    // shaking time before it falls
        public float resetAfter = 3f;     // seconds before it comes back

        Rigidbody2D rb; //* the awning rigid body
        Collider2D col; //*awning box collider
        Vector3 startPos; //*its the position it was at so it can come back to it (used in falling awning)
        bool falling; //*flag to check is the falling awning already fallen(so it would need ot fall again)

//*the awake functions get executed BEFORE ALL STARTS!!!!!!!!!!
//*but in fact, start would have also been used here and would work 
        void Awake()
        {
            //*holding components inside vars
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            startPos = transform.position;
        }

        //*gets called if something hits the awning
        void OnCollisionEnter2D(Collision2D collision)
        {

            Level2PlayerMovement player = collision.collider.GetComponent<Level2PlayerMovement>();//*this is used instead of the tag, just used toknow is the thing that hit me mira???
           //*BIG REASON why tag not used...so that no clashes happens between levels, so this is safer
            //*collsion holds the info of what hit me
            //*collider is the collider component of the thing that hit me
            //*get component is to access hte script of mira
            //*then we will hold in variable of class of miras movement 
            if (player == null) return; //* it means it is not mira that hi me

            // only when Mira lands on TOP (her feet are above the awning), not when she hits the side
            bool onTop = collision.collider.bounds.min.y >= col.bounds.max.y - 0.25f; //*checks the y axis of mira and that of top of awning
            if (!onTop) return; //*mira is not on top



            if (bouncy) //*if its a ouncy awning (box checked)
            {
                Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>(); //*thats the rigid body of mira
                playerRb.velocity = new Vector2(playerRb.velocity.x, bounceForce); //*vector of x and y, keep x as it is just change the y

                Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.bounce);//*do sound
                StartCoroutine(Squash()); //*function defined down
            }
            else if (!falling) //*this means itis a falling awning, so if ! falling means if its not already falling , start the falling 
            {
                StartCoroutine(Fall()); //*function defined down
            }
        }




        // *this gives the look of the trampoline to the awning
        //*so that when mira falls on the bouncy awning, the awnings looks a bit wider for just a very short momnet
        IEnumerator Squash()
        {
            Vector3 normalScale = transform.localScale; //* the original size
            transform.localScale = new Vector3(normalScale.x * 1.08f, normalScale.y * 0.8f, normalScale.z);//* change the original size
            yield return new WaitForSeconds(0.12f); //*wait for a momnet
            transform.localScale = normalScale;//*get back to the normal sizing
        }



        IEnumerator Fall()
        {
            falling = true; //*this is the flag that must be = true here because up there we said !falling will start the thing
            //* so if mira did a small jump and then landed on the same awning again that would call the function again
            //*so that solves the problem it means i am falling right now dont make me fall again

            //* this makes the effect that wen mira lands on it the awning moves a little bit left and right 
            for (float t = 0f; t < fallDelay; t += Time.deltaTime) //*fall delay var that we initialized up
            {
                transform.position = startPos + new Vector3(Random.Range(-0.05f, 0.05f), 0f, 0f); //* vecotr 3 has x y z so when wanna work only on hte x axis to go left and right
                //* so the 0f means no change in y and z
                yield return null; //*that gives a pause so a bit of wait before the reset of the awning
            }
            transform.position = startPos; //*reset the awning at the spepcifc original x place so it falls like stright in place cause after the shake the x would change

            // turn gravity on so it drops
            rb.bodyType = RigidbodyType2D.Dynamic; // * its originally kinametic (so we can control it throught the code) so we will change it to dynamic for a momnet so it can fall
            rb.gravityScale = 3f; //*gravity power

            yield return new WaitForSeconds(resetAfter); //*pause before the reset (with the amount of time we deciced above)
            ResetAwning(); //*reset the awning defined below
        }

        public void ResetAwning()
        {
            StopAllCoroutines(); //*stops all coroutines if they are still runing
            rb.bodyType = RigidbodyType2D.Kinematic; //*male it kinematic again
            rb.velocity = Vector2.zero; //* this will like remove the falling speed, no moving speed
            transform.position = startPos; //*get it back in place
            transform.rotation = Quaternion.identity;//* this is just used to make it straight because when it falls it can hit something and tilt so we wana reset it straight
            falling = false; //*reset the flag
        }
    }
}
