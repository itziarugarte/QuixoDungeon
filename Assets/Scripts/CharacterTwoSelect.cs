using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterTwoSelect : MonoBehaviour
{
    public GameObject[] characters; // Array to store the character prefabs
    private int characterTwoIndex; // Variable to store the index of player 1 character
    private GameObject currentCharacterDisplay; // GameObject to hold the current display
    public Transform spawnPoint;

    public static int CharacterTwoIndex { get; private set; }
    void Start()
    {
        characterTwoIndex = 0;
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].SetActive(false);
        }
        characters[0].SetActive(true);
        UpdateCharacterDisplay();
    }

    public void Next()
    {
        // Deactivate current character
        characters[characterTwoIndex].SetActive(false);

        // Increment current character index
        characterTwoIndex = (characterTwoIndex + 1) % characters.Length;

        // Activate new character
        characters[characterTwoIndex].SetActive(true);
        UpdateCharacterDisplay();
    }

    public void Previous()
    {
        // Deactivate current character
        characters[characterTwoIndex].SetActive(false);

        // Decrement current character index
        characterTwoIndex = (characterTwoIndex - 1 + characters.Length) % characters.Length;

        // Activate new character
        characters[characterTwoIndex].SetActive(true);
        UpdateCharacterDisplay();
    }

    private void UpdateCharacterDisplay()
    {
        if (currentCharacterDisplay != null)
        {
            Destroy(currentCharacterDisplay); // Remove the old character model
        }

        GameObject prefab = characters[characterTwoIndex];
        if (spawnPoint != null)
        {
            currentCharacterDisplay = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
        }
        else
        {
            currentCharacterDisplay = Instantiate(prefab, Vector3.zero, Quaternion.identity); // Fallback to default if no spawn point is set
        }
        // Save the selected character index
        PlayerPrefs.SetInt("CharacterTwoIndex", characterTwoIndex);
        PlayerPrefs.Save();
    }
}
