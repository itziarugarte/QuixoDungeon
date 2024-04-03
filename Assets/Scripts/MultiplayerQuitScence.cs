using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;

public class MultiplayerQuitScene : MonoBehaviourPunCallbacks
{
    public string sceneName;

    
    public void ChangeScene()
    {
        StartCoroutine(LoadScene());
    }

    public void OnPlayerLeftroom()
    {
        Debug.Log("OnPlayerLeftRoom called");
        OnClickLeaveRoom();
    }
    public void OnClickLeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(0.7f);
        SceneManager.LoadScene(sceneName);
    }
}
