using TranslatorSystem;
using UnityEngine;
using UnityEngine.UI;

public class TranslateText : MonoBehaviour
{
	public string fileName = "Campaign";

	public int ID = 1;

	private void OnEnable()
	{
		Translator translator = new Translator();
		if (PlayerPrefs.GetInt("Language") > 0)
		{
			GetComponent<Text>().text = translator.Translate(ID, fileName);
		}
	}
}
