using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonScript : MonoBehaviour
{
	private float delay;
	public Object Obj;

	private void Start()
	{
		if (Obj != null)
		{
			UnityEngine.Debug.Log("You won the Hard Mode.");
			PlayerPrefs.SetInt("HardSecond", 1);
		    PlayerPrefs.Save();
		}
		else
		{
			UnityEngine.Debug.Log("You won the Story Mode.");
			PlayerPrefs.SetInt("HardUnlocked", 1);
		    PlayerPrefs.Save();
		}
		delay = 30f;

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
