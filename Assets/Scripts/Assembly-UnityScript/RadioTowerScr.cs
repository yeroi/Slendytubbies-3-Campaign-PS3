using System;
using UnityEngine;

[Serializable]
public class RadioTowerScr : MonoBehaviour
{
	public float BlinkSpeed;

	public float LightOnIntensity;

	public float LightOffIntensity;

	private float SecondsPassed;

	public RadioTowerScr()
	{
		BlinkSpeed = 1f;
		LightOnIntensity = 1f;
	}

	public virtual void Start()
	{
		GetComponent<Light>().intensity = LightOnIntensity;
	}

	public virtual void Update()
	{
		SecondsPassed += Time.deltaTime;
		if (GetComponent<Light>().intensity == LightOnIntensity && !(SecondsPassed < BlinkSpeed))
		{
			GetComponent<Light>().intensity = LightOffIntensity;
			SecondsPassed = 0f;
		}
		else if (GetComponent<Light>().intensity == LightOffIntensity && !(SecondsPassed < BlinkSpeed))
		{
			GetComponent<Light>().intensity = LightOnIntensity;
			SecondsPassed = 0f;
		}
	}

	public virtual void Main()
	{
	}
}
