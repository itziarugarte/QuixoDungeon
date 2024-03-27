using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackSceneScript : MonoBehaviour
{
    void Start()
    {
        
    }

    public void GoBack()
    {
        if (ChooseCharacter.navigationType == ChooseCharacter.NavigationType.NoviceMode ||
            ChooseCharacter.navigationType == ChooseCharacter.NavigationType.AdvancedMode ||
            ChooseCharacter.navigationType == ChooseCharacter.NavigationType.ExpertMode)
        {
            SceneManager.LoadScene("ModeScene");
        }
        else if (ChooseCharacter.navigationType == ChooseCharacter.NavigationType.StoryMode)
        {
            SceneManager.LoadScene("PlayOptionScene");
        }
    }
}
