using UnityEngine;

public class ThreeChase : MonoBehaviour
{
	public GameControllerScript gc;

	public BaldiScript baldi;

	public AudioClip chaseSound;

	private AudioSource audioSource;

	private float soundTimer;

	private void Start()
	{
		audioSource = GetComponent<AudioSource>();
		Debug.Log("AudioSource = " + audioSource);
		Debug.Log("ChaseSound = " + chaseSound);
	}

	private void Update()
	{
		Debug.Log("Mode = " + gc.mode);
		Debug.Log("DB = " + baldi.db);
		if (gc.mode != "hard")
		{
			return;
		}
		if (baldi.db)
		{
			soundTimer -= Time.deltaTime;
			float num = 0.05f;
			if (soundTimer <= 0f)
			{
				Debug.Log("PLAY");
				if (chaseSound != null)
				{
					audioSource.PlayOneShot(chaseSound);
				}
				else
				{
					Debug.LogError("CHASE SOUND IS NULL");
				}
				soundTimer = num;
			}
		}
		else
		{
			soundTimer = 0f;
		}
	}
}
