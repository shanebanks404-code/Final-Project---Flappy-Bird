using UnityEngine;
using TMPro;

using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using JetBrains.Annotations;
using System.IO.Compression;
public class CloudMove : MonoBehaviour
{
    //Slower than the pipespawner
    public float moveSpeed = 15f;

    [Range(-100, 100)]
    public float deadZone = -80f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        transform.position += Vector3.left * Time.deltaTime * moveSpeed;
        //(72.3, 1.4, 0) + ((-1, 0, 0) * .02 * 15);

        if (transform.position.x <deadZone)
        {
            Destroy(gameObject);



        }




    }
}
