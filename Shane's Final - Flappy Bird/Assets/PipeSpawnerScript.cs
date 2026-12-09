using TMPro;
using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;

    //How many seconds there should be between pipes spawning
    public float spawnRate = 5f;

    //a timer for the number that counts up. didn't make it public since I won't be changing it in Unity or anywhere else
    private float timer = 0;


    //So the Pipes can spawn in randomly
    public float heightOffset = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
       



        //Every frame it asks if the timer is less than spawnRate. If it is then count the timer up. If it's NOT then (via meeting or exceeding the spawnRate, then spawn a Pipe and then start the timer again.
        if(timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }


        

    }

    //So that the Pipes spawn in as soon as the game is loaded.
    void spawnPipe()
        //So that the Pipes can spawn either Up or Down.
    {
        Debug.Log("Pipe was Spawned");
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;


        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), Quaternion.identity);

    }

    



}
