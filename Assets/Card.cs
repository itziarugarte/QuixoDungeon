using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Card : MonoBehaviour
{
    private Animator animator;
    private bool isFlipped = false;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnMouseDown()
    {
        FlipCard();
    }

    public void FlipCard()
    {
        if (!isFlipped)
        {
            animator.Play("CardFlip");
            isFlipped = true;
        }
        else
        {
            
            isFlipped = false;
        }
    }

    public void OnFlipComplete()
    {
    // Example of what might happen after a card flip
    Debug.Log("Card flip complete. Implement further actions here.");

    }

}
