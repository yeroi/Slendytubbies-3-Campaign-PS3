using System;
using UnityEngine;

namespace AC
{
[Serializable]
public class ActionDisable : Action
{
	public GameObject myActivate;

	public ActionDisable()
	{
		isDisplayed = true;
		title = "Object: Deactivate Object";
	}

	public override float Run()
	{
		myActivate.SetActive(false);
		if (!isRunning)
		{
			isRunning = true;
			return defaultPauseTime;
		}
		isRunning = false;
		return 0f;
	}
}

}
