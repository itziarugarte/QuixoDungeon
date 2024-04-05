using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class SceneController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName;

    void Start()
    {
        videoPlayer.loopPointReached += EndReached;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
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