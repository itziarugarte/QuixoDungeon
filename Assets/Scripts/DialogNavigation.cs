using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogNavigation : MonoBehaviour
{
    public GameObject[] dialogPanels;
    private int currentPanelIndex = 0;

    private void Start()
    {
        // Hide the dialogs game runs
        dialogPanels[0].SetActive(false);
        dialogPanels[1].SetActive(false);
        dialogPanels[2].SetActive(false);
    }

    public void ShowNextPanel()
    {
        // Hide the current panel
        HidePanel(currentPanelIndex);

        // Increment the current panel index
        currentPanelIndex = (currentPanelIndex + 1) % dialogPanels.Length;

        // Show the next panel
        ShowPanel(currentPanelIndex);
    }

    public void ShowPreviousPanel()
    {
        // Hide the current panel
        HidePanel(currentPanelIndex);

        // Decrement the current panel index
        currentPanelIndex = (currentPanelIndex - 1 + dialogPanels.Length) % dialogPanels.Length;

        // Show the previous panel
        ShowPanel(currentPanelIndex);
    }

    public void ShowPanel(int index)
    {
        // Show the panel at the specified index
        dialogPanels[index].SetActive(true);
    }

    public void HidePanel(int index)
    {
        // Hide the panel at the specified index
        dialogPanels[index].SetActive(false);
    }

    public void ClosePanels()
    {
        // Close all panels if OK is pressed in any panel
        for (int i = 0; i < dialogPanels.Length; i++)
        {
            dialogPanels[i].SetActive(false);
        }
        currentPanelIndex = 0;
    }

    public void OpenPanel()
    {
        ShowPanel(0);
    }
}
