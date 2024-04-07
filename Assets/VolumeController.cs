using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    public AudioSource audioSource;
    public Slider musicSlider; 

    void Start()
    {
        if (audioSource != null && musicSlider != null)
        {
            if (PlayerPrefs.HasKey("MusicVolume"))
            {
                float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
                musicSlider.value = savedVolume;
                audioSource.volume = musicSlider.value;
            }
            else
            {
                audioSource.volume = 0.5f;
                musicSlider.value = 0.5f;
            }
        }
        else
        {
            Debug.LogError("VolumeController: AudioSource or Music Slider is not assigned.");
        }
    }

    public void SetVolume()
    {
        Debug.Log("Current Slider Value: " + musicSlider.value); // This will show the current slider value in the console.
        if (musicSlider != null && audioSource != null)
        {
            audioSource.volume = musicSlider.value;
            Debug.Log("Audio Source Volume Set To: " + audioSource.volume); // This confirms the volume is being set.
        }
        else
        {
            Debug.LogWarning("VolumeController: Missing component references.");
        }
        PlayerPrefs.SetFloat("MusicVolume", musicSlider.value);
        PlayerPrefs.Save();
    }

}
