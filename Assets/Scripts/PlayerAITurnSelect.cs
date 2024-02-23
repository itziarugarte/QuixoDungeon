using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAITurnSelect : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(transform.name);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AIGoFirst()
    {            
        GameObject.Find("Board").GetComponent<AIGameManager>().AIMoveFirst();
        DeactivateBtns();
    }

    public void DeactivateBtns()
    {
        GameObject.Find("GoFirstBtn").SetActive(false);
        GameObject.Find("GoSecondBtn").SetActive(false);
    }
}
