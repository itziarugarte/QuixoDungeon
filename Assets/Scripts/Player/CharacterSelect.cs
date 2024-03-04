using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelect : MonoBehaviour
{
    public GameObject[] characters; // Array to store the character prefabs
    private int selectedCharacterIndex; // Variable to store the index of the selected character
    private GameObject currentCharacterDisplay; // GameObject to hold the current display
    public Transform spawnPoint;

    // Static variable to hold the index of the selected character across scenes
    public static int SelectedCharacterIndex { get; private set; }

    private void Start()
    {
        selectedCharacterIndex = 0; // Initialize with the first character selected
        UpdateCharacterDisplay(); // Update the character display at the start
    }

    public void NextCharacter()
    {
        selectedCharacterIndex++;
        if (selectedCharacterIndex >= characters.Length)
        {
            selectedCharacterIndex = 0; // Loop back to the first character
        }
        UpdateCharacterDisplay();
    }

    public void PreviousCharacter()
    {
        selectedCharacterIndex--;
        if (selectedCharacterIndex < 0)
        {
            selectedCharacterIndex = characters.Length - 1; // Loop back to the last character
        }
        UpdateCharacterDisplay();
    }

    private void UpdateCharacterDisplay()
    {
        if (currentCharacterDisplay != null)
        {
            Destroy(currentCharacterDisplay); // Remove the old character model
        }

        GameObject prefab = characters[selectedCharacterIndex];
        if (spawnPoint != null)
        {
            currentCharacterDisplay = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
        }
        else
        {
            currentCharacterDisplay = Instantiate(prefab, Vector3.zero, Quaternion.identity); // Fallback to default if no spawn point is set
        }
    }

    public void StartGame()
    {
        SelectedCharacterIndex = selectedCharacterIndex; // Save the selected character index
        SceneManager.LoadScene("GameScene"); // Change "GameScene" to your actual game scene name
    }
}
