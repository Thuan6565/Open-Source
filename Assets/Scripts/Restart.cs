using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Restart : MonoBehaviour
{
    public void RestartGame()
    {
        PlayerPrefs.SetString("CurrentMode", "story");
        UnityEngine.SceneManagement.SceneManager.LoadScene("School");
    }
}
