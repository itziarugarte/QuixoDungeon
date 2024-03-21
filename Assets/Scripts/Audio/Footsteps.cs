using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Footsteps : MonoBehaviour
{
    
    public AudioClip footstepSound1; 
    public AudioClip footstepSound2; 
    public float footstepInterval = 0.5f; // Time between steps

    private AudioSource audioSource;
    private float timer;

    void Start()
    {
        // Initialize AudioSource component attached to the same GameObject
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) // If there's no AudioSource component, add one.
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.volume = 1.0f; 
        timer = footstepInterval; 
    }

    void Update()
    {
        
        if (true)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                PlayFootstepSound();
                // Reset timer to footstep interval
                timer = footstepInterval;
            }
        }
    }

    void PlayFootstepSound()
    {
        // Alternate between footstep sounds
        AudioClip clip = (audioSource.clip == footstepSound1) ? footstepSound2 : footstepSound1;
        audioSource.PlayOneShot(clip);
    }
}
