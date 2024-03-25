using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundEffectsVolumeController : MonoBehaviour
{
    public Slider soundEffectsSlider;
    private List<AudioSource> registeredSources = new List<AudioSource>();

    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("SoundEffectsVolume", 0.5f);
        soundEffectsSlider.value = savedVolume;
        SetVolume(); // Apply this volume to already registered sources
    }

    public void SetVolume()
    {
        foreach (AudioSource source in registeredSources)
        {
            if (source != null)
            {
                source.volume = soundEffectsSlider.value;
            }
        }
        PlayerPrefs.SetFloat("SoundEffectsVolume", soundEffectsSlider.value);
    }

    public void RegisterAudioSource(AudioSource source)
    {
        if (source != null && !registeredSources.Contains(source))
        {
            registeredSources.Add(source);
            source.volume = soundEffectsSlider.value; // Apply current volume setting
        }
    }

    public void UnregisterAudioSource(AudioSource source)
    {
        if (source != null && registeredSources.Contains(source))
        {
            registeredSources.Remove(source);
        }
    }
}
