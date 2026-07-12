using UnityEngine;
using UnityEngine.SceneManagement;

public class VuiScript : MonoBehaviour
{
    public string sceneName;
    public GameControllerScript gc;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPrefs.SetString("CurrentMode", "triple");
            SceneManager.LoadScene(sceneName);
        }
    }
}