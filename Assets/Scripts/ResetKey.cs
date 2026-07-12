using UnityEngine;

public class ResetKey : MonoBehaviour
{
    private void Awake()
    {
        PlayerPrefs.SetInt("HardUnlocked", 0);
        PlayerPrefs.SetInt("HardSecond", 0);
        PlayerPrefs.SetInt("TripleUnlocked", 0);
        PlayerPrefs.SetInt("MotorUnlocked", 0);

        PlayerPrefs.Save();

        Debug.Log("All unlock keys reset");
    }
}