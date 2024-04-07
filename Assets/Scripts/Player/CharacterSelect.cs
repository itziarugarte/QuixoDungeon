using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CharacterSelect : MonoBehaviour
{
    public GameObject[] characters; // Array to store the character prefabs
    private int selectedCharacterIndex; // Variable to store the index of player 1 character
    private GameObject currentCharacterDisplay; // GameObject to hold the current display
    public Transform spawnPoint;
    public InputField usernameOne;
    public InputField usernameTwo;
    public TMP_Text errorText1;
    public TMP_Text errorText2;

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
        // Save the selected character index
        PlayerPrefs.SetInt("SelectedCharacterIndex", selectedCharacterIndex);
        PlayerPrefs.Save();
    }

    public void StartGame()
    {
        if (CheckInputs())
        {
            PlayerPrefs.SetString("Username1", usernameOne.text);
            PlayerPrefs.SetString("Username2", usernameTwo.text);
            PlayerPrefs.Save();

            StartCoroutine(LoadScene());
        }
    }

    private bool CheckInputs()
    {
        bool isUserOneValid;
        bool isUserTwoValid;
        // check username for user 1
        if (usernameOne.text.Length >= 1 && usernameOne.text.Length <= 15)
        {
            isUserOneValid = true;
            errorText1.text = "";
        }
        else if (usernameOne.text.Length > 15)
        {
            isUserOneValid = false;
            errorText1.text = "Username too long";
        }
        else
        {
            errorText1.text = "Please enter username";
            isUserOneValid= false;
        }
        // check username for user 2
        if (usernameTwo.text.Length >= 1 && usernameTwo.text.Length <= 15)
        {
            isUserTwoValid = true;
            errorText2.text = "";
        }
        else if (usernameTwo.text.Length > 15)
        {
            isUserTwoValid = false;
            errorText2.text = "Username too long";
        }
        else
        {
            errorText2.text = "Please enter username";
            isUserTwoValid = false;
        }
        return isUserOneValid && isUserTwoValid;
    }
    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds((float)0.7);
        SceneManager.LoadScene("GameScene");
    }
}
