using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryModeScene : MonoBehaviour
{
    void Start()
    {
        CharacterSelect.navigationType = CharacterSelect.NavigationType.StoryMode;
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene("ChooseCharacter");
    }
}
