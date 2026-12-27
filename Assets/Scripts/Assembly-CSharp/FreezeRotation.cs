using UnityEngine;

public class FreezeRotation : MonoBehaviour
{
	public bool getRot;

	public Quaternion rot;

	private void Awake()
	{
		if (getRot)
		{
			rot = base.transform.rotation;
		}
	}

	private void Update()
	{
		base.transform.rotation = rot;
	}
}
