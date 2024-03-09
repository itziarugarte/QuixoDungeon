using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public GameObject[] characters; // Array of character prefabs
    private GameObject currentCharacter; // GameObject to hold the instantiated character
    public Transform spawnPoint; // Public transform for specifying the spawn location

    private void Start()
    {
        // Retrieve the selected character index from PlayerPrefs
        int selectedCharacterIndex = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);
        Debug.Log("Selected Character Index: " + selectedCharacterIndex); // Log the selected index for debugging

        // Instantiate the selected character at the spawn point's position and rotation
        if (spawnPoint != null) // Check if a spawn point has been assigned
        {
            currentCharacter = Instantiate(characters[selectedCharacterIndex], spawnPoint.position, spawnPoint.rotation);
        }
        else // Fallback to using the GameObject's own position and rotation
        {
            Debug.LogWarning("Spawn point not set. Using default position.");
            currentCharacter = Instantiate(characters[selectedCharacterIndex], transform.position, Quaternion.identity);
        }

        if(currentCharacter == null)
        {
            Debug.LogError("Character instantiation failed.");
        }
    }
}
