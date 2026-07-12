using UnityEngine;
using UnityEngine.UI;

public class FadeBaldi : MonoBehaviour
{
    public Transform player;
    public Transform baldi;

    public GameControllerScript gc;
    public Image warningImage;

    public float maxDistance = 150f;
    public float fadeSpeed = 15f;

    private void Update()
    {
        if (!gc.spoopMode)
        {
            Color color = warningImage.color;
            color.a = 0f;
            warningImage.color = color;
            return;
        }

        float distance = Vector3.Distance(player.position, baldi.position);

        float targetAlpha = 1f - Mathf.Clamp01(distance / maxDistance);

        Color color2 = warningImage.color;
        color2.a = Mathf.Lerp(color2.a, targetAlpha, Time.deltaTime * fadeSpeed);
        warningImage.color = color2;
    }
}