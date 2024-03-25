using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundEffectsVolumeController : MonoBehaviour
{
    public AudioSource[] soundEffectSources; 
    public Slider soundEffectsSlider; 

    void Start()
    {
        // Load the saved volume if it exists, otherwise default to 0.5
        float savedVolume = PlayerPrefs.GetFloat("SoundEffectsVolume", 0.5f);
        soundEffectsSlider.value = savedVolume;

        SetVolume();
    }

    public void SetVolume()
    {
        foreach (var source in soundEffectSources)
        {
            if (source != null)
            {
                source.volume = soundEffectsSlider.value;
            }
        }
        
        PlayerPrefs.SetFloat("SoundEffectsVolume", soundEffectsSlider.value);
    }
}
