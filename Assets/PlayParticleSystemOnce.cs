using UnityEngine;
using System.Collections;

public class PlayParticleSystemOnce : MonoBehaviour
{
    private ParticleSystem particleSystem;

    void Awake()
    {
        // Get the Particle System component
        particleSystem = GetComponent<ParticleSystem>();
    }

    void Start()
    {
        // Play the particle system on start
        particleSystem.Play();

        // Start coroutine to check if the particle system has stopped
        StartCoroutine(CheckIfStopped());
    }

    IEnumerator CheckIfStopped()
    {
        // Wait until the particle system stops playing
        while (particleSystem.isPlaying)
        {
            yield return null;
        }

        // Optional: Destroy the GameObject to clean up
        Destroy(gameObject);
    }
}