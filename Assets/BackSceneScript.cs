using System.Collections;
using System.Collections.Generic;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackSceneScript : MonoBehaviour
{
    void Start()
    {
        
    }

    public void GoBack()
    {
        StartCoroutine(LoadScene());
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds((float)0.7);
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
