using UnityEngine;

public class ForceTransform : MonoBehaviour
{
	public bool usePosition;

	public bool useRotation;

	public bool useScale;

	private Vector3 orgPos;

	private Vector3 orgRot;

	private Vector3 orgScale;

	private void Awake()
	{
		if (usePosition)
		{
			orgPos = base.transform.localPosition;
		}
		if (useRotation)
		{
			orgRot = base.transform.localEulerAngles;
		}
		if (useScale)
		{
			orgScale = base.transform.localScale;
		}
	}

	private void LateUpdate()
	{
		if (usePosition)
		{
			base.transform.localPosition = orgPos;
		}
		if (useRotation)
		{
			base.transform.localEulerAngles = orgRot;
		}
		if (useScale)
		{
			base.transform.localScale = orgScale;
		}
	}
}
