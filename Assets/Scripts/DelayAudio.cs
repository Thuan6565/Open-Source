using UnityEngine;

public class DelaySound : MonoBehaviour
{
    public AudioClip sound; 
    public float timer = 5f; 

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (sound != null)
        {
            Invoke(nameof(PlaySound), timer);
        }
    }

    void PlaySound()
    {
        audioSource.PlayOneShot(sound);
    }
}