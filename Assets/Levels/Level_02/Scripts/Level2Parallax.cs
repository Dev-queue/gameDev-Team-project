using UnityEngine;

namespace Levels.Level2//* used so that if someone else had a similar scrpt name so no clash happens(:
{
    // Moves a background slower than the camera, so it looks far away (parallax).
    public class Level2Parallax : MonoBehaviour
    {
        public Transform cam;//*dragged and dropped hte cam transform here
        public float areaCenterX;                  // *middle of this background its liek the specific position between the two mirrored pictures
        [Range(0f, 1f)] public float follow = 0.7f; // *this range thing just make a slider in the unity inspector so liek its easier to pick value for the follow variabel (:



// *Google Definition: LateUpdate() is a built-in Unity MonoBehaviour event function that runs once per 
// frame after every active script has finished executing its Update() method
//*why needed here? because we want the cam to move first
        void LateUpdate()
        {
            Vector3 pos = transform.position; //*vector 3 has x y z, we will just use the x, thats the transform we put with 68 in the insepctor
            pos.x = areaCenterX + (cam.position.x - areaCenterX) * follow; // *this is just calculation  (makes the thing slower than the camera so it  looks far away)
            transform.position = pos; //* now that is the actual movinggggg
        }
    }
}
