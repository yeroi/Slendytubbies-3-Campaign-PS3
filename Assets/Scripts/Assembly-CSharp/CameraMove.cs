using UnityEngine;

public class CameraMove : MonoBehaviour
{
	public float speed = 1f;

	private void Update()
	{
		Vector3 position = base.transform.position;
		position.x += speed;
		base.transform.position = position;
	}
}
