using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using JetBrains.Annotations;
using System.IO.Compression;
public class BirdScript : MonoBehaviour
{
    //Declaring my RidigBody2D so i can set the velocity for the bird jumping
    public Rigidbody2D myRigidBody;

    public float flapStrength;
   
    //Letting the game know im using this
    public TextMeshPro Scoretext;

    //This is to keeping track of your points
    public int Score = 0;


    public AudioSource wing;

    AudioSource audioSource;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wing = GetComponent<AudioSource>();


    }

    // Update is called once per frame
    void Update()
    {
       
        
        
        
        
        
        
        
        
        
        
        
        
        UpdateScore();


        if (Keyboard.current.spaceKey.isPressed)
        {
            myRigidBody.linearVelocity = Vector2.up * flapStrength;
            wing.Play();
        }
        



       

    }

    public void UpdateScore()
    {
        //fix scoretext
        Scoretext.text = Score.ToString();
     }



    public void OnCollisionEnter2D(Collision2D collision)
    {
    
        if(collision.gameObject.CompareTag("Pipe"))

        {
            wing.Play();
            Debug.Log("audios source playing bool: " + wing.isPlaying);
            
            //fix the gameOver scene
            SceneManager.LoadScene("Game Over");
            Debug.Log(gameObject.name + "collied with something, and that something had the tag hazard" + collision.gameObject.name);



        }
         
        








    }


    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("ScoreZone"))
        {
            Score++;
            UpdateScore();
        }
    }

    
    
    
    //Is Ontrigger stay and exit even needed in this context?
    public void OnTriggerStay2D(Collider2D other)
    {

    }

    public void OnTriggerExit2D(Collider2D other)
    {

    }













}



