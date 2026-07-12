using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
	public void StartGame()
	{
		if (currentMode == StartButton.Mode.Story)
		{
			PlayerPrefs.SetString("CurrentMode", "story");
		}
		else
		{
			PlayerPrefs.SetString("CurrentMode", "hard");
		}
		if (currentMode == StartButton.Mode.Motor)
		{
			PlayerPrefs.SetString("CurrentMode", "motor");
		}
		if (currentMode == StartButton.Mode.Triple)
		{
			PlayerPrefs.SetString("CurrentMode", "triple");
		}
		SceneManager.LoadSceneAsync(LoadScene);
	}
	public StartButton.Mode currentMode;
	public enum Mode
	{
		Story,
		Hard,
		Motor,
		Triple
	}
	public string LoadScene;
}
