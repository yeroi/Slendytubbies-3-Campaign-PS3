using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	[Serializable]
	public class language
	{
		public string name;

		public Sprite icon;
	}

	public FadeScreen fadeScreen;

	public AudioSource music;

	public GameObject MenuItems;

	public GameObject continueButton;

	public Image languageButton;

	public GameObject zeoworksMessage;

	public List<language> languages;

	public GUISkin guiSkin;

	public Transform antiCheat;

	private bool firstTime;\r\n    private bool transitioning;

	private bool fadeMusic;

	private float timer;

	private bool showLanguageOptions;

	private void Awake()
	{
		if (!PlayerPrefs.HasKey("Language") || PlayerPrefs.GetInt("Language")<0 || PlayerPrefs.GetInt("Language")>=languages.Count)
		{
			LanguageOptions();
			firstTime = true;
			GetComponent<Splashes>().enabled = false;
		}
		else
		{
			languageButton.sprite = languages[PlayerPrefs.GetInt("Language")].icon;
		}
	}

	private void Start()
	{
		if (PlayerPrefs.HasKey("Chapter") || PlayerPrefs.GetString("Chapter") != string.Empty)
		{
			continueButton.SetActive(true);
		}
		if (GameObject.FindWithTag("AntiCheat") == null)
		{
			UnityEngine.Object.DontDestroyOnLoad(((Transform)UnityEngine.Object.Instantiate(antiCheat, base.transform.position, base.transform.rotation)).gameObject);
		}
	}

	int langIndex; bool langConfirm; float repeat;
    private void Update()
    {
        if(!transitioning && !PadPointer.Active && PadPointer.TriggerDown()){
            var es=UnityEngine.EventSystems.EventSystem.current;
            if(es && es.currentSelectedGameObject)
                UnityEngine.EventSystems.ExecuteEvents.Execute(es.currentSelectedGameObject,
                    new UnityEngine.EventSystems.BaseEventData(es),UnityEngine.EventSystems.ExecuteEvents.submitHandler);
        }
        if(showLanguageOptions&&languages.Count>0){
            float axis=Input.GetAxisRaw("Vertical");
            if(Mathf.Abs(axis)<.5f)repeat=0;
            else if(Time.unscaledTime>=repeat){langIndex=(langIndex+languages.Count+(axis<0?1:-1))%languages.Count;repeat=Time.unscaledTime+.26f;}
            langConfirm=Input.GetKeyDown(KeyCode.Joystick1Button0);
        }
		if (fadeMusic)
		{
			music.volume -= Time.deltaTime / 4f;
		}
		if (zeoworksMessage.activeSelf)
		{
			timer += 1f * Time.deltaTime;
			if (Input.anyKeyDown || timer > 10f)
			{
				zeoworksMessage.SetActive(false);
				MenuItems.SetActive(true);
				firstTime = false;
				GetComponent<Splashes>().enabled = true;
			}
		}
	}

	public void StartNewGame()
	{
		PlayerPrefs.SetString("Chapter", "Chapter 0_0");
		StartCoroutine(GoToLoading("Loading"));
	}

	public void ContinueGame()
	{
		StartCoroutine(GoToLoading("Loading"));
	}

	public void LoadChapter(string chapter)
	{
		PlayerPrefs.SetString("Chapter", chapter);
		StartCoroutine(GoToLoading("Loading"));
	}

	public void LoadCredits()
	{
		StartCoroutine(GoToLoading("Credits"));
	}

	public void LanguageOptions()
	{
		MenuItems.SetActive(false);
		showLanguageOptions = true;
	}

	public void SetLanguage(int id)
	{
		PlayerPrefs.SetInt("Language", id);
	}

	private IEnumerator GoToLoading(string sceneName)
	{
        if(transitioning)yield break;
        transitioning=true;
        Time.timeScale=1f;
        if(MenuItems)MenuItems.SetActive(false);
        fadeMusic=true;
        if(fadeScreen)fadeScreen.FadeIn();
        yield return new WaitForSecondsRealtime(4f);
        ChapterTransition.Load(sceneName);
	}

	public void QuitGame()
	{
		Application.Quit();
	}

	private void OnGUI()
	{
		if (!showLanguageOptions)
		{
			return;
		}
		GUI.skin = guiSkin;
		int num = Screen.height / 15;
		for (int i = 0; i < languages.Count; i++)
		{
			if ((langConfirm && i==langIndex)||PadPointer.Button(new Rect(0f, Screen.height - num * languages.Count + i * num - num, Screen.width, num), "<size=" + (float)num / 1.5f + ">" + (i==langIndex?">  ":"") + languages[i].name + "</size>"))
			{
				showLanguageOptions = false;
				PlayerPrefs.SetInt("Language", i);
				if (firstTime)
				{
					zeoworksMessage.SetActive(true);
				}
				else
				{
					MenuItems.SetActive(true);
				}
				languageButton.sprite = languages[i].icon;
			}
		}
	}
}
