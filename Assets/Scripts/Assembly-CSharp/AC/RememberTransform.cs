using UnityEngine;

namespace AC
{
public class RememberTransform : ConstantID
{
	public bool saveParent;

	public bool saveScenePresence;

	public TransformData SaveData()
	{
		TransformData transformData = new TransformData();
		transformData.objectID = constantID;
		transformData.LocX = base.transform.position.x;
		transformData.LocY = base.transform.position.y;
		transformData.LocZ = base.transform.position.z;
		transformData.RotX = base.transform.eulerAngles.x;
		transformData.RotY = base.transform.eulerAngles.y;
		transformData.RotZ = base.transform.eulerAngles.z;
		transformData.ScaleX = base.transform.localScale.x;
		transformData.ScaleY = base.transform.localScale.y;
		transformData.ScaleZ = base.transform.localScale.z;
		transformData.bringBack = saveScenePresence;
		if (saveParent)
		{
			Transform parent = base.transform.parent;
			if (parent == null)
			{
				transformData.parentID = 0;
				return transformData;
			}
			while (parent.parent != null)
			{
				parent = parent.parent;
				if ((bool)parent.GetComponent<Char>())
				{
					Char component = parent.GetComponent<Char>();
					if ((component is Player || ((bool)component.GetComponent<ConstantID>() && component.GetComponent<ConstantID>().constantID != 0)) && (base.transform.parent == component.leftHandBone || base.transform.parent == component.rightHandBone))
					{
						if (component is Player)
						{
							transformData.parentIsPlayer = true;
							transformData.parentIsNPC = false;
							transformData.parentID = 0;
						}
						else
						{
							transformData.parentIsPlayer = false;
							transformData.parentIsNPC = true;
							transformData.parentID = component.GetComponent<ConstantID>().constantID;
						}
						if (base.transform.parent == component.leftHandBone)
						{
							transformData.heldHand = ActionCharHold.Hand.Left;
						}
						else
						{
							transformData.heldHand = ActionCharHold.Hand.Right;
						}
						return transformData;
					}
					break;
				}
			}
			if ((bool)base.transform.parent.GetComponent<ConstantID>() && base.transform.parent.GetComponent<ConstantID>().constantID != 0)
			{
				transformData.parentID = base.transform.parent.GetComponent<ConstantID>().constantID;
			}
			else
			{
				transformData.parentID = 0;
				Debug.LogWarning("Could not save " + base.name + "'s parent since it has no Constant ID");
			}
		}
		return transformData;
	}

	public void LoadData(TransformData data)
	{
		if (data.parentIsPlayer)
		{
			if ((bool)KickStarter.player)
			{
				if (data.heldHand == ActionCharHold.Hand.Left)
				{
					base.transform.parent = KickStarter.player.leftHandBone;
				}
				else
				{
					base.transform.parent = KickStarter.player.rightHandBone;
				}
			}
		}
		else if (data.parentID != 0)
		{
			ConstantID constantID = Serializer.returnComponent<ConstantID>(data.parentID);
			if (constantID != null)
			{
				if (data.parentIsNPC && (bool)constantID.GetComponent<NPC>())
				{
					if (data.heldHand == ActionCharHold.Hand.Left)
					{
						base.transform.parent = constantID.GetComponent<NPC>().leftHandBone;
					}
					else
					{
						base.transform.parent = constantID.GetComponent<NPC>().rightHandBone;
					}
				}
				else
				{
					base.transform.parent = constantID.gameObject.transform;
				}
			}
		}
		else if (data.parentID == 0 && saveParent)
		{
			base.transform.parent = null;
		}
		base.transform.position = new Vector3(data.LocX, data.LocY, data.LocZ);
		base.transform.eulerAngles = new Vector3(data.RotX, data.RotY, data.RotZ);
		base.transform.localScale = new Vector3(data.ScaleX, data.ScaleY, data.ScaleZ);
	}
}

}
