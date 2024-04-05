using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;
using TMPro;

public class MultiplayerQuitScene : MonoBehaviourPunCallbacks
{
    public string sceneName;

    public GameObject PlayerLeftMessage;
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
            PlayerLeftMessage.SetActive(true);
        }
    }
    public void OnClick2()
    {
        PlayerLeftMessage.SetActive(false);
        PhotonNetwork.LeaveRoom();
        base.OnLeftRoom();
        SceneManager.LoadScene(sceneName);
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
        photonView.RPC("RPC_UpdatePlayerCount", RpcTarget.Others);
        PhotonNetwork.LeaveRoom();
        SceneManager.LoadScene(sceneName);
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(15.00f);
        SceneManager.LoadScene(sceneName);
    }
}
