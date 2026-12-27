using System;
using UnityEngine;

[Serializable]
public class FurForce : MonoBehaviour
{
	public float smoothing;

	private Vector3 forceSmoothed;

	private Vector3 forceLocalSmoothed;

	public bool addRigidbodyForce;

	public float rigidbodyForceFactor;

	public bool addGravityToForce;

	public float gravityFactor;

	public bool addWindForce;

	public Vector3 windForceFactor;

	public float windForceSpeed;

	private Vector3 perlinrandom;

	private Vector3 localDir;

	public FurForce()
	{
		smoothing = 10f;
		rigidbodyForceFactor = 1f;
		gravityFactor = 0.1f;
		windForceFactor = new Vector3(1f, 1f, 1f);
		windForceSpeed = 1f;
	}

	public virtual void Awake()
	{
		perlinrandom = new Vector3(UnityEngine.Random.Range(0f, 65535f), UnityEngine.Random.Range(0f, 65535f), UnityEngine.Random.Range(0f, 65535f));
	}

	public virtual void Update()
	{
		Vector3 vector = Vector3.zero;
		Vector3 zero = Vector3.zero;
		if (addRigidbodyForce && (bool)GetComponent<Rigidbody>())
		{
			vector = -GetComponent<Rigidbody>().velocity * rigidbodyForceFactor;
		}
		if (addGravityToForce)
		{
			vector += Physics.gravity * gravityFactor;
		}
		if (addWindForce)
		{
			vector += Vector3.Scale(Noise(windForceSpeed), windForceFactor);
		}
		vector = Vector3.ClampMagnitude(vector, 1f);
		forceSmoothed = Vector3.Lerp(forceSmoothed, vector, Time.deltaTime * smoothing);
		GetComponent<Renderer>().material.SetVector("_ForceGlobal", forceSmoothed);
	}

	public virtual Vector3 Noise(float speed)
	{
		float t = Mathf.PerlinNoise(perlinrandom.x, Time.time * speed);
		float x = Mathf.Lerp(-1f, 1f, t);
		float t2 = Mathf.PerlinNoise(perlinrandom.y, Time.time * speed);
		float y = Mathf.Lerp(-1f, 1f, t2);
		float t3 = Mathf.PerlinNoise(perlinrandom.z, Time.time * speed);
		float z = Mathf.Lerp(-1f, 1f, t3);
		return new Vector3(x, y, z);
	}

	public virtual void Main()
	{
	}
}
