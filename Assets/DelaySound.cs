using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelaySound : MonoBehaviour
{
    public AudioSource audioSource; // Reference to the audio source
    public float delay = 1.0f; // Delay in seconds before the sound starts playing

    // Function to play the sound with a delay
    public void PlaySoundWithDelay()
    {
        StartCoroutine(DelayedSoundStart());
    }

    IEnumerator DelayedSoundStart()
    {
        yield return new WaitForSeconds(delay); // Wait for the specified delay
        if(audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}
