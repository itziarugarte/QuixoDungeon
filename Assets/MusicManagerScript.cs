using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManagerScript : MonoBehaviour
{
    private static MusicManagerScript instance = null;
    
    // Set the names of the scenes where the music should stop
    public List<string> stopMusicScenes = new List<string> { "NameOfFirstScene", "NameOfSecondScene", "NameOfThirdScene" };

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
            DontDestroyOnLoad(this.gameObject);
        }

        // Subscribe to the sceneLoaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // This function is called every time a scene is loaded
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Check if the loaded scene's name is in the list of scenes where music should stop
        if (stopMusicScenes.Contains(scene.name))
        {
            // If the scene is in the list, destroy the music object
            Debug.Log("Stopping music in scene: " + scene.name);
            Destroy(this.gameObject);
        }
        else
        {
            Debug.Log("Continuing music in scene: " + scene.name);
        }
    }

    void OnDestroy()
    {
        // Unsubscribe from the sceneLoaded event to avoid memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
