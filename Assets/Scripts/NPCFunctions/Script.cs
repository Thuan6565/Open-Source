using UnityEngine;

public class Script : MonoBehaviour
{
	private void Start()
    {
		if (sprite != null && sprite.gameObject.activeInHierarchy)
		{
			PlayerPrefs.SetInt("MotorUnlocked", 1);
            PlayerPrefs.Save();
			UnityEngine.Debug.Log("Motor Unlocked.");
		}
		else
		{
			PlayerPrefs.SetInt("TripleUnlocked", 1);
            PlayerPrefs.Save();
		    UnityEngine.Debug.Log("Triple Unlocked.");
			UnityEngine.Debug.Log("Sprite is not active in the hierarchy.");
		}
    }
	private void Update()
	{
		if (!audioDevice.isPlaying & played)
		{
			Application.Quit();
			Debug.Log("The game is closed.");
		}
	}
	private void OnTriggerEnter(Collider other)
	{
		if (other.name == "Player" & !played)
		{
			audioDevice.Play();
			played = true;
		}
	}
	public AudioSource audioDevice;
	private bool played;
	public Transform sprite;
}
