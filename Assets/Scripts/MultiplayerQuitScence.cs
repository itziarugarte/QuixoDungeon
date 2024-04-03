using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;

public class MultiplayerQuitScene : MonoBehaviour
{
    public string sceneName;
    private new PhotonView photonView;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

[PunRPC]
    public void onlyPlayerLeftLeaveRoom() {
        PhotonNetwork.LeaveRoom();
    }

    public void ChangeScene()
    {
        StartCoroutine(LoadScene());
    }

    public void OnClickLeaveRoom()
    {
        photonView.RPC("onlyPlayerLeftLeaveRoom", RpcTarget.All);
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds((float)0.7);
        SceneManager.LoadScene(sceneName);
    }
}
