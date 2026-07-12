using UnityEngine;

public class RandomSound : MonoBehaviour
{
    public AudioClip sound;
    public AudioSource audioSource;

    private float timer;

    void Start()
    {
        float[] times = { 30f, 70f, 80f, 67f, 180f, 130f, 45f, 89f, 30f };

        timer = times[Random.Range(0, times.Length)];

        Debug.Log("Random timer: " + timer + " seconds");
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f )
        {
            audioSource.PlayOneShot(sound ,5f);
            enabled = false; 
        }
    }
}