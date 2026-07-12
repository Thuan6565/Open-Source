using UnityEngine;

public class BsodaSparyScript : MonoBehaviour
{
	public float speed;

	private float lifeSpan;

	private Rigidbody rb;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		rb.velocity = base.transform.forward * speed;
		lifeSpan = 30f;
	}

	private void Update()
	{
		rb.velocity = base.transform.forward * speed;
		Collider[] array = Physics.OverlapSphere(base.transform.position, 2.5f);
		for (int i = 0; i < array.Length; i++)
		{
			BaldiScript component = array[i].GetComponent<BaldiScript>();
			if (component != null)
			{
				component.inBsoda = true;
				component.bsodaTimer = 0.5f;
			}
		}
		lifeSpan -= Time.deltaTime;
		if (lifeSpan < 0f)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
