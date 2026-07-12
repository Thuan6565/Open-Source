using UnityEngine;

public class Fog : MonoBehaviour
{
	public Transform player;

	public float visibleDistance = 60f;

	public float hideDistance = 65f;

	private SpriteRenderer sr;

	private void Start()
	{
		sr = GetComponent<SpriteRenderer>();
	}

	private void Update()
	{
		float num = Vector3.Distance(base.transform.position, player.position);
		Color color = sr.color;
		if (num <= visibleDistance)
		{
			color.a = 1f;
		}
		else if (num >= hideDistance)
		{
			color.a = 0f;
		}
		else
		{
			color.a = Mathf.InverseLerp(hideDistance, visibleDistance, num);
		}
		sr.color = color;
	}
}
