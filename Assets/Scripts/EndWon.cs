using UnityEngine;
using UnityEngine.SceneManagement;

public class EndWon : MonoBehaviour
{
	private float delay;

	private void Start()
	{
		PlayerPrefs.SetInt("HardUnlocked", 1);
		PlayerPrefs.Save();
		delay = 145f;
	}

	private void Update()
	{
		delay -= Time.deltaTime;
		if (delay <= 0f)
		{
			SceneManager.LoadSceneAsync("MainMenu");
		}
	}
}
