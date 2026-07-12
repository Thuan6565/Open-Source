using UnityEngine;

public class Notebook9Random : MonoBehaviour
{
	public GameControllerScript gc;

	public Transform[] spawnPoints;

	private bool activated;

	private void Update()
	{
		if (!(gc == null) && spawnPoints != null && spawnPoints.Length != 0 && !activated && gc.notebooks >= 3)
		{
			MoveToRandomPoint();
			activated = true;
		}
	}

	private void MoveToRandomPoint()
	{
		int num = Random.Range(0, spawnPoints.Length);
		base.transform.position = spawnPoints[num].position;
	}
}
