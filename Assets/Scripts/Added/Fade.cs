using System.Collections;
using TMPro;
using UnityEngine;

public class Fade : MonoBehaviour
{
	public TextMeshProUGUI textObject;

	public float secon;

	private void Start()
	{
		Color color = textObject.color;
		color.a = 0f;
		textObject.color = color;
		StartCoroutine(FadeIn());
	}

	private IEnumerator FadeIn()
	{
		yield return new WaitForSeconds(secon);
		float duration = 2f;
		float t = 0f;
		while (t < duration)
		{
			t += Time.deltaTime;
			Color color = textObject.color;
			color.a = Mathf.Lerp(0f, 1f, t / duration);
			textObject.color = color;
			yield return null;
		}
		Color color2 = textObject.color;
		color2.a = 1f;
		textObject.color = color2;
	}
}
