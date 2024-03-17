using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    public GameObject[] characters; // Assign these in the inspector with the same array as in the CharacterSelectionManager

    private void Start()
    {
        int index = CharacterSelect.SelectedCharacterIndex;
        Instantiate(characters[index], Vector3.zero, Quaternion.identity); // Instantiate the selected character at the start of the game
    }
}
