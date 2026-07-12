using UnityEngine;
using UnityEngine.UI;

public class HardModeUnlock : MonoBehaviour
{
	public Button hardButton;

	public GameObject hardLockImage;

	private void Start()
	{
		if (PlayerPrefs.GetInt("HardUnlocked", 0) == 1)
		{
			hardButton.interactable = true;
			hardLockImage.SetActive(value: false);
		}
		else
		{
			hardButton.interactable = false;
			hardLockImage.SetActive(value: true);
		}
	}
}
