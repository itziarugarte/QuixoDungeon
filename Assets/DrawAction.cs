using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DrawAction : MonoBehaviour
{
    GameObject drawPanel;
    GameObject playAgain;
   void Awake()
    {
        drawPanel = GameObject.Find("Board");
        playAgain = GameObject.Find("PlayAgainBtn");
    }

    public void ActivateDraw()
    {
        drawPanel.GetComponent<AIGameManager>().drawPanel.SetActive(true);
        playAgain.SetActive(true);
        drawPanel.GetComponent<AIGameManager>().isGameFinished = true;
    }
}
