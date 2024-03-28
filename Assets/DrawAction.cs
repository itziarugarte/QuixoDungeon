using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawAction : MonoBehaviour
{
    GameObject drawPanel;
   void Awake()
    {
        drawPanel = GameObject.Find("Board");
    }

    public void ActivateDraw()
    {
        drawPanel.GetComponent<AIGameManager>().winPanel.SetActive(true);
        drawPanel.GetComponent<AIGameManager>().isGameFinished = true;
    }
}
