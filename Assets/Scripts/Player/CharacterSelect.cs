using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelect : MonoBehaviour
{
    public GameObject[] characters; // Array to store the character prefabs
    private int selectedCharacterIndex; // Variable to store the index of player 1 character
    private int characterTwoIndex; // Variable to store the index of player 2 character
    private GameObject currentCharacterDisplay; // GameObject to hold the current display
    public Transform spawnPoint;
    public string sceneName; // Name of scene passed to game object

    // Static variable to hold the index of the selected character across scenes
    public static int SelectedCharacterIndex { get; private set; }
    public static int CharacterTwoIndex { get; private set; }

    private void Start()
    {
        selectedCharacterIndex = 0; // Initialize with the first character selected
        characterTwoIndex = 0;
        characters[0].SetActive(true);
        for (int i = 1; i < characters.Length; i++)
        {
            characters[i].SetActive(false);
        }
        UpdateCharacterDisplay(selectedCharacterIndex); // Update the character display at the start
    }

    public void NextCharacter()
    {
        // Deactivate current character
        characters[selectedCharacterIndex].SetActive(false);

        // Increment current character index
        selectedCharacterIndex = (selectedCharacterIndex + 1) % characters.Length;

        // Activate new character
        characters[selectedCharacterIndex].SetActive(true);
        UpdateCharacterDisplay(selectedCharacterIndex);
        Debug.Log(selectedCharacterIndex);
    }

    public void CharTwoNext()
    {
        characters[characterTwoIndex].SetActive(false);
        characterTwoIndex = (characterTwoIndex + 1) % characters.Length;
        characters[characterTwoIndex].SetActive(true);
        UpdateCharacterDisplay(characterTwoIndex);
        Debug.Log(characterTwoIndex);

    }

    public void PreviousCharacter()
    {
        // Deactivate current character
        characters[selectedCharacterIndex].SetActive(false);

        // Decrement current character index
        selectedCharacterIndex = (selectedCharacterIndex - 1 + characters.Length) % characters.Length;

        // Activate new character
        characters[selectedCharacterIndex].SetActive(true);
        UpdateCharacterDisplay(selectedCharacterIndex);
        Debug.Log(selectedCharacterIndex);
    }

    public void CharTwoPrevious()
    {
        characters[characterTwoIndex].SetActive(false);
        characterTwoIndex = (characterTwoIndex - 1 + characters.Length) % characters.Length;
        characters[characterTwoIndex].SetActive(true);
        UpdateCharacterDisplay(characterTwoIndex);
        Debug.Log(characterTwoIndex);
    }

    private void UpdateCharacterDisplay(int index) // Using an index param so we can use it for both indexes
    {
        if (currentCharacterDisplay != null)
        {
            Destroy(currentCharacterDisplay); // Remove the old character model
        }

        GameObject prefab = characters[index];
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
        // Save the selected character indexes
        PlayerPrefs.SetInt("SelectedCharacterIndex", selectedCharacterIndex);
        PlayerPrefs.SetInt("CharacterTwoIndex", characterTwoIndex);
        PlayerPrefs.Save();
        // Retrieve index in another scene using PlayerPrefs.GetInt("SelectedCharacterIndex", 0). 0 = default to 0 if not found

        SceneManager.LoadScene(sceneName);
    }
}
