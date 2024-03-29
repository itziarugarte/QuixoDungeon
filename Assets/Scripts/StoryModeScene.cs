using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryModeScene : MonoBehaviour
{
    void Start()
    {
        ChooseCharacter.navigationType = ChooseCharacter.NavigationType.StoryMode;
    }

    public void ChangeScene()
    {
        StartCoroutine(LoadScene());
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds((float)0.7);
        SceneManager.LoadScene("ChooseCharacter");
    }
}
