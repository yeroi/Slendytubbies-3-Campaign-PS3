using UnityEngine;

namespace AC
{
public class RememberMoveable : ConstantID
{
	public AC_OnOff startState;

	public void Awake()
	{
		SettingsManager settingsManager = AdvGame.GetReferences().settingsManager;
		if (!settingsManager || !GameIsPlaying())
		{
			return;
		}
		if ((bool)GetComponent<DragBase>())
		{
			if (startState == AC_OnOff.On)
			{
				GetComponent<DragBase>().TurnOn();
			}
			else
			{
				GetComponent<DragBase>().TurnOff();
			}
		}
		if (startState == AC_OnOff.On)
		{
			base.gameObject.layer = LayerMask.NameToLayer(settingsManager.hotspotLayer);
		}
		else
		{
			base.gameObject.layer = LayerMask.NameToLayer(settingsManager.deactivatedLayer);
		}
	}

	public MoveableData SaveData()
	{
		MoveableData moveableData = new MoveableData();
		moveableData.objectID = constantID;
		if (base.gameObject.layer == LayerMask.NameToLayer(AdvGame.GetReferences().settingsManager.hotspotLayer))
		{
			moveableData.isOn = true;
		}
		else
		{
			moveableData.isOn = false;
		}
		if ((bool)GetComponent<Moveable_Drag>())
		{
			Moveable_Drag component = GetComponent<Moveable_Drag>();
			moveableData.trackValue = component.trackValue;
			moveableData.revolutions = component.revolutions;
		}
		moveableData.LocX = base.transform.position.x;
		moveableData.LocY = base.transform.position.y;
		moveableData.LocZ = base.transform.position.z;
		moveableData.RotX = base.transform.eulerAngles.x;
		moveableData.RotY = base.transform.eulerAngles.y;
		moveableData.RotZ = base.transform.eulerAngles.z;
		moveableData.ScaleX = base.transform.localScale.x;
		moveableData.ScaleY = base.transform.localScale.y;
		moveableData.ScaleZ = base.transform.localScale.z;
		return moveableData;
	}

	public void LoadData(MoveableData data)
	{
		if ((bool)GetComponent<DragBase>())
		{
			if (data.isOn)
			{
				GetComponent<DragBase>().TurnOn();
			}
			else
			{
				GetComponent<DragBase>().TurnOff();
			}
		}
		if (data.isOn)
		{
			base.gameObject.layer = LayerMask.NameToLayer(AdvGame.GetReferences().settingsManager.hotspotLayer);
		}
		else
		{
			base.gameObject.layer = LayerMask.NameToLayer(AdvGame.GetReferences().settingsManager.deactivatedLayer);
		}
		base.transform.position = new Vector3(data.LocX, data.LocY, data.LocZ);
		base.transform.eulerAngles = new Vector3(data.RotX, data.RotY, data.RotZ);
		base.transform.localScale = new Vector3(data.ScaleX, data.ScaleY, data.ScaleZ);
		if ((bool)GetComponent<Moveable_Drag>())
		{
			Moveable_Drag component = GetComponent<Moveable_Drag>();
			component.isHeld = false;
			if (component.dragMode == DragMode.LockToTrack && component.track != null)
			{
				component.trackValue = data.trackValue;
				component.revolutions = data.revolutions;
				component.StopAutoMove();
				component.track.SetPositionAlong(data.trackValue, component);
			}
		}
	}
}

}
