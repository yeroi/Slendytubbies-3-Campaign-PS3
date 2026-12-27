using System.Collections;
using UnityEngine;

namespace AC
{
public class Moveable : MonoBehaviour
{
	[HideInInspector]
	public bool isMoving;

	private bool doEulerRotation;

	private float moveChangeTime;

	private float moveStartTime;

	private AnimationCurve timeCurve;

	private MoveMethod moveMethod;

	private TransformType transformType;

	private Vector3 startPosition;

	private Vector3 endPosition;

	private Vector3 startScale;

	private Vector3 endScale;

	private Vector3 startEulerRotation;

	private Vector3 endEulerRotation;

	private Quaternion startRotation;

	private Quaternion endRotation;

	public void StopMoving()
	{
		StopCoroutine("_UpdateMovement");
	}

	private IEnumerator _UpdateMovement()
	{
		while (isMoving)
		{
			if (Time.time < moveStartTime + moveChangeTime)
			{
				if (transformType == TransformType.Translate || transformType == TransformType.CopyMarker)
				{
					if (moveMethod == MoveMethod.Curved)
					{
						base.transform.localPosition = Vector3.Slerp(startPosition, endPosition, AdvGame.Interpolate(moveStartTime, moveChangeTime, moveMethod, timeCurve));
					}
					else
					{
						base.transform.localPosition = AdvGame.Lerp(startPosition, endPosition, AdvGame.Interpolate(moveStartTime, moveChangeTime, moveMethod, timeCurve));
					}
				}
				if (transformType == TransformType.Rotate || transformType == TransformType.CopyMarker)
				{
					if (doEulerRotation)
					{
						if (moveMethod == MoveMethod.Curved)
						{
							base.transform.localEulerAngles = Vector3.Slerp(startEulerRotation, endEulerRotation, AdvGame.Interpolate(moveStartTime, moveChangeTime, moveMethod, timeCurve));
						}
						else
						{
							base.transform.localEulerAngles = AdvGame.Lerp(startEulerRotation, endEulerRotation, AdvGame.Interpolate(moveStartTime, moveChangeTime, moveMethod, timeCurve));
						}
					}
					else if (moveMethod == MoveMethod.Curved)
					{
						base.transform.localRotation = Quaternion.Slerp(startRotation, endRotation, AdvGame.Interpolate(moveStartTime, moveChangeTime, moveMethod, timeCurve));
					}
					else
					{
						base.transform.localRotation = AdvGame.Lerp(startRotation, endRotation, AdvGame.Interpolate(moveStartTime, moveChangeTime, moveMethod, timeCurve));
					}
				}
				if (transformType == TransformType.Scale || transformType == TransformType.CopyMarker)
				{
					if (moveMethod == MoveMethod.Curved)
					{
						base.transform.localScale = Vector3.Slerp(startScale, endScale, AdvGame.Interpolate(moveStartTime, moveChangeTime, moveMethod, timeCurve));
					}
					else
					{
						base.transform.localScale = AdvGame.Lerp(startScale, endScale, AdvGame.Interpolate(moveStartTime, moveChangeTime, moveMethod, timeCurve));
					}
				}
			}
			else
			{
				StopCoroutine("_UpdateMovement");
				isMoving = false;
			}
			yield return new WaitForFixedUpdate();
		}
		StopCoroutine("_UpdateMovement");
	}

	public void Move(Vector3 _newVector, MoveMethod _moveMethod, float _transitionTime, TransformType _transformType, bool _doEulerRotation, AnimationCurve _timeCurve)
	{
		StopCoroutine("_UpdateMovement");
		if ((bool)GetComponent<Rigidbody>() && !GetComponent<Rigidbody>().isKinematic)
		{
			Rigidbody component = GetComponent<Rigidbody>();
			Vector3 zero = Vector3.zero;
			GetComponent<Rigidbody>().angularVelocity = zero;
			component.velocity = zero;
		}
		if (_transitionTime == 0f)
		{
			isMoving = false;
			switch (_transformType)
			{
			case TransformType.Translate:
				base.transform.localPosition = _newVector;
				break;
			case TransformType.Rotate:
				base.transform.localEulerAngles = _newVector;
				break;
			case TransformType.Scale:
				base.transform.localScale = _newVector;
				break;
			}
			return;
		}
		isMoving = true;
		doEulerRotation = _doEulerRotation;
		moveMethod = _moveMethod;
		transformType = _transformType;
		startPosition = (endPosition = base.transform.localPosition);
		startEulerRotation = (endEulerRotation = base.transform.localEulerAngles);
		startRotation = (endRotation = base.transform.localRotation);
		startScale = (endScale = base.transform.localScale);
		switch (_transformType)
		{
		case TransformType.Translate:
			endPosition = _newVector;
			break;
		case TransformType.Rotate:
			endRotation = Quaternion.Euler(_newVector);
			endEulerRotation = _newVector;
			break;
		case TransformType.Scale:
			endScale = _newVector;
			break;
		}
		moveChangeTime = _transitionTime;
		moveStartTime = Time.time;
		if (moveMethod == MoveMethod.CustomCurve)
		{
			timeCurve = _timeCurve;
		}
		else
		{
			timeCurve = null;
		}
		StartCoroutine("_UpdateMovement");
	}

	public void Move(Marker _marker, MoveMethod _moveMethod, float _transitionTime, AnimationCurve _timeCurve)
	{
		if ((bool)GetComponent<Rigidbody>() && !GetComponent<Rigidbody>().isKinematic)
		{
			Rigidbody component = GetComponent<Rigidbody>();
			Vector3 zero = Vector3.zero;
			GetComponent<Rigidbody>().angularVelocity = zero;
			component.velocity = zero;
		}
		StopCoroutine("_UpdateMovement");
		transformType = TransformType.CopyMarker;
		if (_transitionTime == 0f)
		{
			isMoving = false;
			base.transform.localPosition = _marker.transform.localPosition;
			base.transform.localEulerAngles = _marker.transform.localEulerAngles;
			base.transform.localScale = _marker.transform.localScale;
			return;
		}
		isMoving = true;
		doEulerRotation = false;
		moveMethod = _moveMethod;
		startPosition = base.transform.localPosition;
		startRotation = base.transform.localRotation;
		startScale = base.transform.localScale;
		endPosition = _marker.transform.localPosition;
		endRotation = _marker.transform.localRotation;
		endScale = _marker.transform.localScale;
		moveChangeTime = _transitionTime;
		moveStartTime = Time.time;
		if (moveMethod == MoveMethod.CustomCurve)
		{
			timeCurve = _timeCurve;
		}
		else
		{
			timeCurve = null;
		}
		StartCoroutine("_UpdateMovement");
	}

	public void Kill()
	{
		isMoving = false;
	}
}

}
