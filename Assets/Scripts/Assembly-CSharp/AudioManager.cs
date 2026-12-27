using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class AudioManager : MonoBehaviour
{
	public Slider audioVolume;

	private void Awake()
	{
		AudioListener.volume = 1f;
	}

	private void SetListenerVolume()
	{
	}

	public void ApplySettings()
	{
		SetListenerVolume();
	}
}
