using UnityEngine;
using UnityEngine.UI;

public class BaldiWarning : MonoBehaviour
{
	public Transform player;

	public Transform baldi;

	public AudioClip running;

	private AudioSource audioSource;

	public BaldiScript bs;

	public GameControllerScript gc;

	public Image warningImage;

	public float maxDistance = 150f;

	public float fadeSpeed = 15f;

	private bool soundStarted;

	private void Start()
	{
		audioSource = GetComponent<AudioSource>();
		audioSource.clip = running;
		audioSource.loop = true;
		audioSource.spatialBlend = 0f;
	}

	private void Update()
	{
		if (!gc.spoopMode)
		{
			Color color = warningImage.color;
			color.a = 0f;
			warningImage.color = color;
			if (audioSource.isPlaying)
			{
				audioSource.Stop();
			}
			soundStarted = false;
			return;
		}
		if (gc.spoopMode && !audioSource.isPlaying)
		{
			audioSource.PlayOneShot(running, 5f);
		}
		float num = Vector3.Distance(player.position, baldi.position);
		float b = 1f - Mathf.Clamp01(num / maxDistance);
		Color color2 = warningImage.color;
		color2.a = Mathf.Lerp(color2.a, b, Time.deltaTime * fadeSpeed);
		warningImage.color = color2;
	}
}
