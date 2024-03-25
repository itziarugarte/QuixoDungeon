using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegisterWithVolumeController : MonoBehaviour
{
    void Start()
    {
        SoundEffectsVolumeController volumeController = FindObjectOfType<SoundEffectsVolumeController>();
        if (volumeController != null)
        {
            volumeController.RegisterAudioSource(GetComponent<AudioSource>());
        }
    }
}
