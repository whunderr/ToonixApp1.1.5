using UnityEngine;

public class SimpleTouch
{
	public RaycastHit hit;

	public Touch touch;

	public Vector2 beganPos = Vector2.zero;

	public Vector2 currentPos = Vector2.zero;

	public Vector2 deltaPos = Vector2.zero;

	public Vector2 distPos = Vector2.zero;

	public float distPosMag;

	public Vector2 endPos = Vector2.zero;

	public Collider beganColl;

	public Collider currentColl;

	public Collider endColl;

	public TouchPhase phase;

	public bool synthetic;
}
