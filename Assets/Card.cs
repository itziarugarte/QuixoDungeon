using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Card : MonoBehaviour
{
    private Animator animator;
    private bool isFlipped = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnMouseDown()
    {
        // Directly flip the card on mouse click, and start scene transition coroutine
        StartFlipAndLoadSequence();
    }

    public void StartFlipAndLoadSequence()
    {
        if (!isFlipped)
        {
            FlipCard();
            // Begin the coroutine to load the scene after a delay
            StartCoroutine(LoadGameSceneAfterDelay(5)); // Adjust delay as needed
        }
    }

    public void FlipCard()
    {
        // Ensures the card flips only if it hasn't already been flipped
        if (!isFlipped)
        {
            animator.SetTrigger("Flip"); 
            isFlipped = true;
        }
    }

    public void OnFlipComplete()
    {
        Debug.Log("Card flip complete.");
    }

    // Coroutine to load the scene after a specified delay
    public IEnumerator LoadGameSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("ChooseCharacter"); // Ensure this scene name matches your project
    }
}