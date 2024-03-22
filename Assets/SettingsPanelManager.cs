using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsPanelManager : MonoBehaviour
{
    public GameObject settingsPanel;
    void Start()
    {
        settingsPanel.SetActive(false);
    }

    public void OnClickShowPanel()
    {
        settingsPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        settingsPanel.SetActive(false);
    }
}
