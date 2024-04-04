using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;

public class MultiplayerQuitScene : MonoBehaviourPunCallbacks
{
    public string sceneName;
    private new PhotonView photonView;
    private int PlayerCount = 2;

    void Start()
    {
        photonView = GetComponent<PhotonView>();
    }
    void Update()
    {
        if(PlayerCount == 1)
        {
            PhotonNetwork.LeaveRoom();
            base.OnLeftRoom();
            Debug.Log("OnLeftRoom called");
            SceneManager.LoadScene(sceneName);
        }
    }
    public void ChangeScene()
    {
        StartCoroutine(LoadScene());
    }

    [PunRPC]
    private void RPC_UpdatePlayerCount()
    {
        PlayerCount--;
    }
    public void OnClickLeaveRoom()
    {   
        photonView.RPC("RPC_UpdatePlayerCount", RpcTarget.All);
        Debug.Log("PlayerCount: " + PlayerCount);
        PhotonNetwork.LeaveRoom();
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(0.7f);
        SceneManager.LoadScene(sceneName);
    }
}
