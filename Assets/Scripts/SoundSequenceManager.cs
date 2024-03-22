using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundSequenceManager : MonoBehaviour
{
    public AudioClip[] soundClips; // Array to hold your sound clips
    private AudioSource audioSource; // The audio source component
    public float delayBetweenSounds = 1.0f; // Delay between sounds
    public float volume = 0.5f; // Volume of the sound clips, set to half

    void Start()
    {
        audioSource = GetComponent<AudioSource>(); 
        StartCoroutine(PlaySoundSequence()); // Start the sound sequence
    }

    IEnumerator PlaySoundSequence()
    {
        while (true) // Loop indefinitely
        {
            foreach (AudioClip clip in soundClips) // Iterate through each sound clip
            {
                audioSource.clip = clip; 
                audioSource.volume = volume; 
                audioSource.Play(); 
                yield return new WaitForSeconds(clip.length + delayBetweenSounds); // Wait for the clip to finish and add a delay
            }
        }
    }
}
