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

    public TMP_Text currentPlayerText;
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
        currentPlayerText.text = "Player left ... going to Lobby";
        PlayerCount--;
    }
    public void OnClickLeaveRoom()
    {   
        photonView.RPC("RPC_UpdatePlayerCount", RpcTarget.All);
        PhotonNetwork.LeaveRoom();
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(15.00f);
        SceneManager.LoadScene(sceneName);
    }
}
