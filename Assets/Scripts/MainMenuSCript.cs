using UnityEngine;
using UnityEngine.SceneManagement; // Required for loading scenes

public class MainMenuSCript : MonoBehaviour
{
    // Call this function for UI Buttons
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

}