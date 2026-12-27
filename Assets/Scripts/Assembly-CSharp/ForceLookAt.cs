using UnityEngine;

public class ForceLookAt : MonoBehaviour
{
	public Transform lookAt;

	private void LateUpdate()
	{
		base.transform.LookAt(lookAt);
		base.transform.localEulerAngles = new Vector3(0f - base.transform.localEulerAngles.x, -180f, -90f);
	}
}
