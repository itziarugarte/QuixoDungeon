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

    void Start()
    {
        photonView = GetComponent<PhotonView>();
    }

    [PunRPC]
    void RPC_LeaveRoomIfJustMe() 
    {
        PhotonNetwork.LeaveRoom();
    }

    public void ChangeScene()
    {
        StartCoroutine(LoadScene());
    }

    public void OnClickLeaveRoom()
    {
        photonView.RPC("RPC_LeaveRoomIfJustMe", RpcTarget.Others);
        //PhotonNetwork.LeaveRoom();
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(0.7f);
        SceneManager.LoadScene(sceneName);
    }
}
