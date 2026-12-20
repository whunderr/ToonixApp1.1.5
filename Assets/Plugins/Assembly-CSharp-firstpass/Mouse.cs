using System.Collections.Generic;
using UnityEngine;

public class Mouse
{
	public enum States
	{
		normal = 0,
		startPress = 1,
		press = 2,
		endPress = 3
	}

	private States mouseState;

	private RaycastHit hit;

	private RaycastHit[] hits;

	public static Vector2 beganPos = Vector2.zero;

	public static Vector2 currentPos = Vector2.zero;

	public static Vector2 distPos = Vector2.zero;

	public static float distPosMag = 0f;

	public static Vector2 deltaPos = Vector2.zero;

	public static Vector2 endPos = Vector2.zero;

	public static Vector2 deltaPosComplete = Vector2.zero;

	public static Vector2 deltaPosSmooth = Vector2.zero;

	public static int frames = 0;

	public static Collider beganColl = null;

	public static Collider currentColl = null;

	public static Collider endColl = null;

	private SimpleTouch[] tHits = new SimpleTouch[5];

	private RaycastHit[] rHit = new RaycastHit[5];

	private static List<SimpleTouch> sHit = new List<SimpleTouch>();

	private static Mouse instance = new Mouse();

	public static States State
	{
		get
		{
			return instance.mouseState;
		}
	}

	public static RaycastHit Hit
	{
		get
		{
			return instance.hit;
		}
	}

	public static RaycastHit[] Hits
	{
		get
		{
			return instance.hits;
		}
	}

	public static List<SimpleTouch> HitTouches
	{
		get
		{
			return sHit;
		}
	}

	public static Mouse Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new Mouse();
			}
			return instance;
		}
	}

	private Mouse()
	{
		Start();
	}

	public static bool hasCollided(Collider coll)
	{
		if (coll == null)
		{
			return false;
		}
		RaycastHit[] array = instance.hits;
		foreach (RaycastHit raycastHit in array)
		{
			if (raycastHit.collider == coll)
			{
				return true;
			}
		}
		return false;
	}

	public static bool hasCollidedFirst(Collider coll)
	{
		if (instance.hits != null && instance.hits.Length > 0 && instance.getClosest().collider == coll)
		{
			return true;
		}
		return false;
	}

	private RaycastHit getClosest()
	{
		if (hits.Length <= 0)
		{
			return hit;
		}
		RaycastHit result = hits[0];
		RaycastHit[] array = hits;
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.distance < result.distance)
			{
				result = raycastHit;
			}
		}
		return result;
	}

	private void Start()
	{
		for (int i = 0; i < tHits.Length; i++)
		{
			tHits[i] = new SimpleTouch();
		}
	}

	public void Update()
	{
		RaycastHit[][] array = new RaycastHit[Camera.allCameras.Length][];
		int num = 0;
		for (int i = 0; i < Camera.allCameras.Length; i++)
		{
			array[i] = Physics.RaycastAll(Camera.allCameras[i].ScreenPointToRay(Input.mousePosition), 50f);
			num += array[i].Length;
		}
		hits = new RaycastHit[num];
		num = 0;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].CopyTo(hits, num);
			num += array[j].Length;
		}
		if (hits.Length > 0)
		{
			hit = getClosest();
		}
		else
		{
			hit = default(RaycastHit);
		}
		if (Input.GetMouseButton(0))
		{
			frames++;
			if (mouseState == States.normal)
			{
				beganPos = Input.mousePosition;
				currentPos = beganPos;
				mouseState = States.startPress;
				beganColl = hit.collider;
				currentColl = beganColl;
				distPosMag = 0f;
				endColl = null;
				deltaPosComplete = Vector2.zero;
				deltaPosSmooth = Vector2.zero;
				frames = 0;
			}
			else if (mouseState == States.startPress)
			{
				mouseState = States.press;
				endColl = null;
			}
			deltaPos = Input.mousePosition - (Vector3)currentPos;
			deltaPosComplete += deltaPos;
			deltaPosSmooth = Vector2.Lerp(deltaPosSmooth, deltaPos, Time.deltaTime * 5f);
			currentPos = Input.mousePosition;
			distPos = currentPos - beganPos;
			distPosMag = distPos.magnitude;
			currentColl = hit.collider;
		}
		else if (mouseState == States.startPress || mouseState == States.press)
		{
			mouseState = States.endPress;
			endPos = Input.mousePosition;
			distPos = endPos - beganPos;
			distPosMag = distPos.magnitude;
			endColl = hit.collider;
			deltaPosComplete /= (float)frames;
		}
		else if (mouseState == States.endPress)
		{
			mouseState = States.normal;
		}
		sHit.Clear();
		for (int k = 0; k < Input.touchCount && k < tHits.Length; k++)
		{
			Touch touch = Input.touches[k];
			Physics.Raycast(Camera.main.ScreenPointToRay(touch.position), out rHit[k], 20f);
			tHits[k].hit = rHit[k];
			tHits[k].touch = touch;
			tHits[k].phase = touch.phase;
			tHits[k].synthetic = false;
			switch (touch.phase)
			{
			case TouchPhase.Began:
				tHits[k].beganPos = touch.position;
				tHits[k].currentPos = touch.position;
				tHits[k].distPos = Vector2.zero;
				tHits[k].distPosMag = 0f;
				tHits[k].beganColl = tHits[k].hit.collider;
				tHits[k].currentColl = beganColl;
				tHits[k].endColl = null;
				break;
			case TouchPhase.Moved:
			case TouchPhase.Stationary:
				tHits[k].deltaPos = touch.position - tHits[k].currentPos;
				tHits[k].currentPos = touch.position;
				tHits[k].distPos = touch.position - tHits[k].beganPos;
				tHits[k].distPosMag = tHits[k].distPos.magnitude;
				tHits[k].currentColl = tHits[k].hit.collider;
				tHits[k].endColl = null;
				break;
			case TouchPhase.Ended:
			case TouchPhase.Canceled:
				tHits[k].endPos = touch.position;
				tHits[k].distPos = touch.position - tHits[k].beganPos;
				tHits[k].distPosMag = tHits[k].distPos.magnitude;
				tHits[k].endColl = tHits[k].hit.collider;
				break;
			}
			sHit.Add(tHits[k]);
		}
		if (Input.touchCount == 0)
		{
			if (mouseState == States.startPress)
			{
				SimpleTouch simpleTouch = new SimpleTouch();
				simpleTouch.synthetic = true;
				simpleTouch.phase = TouchPhase.Began;
				simpleTouch.hit = hit;
				simpleTouch.beganPos = beganPos;
				simpleTouch.currentPos = currentPos;
				simpleTouch.endPos = currentPos;
				simpleTouch.distPos = Vector2.zero;
				simpleTouch.distPosMag = 0f;
				simpleTouch.beganColl = beganColl;
				simpleTouch.currentColl = currentColl;
				simpleTouch.endColl = null;
				sHit.Add(simpleTouch);
			}
			else if (mouseState == States.press)
			{
				SimpleTouch simpleTouch2 = new SimpleTouch();
				simpleTouch2.synthetic = true;
				simpleTouch2.phase = deltaPos.sqrMagnitude > 0f ? TouchPhase.Moved : TouchPhase.Stationary;
				simpleTouch2.hit = hit;
				simpleTouch2.beganPos = beganPos;
				simpleTouch2.currentPos = currentPos;
				simpleTouch2.deltaPos = deltaPos;
				simpleTouch2.distPos = distPos;
				simpleTouch2.distPosMag = distPosMag;
				simpleTouch2.beganColl = beganColl;
				simpleTouch2.currentColl = currentColl;
				simpleTouch2.endColl = null;
				sHit.Add(simpleTouch2);
			}
			else if (mouseState == States.endPress)
			{
				SimpleTouch simpleTouch3 = new SimpleTouch();
				simpleTouch3.synthetic = true;
				simpleTouch3.phase = TouchPhase.Ended;
				simpleTouch3.hit = hit;
				simpleTouch3.beganPos = beganPos;
				simpleTouch3.currentPos = endPos;
				simpleTouch3.endPos = endPos;
				simpleTouch3.distPos = distPos;
				simpleTouch3.distPosMag = distPosMag;
				simpleTouch3.beganColl = beganColl;
				simpleTouch3.currentColl = endColl;
				simpleTouch3.endColl = endColl;
				sHit.Add(simpleTouch3);
			}
		}
	}
}
