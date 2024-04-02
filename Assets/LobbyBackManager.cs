using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyBackManager : MonoBehaviour
{
    public string sceneName;
    void Start()
    {
        
    }
    public void ChangeScene()
    {
        StartCoroutine(LoadScene());
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
        else
        {
            // Remember you do not need to disconnect and connect again, you can join lobbies and create rooms
            PhotonNetwork.Disconnect();
        }
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds((float)0.7);
        SceneManager.LoadScene(sceneName);
    }
}
