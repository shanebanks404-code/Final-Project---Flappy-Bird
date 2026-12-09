using Unity.Hierarchy;
using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5;

    //When you run the game the Pipes appear in scene and move left FOREVER. We don't want that
    public float deadzone = -99;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;

       
        
        //When you run the game the Pipes appear in scene and move left FOREVER. We don't want that
        if (transform.position.x < deadzone)
        {
            Debug.Log("Pipe Deleted");
            Destroy(gameObject);
        }
    }
}
