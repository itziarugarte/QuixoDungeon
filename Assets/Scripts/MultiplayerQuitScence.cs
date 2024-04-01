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
        // Check if there's only one player in the room
        if (PhotonNetwork.CurrentRoom.PlayerCount == 1)
        {
            // Leave the room
            PhotonNetwork.LeaveRoom();
            ChangeScene();
        }
        else
        {
            // You're not alone in the room, do nothing or handle the case as needed
            Debug.Log("You are not alone in the room.");
        }
    }

    public void ChangeScene()
    {
        StartCoroutine(LoadScene());
    }

    public void OnClickLeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds((float)0.7);
        SceneManager.LoadScene(sceneName);
    }
}
