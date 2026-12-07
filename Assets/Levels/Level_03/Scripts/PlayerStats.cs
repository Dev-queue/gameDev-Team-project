// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using TMPro;
// using UnityEngine.UI;
// public class PlayerStats : MonoBehaviour
// {  
//     public TextMeshProUGUI scoreUI;
//     public Image healthBar;

//     public static int health = 3;
//     public static int lives = 3;

//     public static int score=0;
//     public static bool hasHeart = false;
    
//     private float flickertime= 0f;
//     public float flickerDuration = 0.1f;
//     private SpriteRenderer sr;
//     public bool isImmune = false;
//     private float immunityTime = 0f;
//     public float immunityDuration = 1.5f;


//     // Start is called before the first frame update
//     void Start()
//     {
//         sr = GetComponent<SpriteRenderer>();
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         if(isImmune==true)  {
//             SpriteFlicker();
//             immunityTime+=Time.deltaTime;
//             if(immunityTime>=immunityDuration){
//                 isImmune=false;
//                 sr.enabled=true;
//             }
//         }
//         scoreUI.text = " "+score.ToString();
//     }
//     void SpriteFlicker(){
//         if(flickertime < flickerDuration){
//             flickertime += Time.deltaTime;
//         }
//         else if (flickertime >= flickerDuration){
//             sr.enabled = !(sr.enabled);
//             flickertime = 0;
//         }
//     }
//     public void TakeDamage(int damage){

//         if(isImmune == false){
//             health -= damage;
//                 healthBar.fillAmount = float.Parse(health.ToString())/3f;
//             if (health < 0)
//             health=0;
//             if (lives > 0 && health == 0){
//                 FindObjectOfType<LevelManager>().RespawnPlayer();
//                 health=3;
//                 healthBar.fillAmount = float.Parse(health.ToString())/3f;
//                 lives--;
//             }
//             else if (lives==0 && health==0){
//                 Debug.Log("Gameover");
//                 Destroy(this.gameObject);
//             }
//             Debug.Log("Player Health:"+health.ToString());
//             Debug.Log("Player Lives:"+lives.ToString());
//         }
//         isImmune=true;
//         immunityTime=0f;
//     }
// }
