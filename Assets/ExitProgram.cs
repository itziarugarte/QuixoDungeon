using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitProgram : MonoBehaviour
{
    void Start()
    {
        
    }

    public void ExitApp()
    {
        StartCoroutine(DelayExit());
    }

    private IEnumerator DelayExit()
    {
        yield return new WaitForSeconds((float)0.65);
        Application.Quit();
    }
}
