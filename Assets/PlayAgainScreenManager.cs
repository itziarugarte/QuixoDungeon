using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using TMPro;

public class PlayAgainScreenManager : MonoBehaviour
{
    public string sceneName;
    public GameObject waitingPanel;
    public GameObject winPanel;
    public GameObject seeBoardButton;
    public GameObject playAgainButton;
    public GameObject dancingCowboy3;
    public TMP_Text CurrentPlayerTxt;
    private int buttonClicks = 0;
    new PhotonView photonView;
    // Start is called before the first frame update
    void Start()
    {
        photonView = GetComponent<PhotonView>();
    }

    // Update is called once per frame
    void Update()
    {
        if(buttonClicks == 2)
        {
            ChangeScene();
        }
    }

    public void ChangeScene()
    {
        StartCoroutine(LoadScene());
    }

    [PunRPC]
    void RPC_updateButtonClick()
    {
        buttonClicks++;
    }

    public void OnClick() 
    {   
        photonView.RPC("RPC_updateButtonClick", RpcTarget.All);
        playAgainButton.SetActive(false);
        CurrentPlayerTxt.text = "";
        waitingPanel.SetActive(true);
        dancingCowboy3.SetActive(false);
        winPanel.SetActive(false);
        seeBoardButton.SetActive(false);
    }

    public IEnumerator LoadScene()
    {
        yield return new WaitForSeconds((float)0.7);
        SceneManager.LoadScene(sceneName);
    }
}
