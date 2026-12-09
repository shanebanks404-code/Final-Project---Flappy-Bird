using UnityEngine;

public class CloudSpawner : MonoBehaviour
{

    public GameObject cloudPrefab;
    public float spawnRate = 3f;

    public float heightOffset = 20f;
    public float timer = 0f;




    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
     void Start()
    {
        SpawnCloud();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
            Debug.Log("timer add: " + timer);
        }
        else
        {
            SpawnCloud();
            timer = 0f;
            Debug.Log("timer reset: " + timer);
        }


      


    }

    void SpawnCloud()

    {
        Debug.Log("Cloud was Spawned");
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        Vector3 spawnPos = new Vector3(transform.position.x, Random.Range(lowestPoint,highestPoint), 0);
        Instantiate(cloudPrefab, spawnPos, transform.rotation);
      


    }





}
