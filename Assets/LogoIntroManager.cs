using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class LogoIntroManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    private float sceneDuration = 11f;
    private float timer = 0f;
    public string nextSceneName;

    void Start()
    {
        videoPlayer.loopPointReached += EndReached;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject() || timer >= sceneDuration)
        {
            // Change scene
            ChangeScene();
        }
    }

    void EndReached(VideoPlayer vp)
    {
        // Change scene
        ChangeScene();
    }

    void ChangeScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
