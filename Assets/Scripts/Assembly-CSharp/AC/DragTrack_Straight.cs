using UnityEngine;

namespace AC
{
public class DragTrack_Straight : DragTrack
{
	public DragRotationType rotationType;

	public float maxDistance = 2f;

	public bool dragMustScrew;

	public float screwThread = 1f;

	public override void AssignColliders(Moveable_Drag draggable)
	{
		if (draggable.maxCollider == null)
		{
			draggable.maxCollider = (Collider)Object.Instantiate(Resources.Load("DragCollider", typeof(Collider)));
		}
		if (draggable.minCollider == null)
		{
			draggable.minCollider = (Collider)Object.Instantiate(Resources.Load("DragCollider", typeof(Collider)));
		}
		draggable.maxCollider.transform.position = base.transform.position + base.transform.up * maxDistance + base.transform.up * draggable.colliderRadius;
		draggable.minCollider.transform.position = base.transform.position - base.transform.up * draggable.colliderRadius;
		draggable.minCollider.transform.up = base.transform.up;
		draggable.maxCollider.transform.up = -base.transform.up;
		base.AssignColliders(draggable);
	}

	public override void Connect(Moveable_Drag draggable)
	{
		AssignColliders(draggable);
	}

	public override float GetDecimalAlong(Moveable_Drag draggable)
	{
		return (draggable.transform.position - base.transform.position).magnitude / maxDistance;
	}

	public override void SetPositionAlong(float proportionAlong, Moveable_Drag draggable)
	{
		draggable.transform.position = base.transform.position + base.transform.up * proportionAlong * maxDistance;
		if (rotationType != 0)
		{
			SetRotation(draggable, proportionAlong);
		}
	}

	public override void SnapToTrack(Moveable_Drag draggable, bool onStart)
	{
		Vector3 lhs = draggable.transform.position - base.transform.position;
		float num = Vector3.Dot(lhs, base.transform.up) / maxDistance;
		if (onStart)
		{
			if (num < 0f)
			{
				num = 0f;
			}
			else if (num > 1f)
			{
				num = 1f;
			}
			if (rotationType != 0)
			{
				SetRotation(draggable, num);
			}
			Rigidbody obj = draggable._rigidbody;
			Vector3 zero = Vector3.zero;
			draggable._rigidbody.angularVelocity = zero;
			obj.velocity = zero;
		}
		draggable.transform.position = base.transform.position + base.transform.up * num * maxDistance;
	}

	public override void ApplyAutoForce(float _position, float _speed, Moveable_Drag draggable)
	{
		Vector3 vector = base.transform.up * _speed;
		if (draggable.trackValue < _position)
		{
			draggable._rigidbody.AddForce(vector * Time.deltaTime);
		}
		else
		{
			draggable._rigidbody.AddForce(-vector * Time.deltaTime);
		}
	}

	public override void ApplyDragForce(Vector3 force, Moveable_Drag draggable)
	{
		float num = 0f;
		if (rotationType == DragRotationType.Screw)
		{
			if (dragMustScrew)
			{
				draggable.UpdateScrewVector();
			}
			num = Vector3.Dot(force, draggable._dragVector);
		}
		else
		{
			num = Vector3.Dot(force, base.transform.up);
		}
		Vector3 force2 = base.transform.up * num;
		if (rotationType == DragRotationType.Screw)
		{
			if (dragMustScrew)
			{
				force2 = (base.transform.up * num).normalized * force.magnitude;
				force2 /= Mathf.Sqrt((draggable.GetGrabPosition() - draggable.transform.position).magnitude) / 0.4f;
			}
			force2 /= Mathf.Sqrt(screwThread);
		}
		draggable._rigidbody.AddForce(force2);
	}

	public override bool IconIsStationary()
	{
		if (rotationType == DragRotationType.Roll || (rotationType == DragRotationType.Screw && !dragMustScrew))
		{
			return true;
		}
		return false;
	}

	public override void UpdateDraggable(Moveable_Drag draggable)
	{
		SnapToTrack(draggable, false);
		draggable.trackValue = GetDecimalAlong(draggable);
		if (rotationType != 0)
		{
			SetRotation(draggable, draggable.trackValue);
		}
	}

	private void SetRotation(Moveable_Drag draggable, float proportionAlong)
	{
		float num = proportionAlong * maxDistance / draggable.colliderRadius / 2f * 57.29578f;
		if (rotationType == DragRotationType.Roll)
		{
			draggable._rigidbody.rotation = Quaternion.AngleAxis(num, base.transform.forward) * base.transform.rotation;
		}
		else if (rotationType == DragRotationType.Screw)
		{
			draggable._rigidbody.rotation = Quaternion.AngleAxis(num * screwThread, base.transform.up) * base.transform.rotation;
		}
	}
}

}
