using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraSwitch : MonoBehaviour
{
    public Camera camera1;
    public Camera camera2;

    // Set the initial active camera
    void Start()
    {
        camera1.gameObject.SetActive(true);
        camera2.gameObject.SetActive(false);
    }

    // Switch between cameras when the button is clicked
    public void SwitchCameras()
    {
        camera1.gameObject.SetActive(!camera1.gameObject.activeSelf);
        camera2.gameObject.SetActive(!camera2.gameObject.activeSelf);
    }
}
