using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundLooper : MonoBehaviour
{
    public AudioSource audioSource1;
    public AudioSource audioSource2;
    public float intervalSeconds = 5; // Time between each sound play, adjust as needed

    private float timer1 = 0;
    private float timer2 = 0;
    private bool isPlaying1 = false;
    private bool isPlaying2 = false;

    void Update()
    {
        timer1 += Time.deltaTime;
        timer2 += Time.deltaTime;

        // Check if it's time to play the first sound
        if (timer1 >= intervalSeconds && !isPlaying1)
        {
            audioSource1.Play();
            isPlaying1 = true; // Prevents playing again until reset
            timer1 = 0; // Reset timer
        }

        // Check if it's time to play the second sound
        if (timer2 >= intervalSeconds * 2 && !isPlaying2) // Note: Adjust the multiplier for different intervals
        {
            audioSource2.Play();
            isPlaying2 = true; // Prevents playing again until reset
            timer2 = 0; // Reset timer
        }

        // Reset flags if audio finished playing (optional, depending on your needs)
        if (!audioSource1.isPlaying)
        {
            isPlaying1 = false;
        }
        if (!audioSource2.isPlaying)
        {
            isPlaying2 = false;
        }
    }
}
