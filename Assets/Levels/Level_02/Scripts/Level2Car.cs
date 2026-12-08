using UnityEngine;

namespace Levels.Level2
{
    // A car that drives left and right between two points.
    // Hitting its side pushes Mira back. Standing on it carries her along.
    public class Level2Car : MonoBehaviour
    {
        public float leftX;   //*point at left where the car will turn around
        public float rightX;  //*point at right where the car will turn around
        public float speed = 3f; //*car speed
        public float pushForce = 8f; ///* how hard it will push mira
        public SpriteRenderer body; // *its the car sprite so we can flip it

        Rigidbody2D rb; //*the cars rigid body
        int dir = 1;                     // *just flags which direction is the car driving. 1 = driving right, -1 = driving left
        Rigidbody2D rider;               // *Mira's Rigidbody while she stands on the car, if its null then she is not standing on car

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>(); //*hold the car rigid body
        }

// *google defnition: Update runs once per rendered frame for general gameplay logic and input, 
// while FixedUpdate runs at a consistent, fixed time interval synchronized with Unity’s physics 
// engine.
       
        // *FixedUpdate = the physics update (better for moving Rigidbodies) there fore more SMOOTH when it comes to working with rigid bodies
        void FixedUpdate()
        {
            // turn around at the ends
            if (rb.position.x >= rightX) dir = -1;//*reached right then flip direction go left
            if (rb.position.x <= leftX) dir = 1; //*reached left then flip direction go right

            float move = dir * speed * Level2Tools.EnemyTimeScale * Time.fixedDeltaTime; //*this is just a calcualtion of how far to move to 

            rb.MovePosition(rb.position + new Vector2(move, 0f)); //*the acual moving of the body, and MOvepositon used tomove a kinamtic rigid body
            body.flipX = dir < 0; //*depending on the direction it will flip the sprite left

            // *move Mira together with the car (rider is the mira rigid body)
            //*if ! null then it means mira is standing on car
            if (rider != null) rider.position += new Vector2(move, 0f);
        }

        // Is Mira standing on top? We check the touching points:
        // a point on a flat surface (roof / hood) with Mira's feet above it = on top.
        //*this is a function used by other functions
        bool OnTop(Collision2D collision)
        {
            float feet = collision.collider.bounds.min.y; //*so collision (thats in param) is the miras collider, it min y is the miras feet
            for (int i = 0; i < collision.contactCount; i++) //*cotanct count this returns the points wher e liek mira is touvhing the car at
            {
                ContactPoint2D contact = collision.GetContact(i); //*okay catch the spot
                bool flatSurface = Mathf.Abs(contact.normal.y) > 0.6f; //*thats the y of the top of car
                if (flatSurface && feet > contact.point.y - 0.15f) return true; //*so this means that mira is touching the top of the car there fore return true yes its touching the top
            }
            return false; // *else return false sheis not touching the top
        }
//*enteer 2d used liek to fire at the moment mira touches the car
        void OnCollisionEnter2D(Collision2D collision)
        {
            //*check is mira that touched the car?? instead of using the tag so no clashes woudl happen between levels if we used tags
            Level2PlayerMovement player = collision.collider.GetComponent<Level2PlayerMovement>(); //*this holds obj of type miras movemnt class
            if (player == null) return;

            if (OnTop(collision)) rider = collision.rigidbody; //*this will call the function below and then sae the miras rigid body, and if returened true then mira will move withteh car 
            else player.Knockback(transform.position, pushForce); //*now it will call a function in hte player movement that will change hte x axis of mira so it gets pushed back
        }
//*stay 2d used liek to fire while mira is touching the car

        void OnCollisionStay2D(Collision2D collision)
        {
            Level2PlayerMovement player = collision.collider.GetComponent<Level2PlayerMovement>(); //*is it mira touching me?
            if (player != null && OnTop(collision)) rider = collision.rigidbody; //*she is on top then move her with me
        }
//*exit 2d used liek to fire when mira stops touching the car

        void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.collider.GetComponent<Level2PlayerMovement>() != null) rider = null; //*mira stoped touching the car then reset the rider var
        }
    }
}
