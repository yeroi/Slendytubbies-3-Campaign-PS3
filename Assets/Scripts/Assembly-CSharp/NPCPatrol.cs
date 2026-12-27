using UnityEngine;


public class NPCPatrol : MonoBehaviour
{
	public GameObject[] waypoints;

	public int curPoint;

	public Transform target;

	public NavMeshAgent nma;

	public bool skipAnimFrame;

	public Animation model;

	public bool hideModel;

	private void Awake()
	{
		if (hideModel)
		{
			model.gameObject.SetActive(false);
		}
	}

	private void Start()
	{
		if (skipAnimFrame)
		{
			float time = Random.Range(0f, model.clip.length);
			model["skintubby_moving"].time = time;
		}
	}

	private void Update()
	{
		if (Vector3.Distance(base.transform.position, waypoints[curPoint].transform.position) < 1f)
		{
			if (curPoint != waypoints.Length - 1)
			{
				curPoint++;
			}
			else
			{
				curPoint = 0;
			}
		}
		nma.SetDestination(waypoints[curPoint].transform.position);
		if (hideModel)
		{
			base.enabled = false;
		}
	}
}
