using UnityEngine;

public class KeepInRatio : MonoBehaviour
{
	public Vector4 ratio;

	private Vector3 localPosition;

	private void Awake()
	{
		localPosition = base.transform.localPosition;
	}

	private void Update()
	{
		base.transform.localPosition = localPosition;
		if (base.transform.position.x < ratio.x)
		{
			Vector3 position = base.transform.position;
			position.x = ratio.x;
			base.transform.position = position;
		}
		if (base.transform.position.x > ratio.y)
		{
			Vector3 position2 = base.transform.position;
			position2.x = ratio.y;
			base.transform.position = position2;
		}
		if (base.transform.position.z > ratio.z)
		{
			Vector3 position3 = base.transform.position;
			position3.z = ratio.z;
			base.transform.position = position3;
		}
		if (base.transform.position.z < ratio.w)
		{
			Vector3 position4 = base.transform.position;
			position4.z = ratio.w;
			base.transform.position = position4;
		}
	}
}
