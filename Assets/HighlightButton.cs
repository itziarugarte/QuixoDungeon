using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HighlightButton : MonoBehaviour
{
    public Button button;
    public Color highlightColor;
    private Color normalColor;
    private ColorBlock cb;
    void Start()
    {
        cb = button.colors;
        normalColor = cb.selectedColor;
    }

    public void HighlightWhenOver()
    {
        cb.selectedColor = highlightColor;
        button.colors = cb;
    }

    public void NormalColorWhenLeaves()
    {
        cb.selectedColor = normalColor;
        button.colors = cb;
    }
}
