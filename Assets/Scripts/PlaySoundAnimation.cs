using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySoundAnimation : MonoBehaviour
{
    public string animationName; // Name of the animation to check for
    public AudioClip soundToPlay; // The sound clip to play
    public float volume = 0.5f; // Volume control, default is set to 0.5
    private Animator animator;
    private AudioSource audioSource;
    private bool soundPlayed = false; // Sound is only played once per animation

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Register this AudioSource with the SoundEffectsVolumeController
        SoundEffectsVolumeController volumeController = FindObjectOfType<SoundEffectsVolumeController>();
        if (volumeController != null)
        {
            volumeController.RegisterAudioSource(audioSource);
        }
    }

    void Update()
    {
        // Check if the specified animation is playing and the sound has not been played yet
        if (animator.GetCurrentAnimatorStateInfo(0).IsName(animationName) && !soundPlayed)
        {
            audioSource.PlayOneShot(soundToPlay, volume);
            soundPlayed = true;
        }
        // Reset soundPlayed if the animation is not playing, allowing it to be played again next time
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(animationName))
        {
            soundPlayed = false;
        }
    }
}
