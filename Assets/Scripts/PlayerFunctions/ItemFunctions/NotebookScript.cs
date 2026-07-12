using System.Collections;
using TMPro;
using UnityEngine;

public class NotebookScript : MonoBehaviour
{
	public GameObject canvas;

	public TextMeshProUGUI text;

	public TextMeshProUGUI text2;

	public TextMeshProUGUI text3;

	public TextMeshProUGUI text4;

	public TextMeshProUGUI text5;

	public TextMeshProUGUI text6;

	public float openingDistance;

	public GameControllerScript gc;

	public BaldiScript bsc;

	public float respawnTime;

	public bool up;

	public Transform player;

	public GameObject learningGame;

	public AudioClip sound1;

	public AudioClip sound2;

	public AudioClip sound3;

	public AudioClip sound4;

	public AudioClip sound5;

	public AudioClip sound6;

	public AudioSource audioDevice;

	public AudioSource audioDevice2;

	public AudioSource audioDevice3;

	public AudioSource audioDevice4;

	public AudioSource audioDevice5;

	public AudioSource audioDevice6;

	private void Start()
	{
		up = true;
	}

	private void Update()
	{
		if (gc.mode == "endless")
		{
			if (respawnTime > 0f)
			{
				if ((base.transform.position - player.position).magnitude > 60f)
				{
					respawnTime -= Time.deltaTime;
				}
			}
			else if (!up)
			{
				base.transform.position = new Vector3(base.transform.position.x, 4f, base.transform.position.z);
				up = true;
				audioDevice.Play();
			}
		}
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Interact) && Time.timeScale != 0f && Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo) && ((hitInfo.transform.tag == "Notebook") & (Vector3.Distance(player.position, base.transform.position) < openingDistance)))
		{
			base.transform.position = new Vector3(base.transform.position.x, -20f, base.transform.position.z);
			up = false;
			respawnTime = 0f;
			gc.CollectNotebook();
			StartCoroutine(ShowTextAnim());
			Debug.Log(GetComponent<AudioSource>().clip);
			audioDevice.PlayOneShot(GetComponent<AudioSource>().clip, 5f);
			if (gc.notebooks >= 3 && !gc.spoopMode)
			{
				gc.ActivateSpoopMode();
				bsc.GetAngry(9999f);
			}
		}
	}

	private IEnumerator ShowTextAnim()
	{
		canvas.SetActive(value: true);
		Debug.Log("Mode = " + gc.mode);
		if (gc.mode == "triple")
		{
			StartCoroutine(FadeText(text2, 1f));
			StartCoroutine(FadeText(text3, 1f));
			StartCoroutine(FadeText(text4, 1f));
			StartCoroutine(FadeText(text5, 1f));
			StartCoroutine(FadeText(text6, 1f));
			audioDevice.PlayOneShot(sound1);
			audioDevice2.PlayOneShot(sound2);
			audioDevice3.PlayOneShot(sound3);
			audioDevice4.PlayOneShot(sound4);
			audioDevice5.PlayOneShot(sound5);
			audioDevice6.PlayOneShot(sound6);
		}
		StartCoroutine(FadeText(text, 0.5f));
		yield return new WaitForSeconds(2f);
		canvas.SetActive(value: false);
	}

	private IEnumerator FadeText(TextMeshProUGUI txt, float duration)
	{
		txt.gameObject.SetActive(value: true);
		Color c = txt.color;
		c.a = 1f;
		txt.color = c;
		float t = 0f;
		while (t < duration)
		{
			t += Time.deltaTime;
			c.a = Mathf.Lerp(1f, 0f, t / duration);
			txt.color = c;
			yield return null;
		}
		txt.gameObject.SetActive(value: false);
		c.a = 1f;
		txt.color = c;
	}
}
