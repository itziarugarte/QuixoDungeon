using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CardAdvanced : MonoBehaviour
{
    private Animator animator;
    private bool isFlipped = false;
    public Button button;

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
            StartCoroutine(HideButton());
            // Begin the coroutine to load the scene after a delay
            StartCoroutine(LoadGameSceneAfterDelay(4)); // Adjust delay as needed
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
        ChooseCharacter.navigationType = ChooseCharacter.NavigationType.AdvancedMode;
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("ChooseCharacter");
    }

    public IEnumerator HideButton()
    {
        yield return new WaitForSeconds((float)1.1);
        button.gameObject.SetActive(false);
    }
}