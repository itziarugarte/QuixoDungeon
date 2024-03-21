using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManagerScript : MonoBehaviour
{
    private static MusicManagerScript instance = null;
    public string stopMusicSceneName = "NameOfThirdScene"; // Set the name of the third scene

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(this.gameObject);
    }

    void Update()
    {
        // Check if the current scene is the third one
        if (SceneManager.GetActiveScene().name == stopMusicSceneName)
        {
            Destroy(this.gameObject); // Destroy the music object
        }
    }
}
