using UnityEngine;

namespace AC
{
public class Marker : MonoBehaviour
{
	protected void Awake()
	{
		if ((bool)base.GetComponent<Renderer>())
		{
			base.GetComponent<Renderer>().enabled = false;
		}
		if ((bool)AdvGame.GetReferences().settingsManager && AdvGame.GetReferences().settingsManager.IsUnity2D())
		{
			base.transform.RotateAround(base.transform.position, Vector3.right, 90f);
			base.transform.RotateAround(base.transform.position, base.transform.right, -90f);
		}
	}
}

}
