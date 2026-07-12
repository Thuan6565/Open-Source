using UnityEngine;
using UnityEngine.AI;

public class BaldiScript : MonoBehaviour
{
	public float angerDelay = 3f;

	private float angerTimer;
    
	private bool canChase;
    private float chaseDelayTimer;

	public AudioClip angrySound;

	public bool inBsoda;

	public float bsodaTimer;

	public Vector3 bsodaVelocity;

	private float angrySoundTimer;

	public float baseSpeed = 25f;

	public float speedPerNotebook = 19f;

	public bool db;

	public float baseTime;

	private GameControllerScript gc;

	public float speed;

	public float timeToMove;

	public float baldiAnger;

	public float baldiTempAnger;

	public float baldiWait;

	public float baldiSpeedScale;

	private float moveFrames;

	private float currentPriority;

	public bool antiHearing;

	public float antiHearingTime;

	public float vibrationDistance;

	public float angerRate;

	public float angerRateRate;

	public float angerFrequency;

	public float timeToAnger;

	public bool endless;

	public Transform player;

	public Transform wanderTarget;

	public AILocationSelectorScript wanderer;

	private AudioSource baldiAudio;

	public AudioClip slap;

	public Animator baldiAnimator;

	public float coolDown;

	private Vector3 previous;

	private bool rumble;

	private NavMeshAgent agent;

	private void Start()
	{
		gc = Object.FindObjectOfType<GameControllerScript>();
		baldiAudio = GetComponent<AudioSource>();
		agent = GetComponent<NavMeshAgent>();
		canChase = false;
        chaseDelayTimer = 0f;
		timeToMove = baseTime;
		if (PlayerPrefs.GetInt("Rumble") == 1)
		{
			rumble = true;
		}
	}

	private void Update()
	{
		if ((gc.spoopMode && gc.mode == "story") || gc.mode == "triple")
		{
			angrySoundTimer -= Time.deltaTime;
			float num = 0.05f - baldiAnger * 0.02f;
			if (num < 0.05f)
			{
				num = 0.05f;
			}
			if (angrySoundTimer <= 0f)
			{
				baldiAudio.PlayOneShot(angrySound);
				angrySoundTimer = num;
			}
		}
		if (bsodaTimer > 0f)
		{
			bsodaTimer -= Time.deltaTime;
			inBsoda = true;
		}
		else
		{
			inBsoda = false;
		}
		if (inBsoda)
		{
			agent.isStopped = true;
			return;
		}
		agent.isStopped = false;
		if (coolDown > 0f)
		{
			coolDown -= Time.deltaTime;
		}
		if (baldiTempAnger > 0f)
		{
			baldiTempAnger -= 0.02f * Time.deltaTime;
		}
		else
		{
			baldiTempAnger = 0f;
		}
		if (antiHearingTime > 0f)
		{
			antiHearingTime -= Time.deltaTime;
		}
		else
		{
			antiHearing = false;
		}
		if (endless)
		{
			if (timeToAnger > 0f)
			{
				timeToAnger -= Time.deltaTime;
			}
			else
			{
				timeToAnger = angerFrequency;
				angerTimer = angerDelay;
				angerRate += angerRateRate;
			}
			if (angerTimer > 0f)
			{
				angerTimer -= Time.deltaTime;
			}
			else
			{
				GetAngry(angerRate);
			}
		}
		if (gc != null && (gc.mode == "story" || gc.mode == "triple" || gc.mode == "motor" || gc.mode == "hard"))
{
    
    if (gc.spoopMode && !canChase)
    {
        chaseDelayTimer += Time.deltaTime;

        agent.isStopped = true;

        if (chaseDelayTimer >= 2.5f)
        {
            canChase = true;
            agent.isStopped = false;
        }
    }

    if (canChase)
    {
        agent.SetDestination(player.position);
        agent.speed = baseSpeed + (float)Mathf.Max(0, gc.notebooks - 2) * speedPerNotebook;
    }
}
	}

	public void ApplyBsoda(Vector3 velocity)
	{
		inBsoda = true;
		bsodaTimer = 0.5f;
		agent.isStopped = true;
	}

	private void FixedUpdate()
	{
		Vector3 direction = player.position - base.transform.position;
		if (Physics.Raycast(base.transform.position + Vector3.up * 2f, direction, out var hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) & (hitInfo.transform.tag == "Player"))
		{
			db = true;
			TargetPlayer();
		}
		else
		{
			db = false;
		}
	}

	private void Wander()
	{
		wanderer.GetNewTarget();
		agent.SetDestination(wanderTarget.position);
		coolDown = 1f;
		currentPriority = 0f;
	}

	public void TargetPlayer()
	{
		agent.SetDestination(player.position);
		coolDown = 1f;
		currentPriority = 0f;
	}

	private void Move()
	{
		agent.SetDestination(player.position);
		timeToMove = baldiWait - baldiTempAnger;
		previous = base.transform.position;
	}

	public void GetAngry(float value)
	{
		baldiAnger += value;
		if (baldiAnger < 0.5f)
		{
			baldiAnger = 0.5f;
		}
		baldiWait = -3f * baldiAnger / (baldiAnger + 2f / baldiSpeedScale) + 3f;
	}

	public void GetTempAngry(float value)
	{
		baldiTempAnger += value;
	}

	public void Hear(Vector3 soundLocation, float priority)
	{
		if (!antiHearing && priority >= currentPriority)
		{
			agent.SetDestination(soundLocation);
			currentPriority = priority;
		}
	}

	public void ActivateAntiHearing(float t)
	{
		Wander();
		antiHearing = true;
		antiHearingTime = t;
	}
}
