using System;
using UnityEngine;

[Serializable]
public class Rotate : MonoBehaviour
{
	public Vector3 speed;

	public virtual void Start()
	{
		transform.Rotate(speed * UnityEngine.Random.Range(0f, 1f));
	}

	public virtual void Update()
	{
		transform.Rotate(speed * Time.deltaTime);
	}

	public virtual void Main()
	{
	}
}
