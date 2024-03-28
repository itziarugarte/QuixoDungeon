using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChooseCharacter : MonoBehaviour
{
    public GameObject[] characters; // Array to store the character prefabs
    private int selectedCharacterIndex; // Variable to store the index of player 1 character
    private GameObject currentCharacterDisplay; // GameObject to hold the current display
    public Transform spawnPoint;
    public enum NavigationType
    {
        NoviceMode,
        AdvancedMode,
        ExpertMode,
        StoryMode
    }
    public static NavigationType navigationType;

    // Static variable to hold the index of the selected character across scenes
    public static int SelectedCharacterIndex { get; private set; }

    private void Start()
    {
        selectedCharacterIndex = 0; // Initialize with the first character selected
        characters[0].SetActive(true);
        for (int i = 1; i < characters.Length; i++)
        {
            characters[i].SetActive(false);
        }
        UpdateCharacterDisplay(); // Update the character display at the start
    }

    public void NextCharacter()
    {
        // Deactivate current character
        characters[selectedCharacterIndex].SetActive(false);

        // Increment current character index
        selectedCharacterIndex = (selectedCharacterIndex + 1) % characters.Length;

        // Activate new character
        characters[selectedCharacterIndex].SetActive(true);
        UpdateCharacterDisplay();
    }

    public void PreviousCharacter()
    {
        // Deactivate current character
        characters[selectedCharacterIndex].SetActive(false);

        // Decrement current character index
        selectedCharacterIndex = (selectedCharacterIndex - 1 + characters.Length) % characters.Length;

        // Activate new character
        characters[selectedCharacterIndex].SetActive(true);
        UpdateCharacterDisplay();
    }

    private void UpdateCharacterDisplay() // Using an index param so we can use it for both indexes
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
        // Save the selected character index
        PlayerPrefs.SetInt("SelectedCharacterIndex", selectedCharacterIndex);
        PlayerPrefs.Save();

        StartCoroutine(LoadScene());
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(1);
        if (navigationType == NavigationType.NoviceMode)
        {
            SceneManager.LoadScene("AIGameSceneNovice");
        }
        else if (navigationType == NavigationType.AdvancedMode)
        {
            SceneManager.LoadScene("AIGameSceneAdvanced");
        }
        else if (navigationType == NavigationType.ExpertMode)
        {
            SceneManager.LoadScene("AIGameSceneExpert");
        }
        else if (navigationType == NavigationType.StoryMode)
        {
            SceneManager.LoadScene("StoryModeOne");
        }
    }
}
