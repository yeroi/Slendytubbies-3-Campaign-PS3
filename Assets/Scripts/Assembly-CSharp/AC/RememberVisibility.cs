using UnityEngine;

namespace AC
{
public class RememberVisibility : ConstantID
{
	public AC_OnOff startState;

	public bool affectChildren;

	public void Awake()
	{
		if (!GameIsPlaying())
		{
			return;
		}
		bool flag = false;
		if (startState == AC_OnOff.On)
		{
			flag = true;
		}
		if ((bool)base.GetComponent<Renderer>())
		{
			base.GetComponent<Renderer>().enabled = flag;
		}
		if (!affectChildren)
		{
			return;
		}
		foreach (Transform item in base.transform)
		{
			if ((bool)item.gameObject.GetComponent<Renderer>())
			{
				item.gameObject.GetComponent<Renderer>().enabled = flag;
			}
		}
	}

	public VisibilityData SaveData()
	{
		VisibilityData visibilityData = new VisibilityData();
		visibilityData.objectID = constantID;
		if ((bool)base.GetComponent<Renderer>())
		{
			visibilityData.isOn = base.GetComponent<Renderer>().enabled;
		}
		else if (affectChildren)
		{
			foreach (Transform item in base.transform)
			{
				if ((bool)item.gameObject.GetComponent<Renderer>())
				{
					visibilityData.isOn = item.gameObject.GetComponent<Renderer>().enabled;
					return visibilityData;
				}
			}
			return visibilityData;
		}
		return visibilityData;
	}

	public void LoadData(VisibilityData data)
	{
		if ((bool)base.GetComponent<Renderer>())
		{
			base.GetComponent<Renderer>().enabled = data.isOn;
		}
		if (!affectChildren)
		{
			return;
		}
		foreach (Transform item in base.transform)
		{
			if ((bool)item.gameObject.GetComponent<Renderer>())
			{
				item.gameObject.GetComponent<Renderer>().enabled = data.isOn;
			}
		}
	}
}

}
