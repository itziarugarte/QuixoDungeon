using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoryPanel : MonoBehaviour
{
    public GameObject storyPanel;
    void Start()
    {
        storyPanel.SetActive(false);
    }

    public void OpenPanel()
    {
        storyPanel.SetActive(true);
    }
}
