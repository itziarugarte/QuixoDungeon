using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public GameObject[] characters; // Array of character prefabs
    private GameObject currentCharacter; // GameObject to hold the instantiated character
    public Transform spawnPoint; // Public transform for specifying the spawn location
    public Transform spawnPtTwo;
    private int characterOne;
    private int characterTwo;

    private void Start()
    {
        // Retrieve the selected character index from PlayerPrefs
        characterOne = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);
        Debug.Log("First Character Index: " + characterOne); // Log the selected index for debugging
        characterTwo = PlayerPrefs.GetInt("CharacterTwoIndex", 0);
        Debug.Log("Second Character Index: " + characterTwo); // Log the selected index for debugging

        ShowCharacter(characterOne, spawnPoint);
        if (spawnPtTwo != null)
        {
            ShowCharacter(characterTwo, spawnPtTwo);
        }
    }

    public void ShowCharacter(int index, Transform spawn)
    {
        // Instantiate the selected character at the spawn point's position and rotation
        if (spawn != null) // Check if a spawn point has been assigned
        {
            currentCharacter = Instantiate(characters[index], spawn.position, spawn.rotation);
        }
        else // Fallback to using the GameObject's own position and rotation
        {
            Debug.LogWarning("Spawn point not set. Using default position.");
            currentCharacter = Instantiate(characters[index], transform.position, Quaternion.identity);
        }

        if (currentCharacter == null)
        {
            Debug.LogError("Character instantiation failed.");
        }
    }
}