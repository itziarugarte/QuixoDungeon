using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraSwitch : MonoBehaviour
{
    public Camera[] cameras;
    private int currentCam;

    // Set the initial active camera
    void Start()
    {
        // Hide all cameras except camera one
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].gameObject.SetActive(false);
        }
        cameras[0].gameObject.SetActive(true);
        currentCam = 0;
    }

    // Switch between cameras when the button is clicked
    public void SwitchCameras()
    {
        cameras[currentCam].gameObject.SetActive(false);
        currentCam = (currentCam + 1) % cameras.Length;
        if (currentCam > cameras.Length)
        {
            currentCam = 0;
        }
        cameras[currentCam].gameObject.SetActive(true);
    }
}
