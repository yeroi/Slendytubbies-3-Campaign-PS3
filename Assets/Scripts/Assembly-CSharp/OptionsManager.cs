using System.Collections.Generic;
using System.Linq;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
	public Dropdown qualitySettings;

	public Dropdown textureQuality;

	public Dropdown antialiasing;

	public Dropdown anisotropicTextures;

	public Dropdown vsync;

	public Slider mouseSensitivity;

	private List<QualityData> currentQualities = new List<QualityData>();

	private void Start()
	{
		GetGlobalSettings();
		SetQualitySettingsInOptions();
		qualitySettings.value = QualitySettings.GetQualityLevel();
		mouseSensitivity.value = ObscuredPrefs.GetInt("Mouse");
	}

	public void SetSensitivity()
	{
		ObscuredPrefs.SetInt("Mouse", (int)mouseSensitivity.value);
	}

	public void SetGlobalValues()
	{
		QualityData qualityData = currentQualities[qualitySettings.value];
		textureQuality.value = qualityData.textureQuality;
		antialiasing.value = (int)qualityData.antialiasingValues;
		anisotropicTextures.value = qualityData.anisotropic;
		vsync.value = qualityData.vsync;
	}

	public void GetGlobalSettings()
	{
		int qualityLevel = QualitySettings.GetQualityLevel();
		for (int i = 0; i < QualitySettings.names.Length; i++)
		{
			QualitySettings.SetQualityLevel(i, false);
			currentQualities.Add(new QualityData
			{
				QualityLevelName = QualitySettings.names[QualitySettings.GetQualityLevel()],
				antialiasingValues = (AntialiasingValues)QualitySettings.antiAliasing,
				anisotropic = (int)QualitySettings.anisotropicFiltering,
				textureQuality = QualitySettings.masterTextureLimit,
				vsync = QualitySettings.vSyncCount
			});
		}
	}

	private void SetQualitySettingsInOptions()
	{
		qualitySettings.ClearOptions();
		qualitySettings.AddOptions(QualitySettings.names.ToList());
	}

	private void SetQualityCount()
	{
		QualitySettings.SetQualityLevel(qualitySettings.value);
	}

	private void SetTextureQuality()
	{
		QualitySettings.masterTextureLimit = textureQuality.value;
	}

	private void SetAntialiasingLevel()
	{
		if (antialiasing.value == 3)
		{
			QualitySettings.antiAliasing = 8;
		}
		else
		{
			QualitySettings.antiAliasing = antialiasing.value * 2;
		}
	}

	private void SetAnisotropicTextures()
	{
		QualitySettings.anisotropicFiltering = (AnisotropicFiltering)anisotropicTextures.value;
	}

	private void SetVsync()
	{
		QualitySettings.vSyncCount = vsync.value;
	}

	public void ApplySettings()
	{
		SetQualityCount();
	}
}
