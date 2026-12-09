using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using JetBrains.Annotations;
using System.IO.Compression;

public class GameOverScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        if (Keyboard.current.spaceKey.isPressed)
        {
            SceneManager.LoadScene("SampleScene");

        }











    }
}
