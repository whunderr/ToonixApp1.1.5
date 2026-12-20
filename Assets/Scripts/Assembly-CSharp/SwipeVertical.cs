using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SwipeControl))]
public class SwipeVertical : MonoBehaviour
{
	private SwipeControl swipeCtrl;

	public Transform fatherObj;

	private List<Transform> objs = new List<Transform>();

	private List<Vector3> scales = new List<Vector3>();

	private List<Vector3> positions = new List<Vector3>();

	public float minXPos;

	public float maxXPos;

	public float xDist;

	public float xDistFactor;

	private float swipeSmoothFactor = 1f;

	public float ajusteX;

	public float ajusteY;

	public float ajusteZ;

	public float zoomXAdjust;

	private bool started;

	private bool random;

	private int oldCurrent;

	public bool boing;

	private Collider mouseColl;

	public Transform getCurrent
	{
		get
		{
			if (started)
			{
				return objs[swipeCtrl.currentValue];
			}
			return null;
		}
	}

	public int Current
	{
		get
		{
			return swipeCtrl.currentValue;
		}
		set
		{
			if (swipeCtrl == null)
			{
				return;
			}
			swipeCtrl.currentValue = value;
			if (swipeCtrl.currentValue >= objs.Count)
			{
				swipeCtrl.currentValue = objs.Count - 1;
			}
			else if (swipeCtrl.currentValue < 0)
			{
				swipeCtrl.currentValue = 0;
			}
			swipeCtrl.smoothValue = swipeCtrl.currentValue;
			Vector3 localScale = default(Vector3);
			for (int i = 0; i < objs.Count; i++)
			{
				Transform transform = objs[i];
				if (!(transform == null))
				{
					transform.gameObject.active = true;
					transform.position = new Vector3(positions[i].x + ajusteX + minXPos + (float)i * (xDist * swipeSmoothFactor) - (float)swipeCtrl.getCurrent * swipeSmoothFactor * xDist + zoomXAdjust, positions[i].y + ajusteY, positions[i].z + ajusteZ);
					float num = Mathf.Abs(transform.position.x - ajusteX - zoomXAdjust);
					float num2 = 4f - num / 2f;
					if (num2 < 1f)
					{
						num2 = 1f;
					}
					localScale.x = scales[i].x * num2;
					localScale.z = scales[i].z * num2;
					localScale.y = 1f;
					transform.localScale = localScale;
					if (i != swipeCtrl.currentValue && !base.gameObject.active)
					{
						transform.gameObject.active = false;
					}
				}
			}
		}
	}

	public float getSmooth
	{
		get
		{
			return swipeCtrl.smoothValue;
		}
	}

	public List<Transform> getObjs
	{
		get
		{
			return objs;
		}
	}

	private void Awake()
	{
		if (fatherObj == null)
		{
			Object.Destroy(this);
			return;
		}
		for (int i = 0; i < fatherObj.childCount; i++)
		{
			objs.Add(fatherObj.GetChild(i));
		}
	}

	private void Start()
	{
		random = false;
		maxXPos = objs.Count + 2;
		swipeCtrl = base.gameObject.GetComponent<SwipeControl>();
		swipeCtrl.clickEdgeToSwitch = false;
		swipeCtrl.maxValue = objs.Count - 1;
		swipeCtrl.partWidth = (float)Screen.width / 1.25f;
		swipeCtrl.Setup();
		oldCurrent = swipeCtrl.currentValue;
		mouseColl = swipeCtrl.mouseColl;
		swipeSmoothFactor = 0.5f / (float)swipeCtrl.maxValue;
		if (swipeCtrl.infinite)
		{
			GameObject gameObject = Object.Instantiate(objs[objs.Count - 1].gameObject, Vector3.zero, Quaternion.identity) as GameObject;
			gameObject.transform.parent = fatherObj;
			gameObject.transform.localPosition = objs[objs.Count - 1].localPosition;
			gameObject.transform.localScale = objs[objs.Count - 1].localScale;
			gameObject.transform.localRotation = objs[objs.Count - 1].localRotation;
			objs.Insert(0, gameObject.transform);
			gameObject = Object.Instantiate(objs[1].gameObject, Vector3.zero, Quaternion.identity) as GameObject;
			gameObject.transform.parent = fatherObj;
			gameObject.transform.localPosition = objs[1].localPosition;
			gameObject.transform.localScale = objs[1].localScale;
			gameObject.transform.localRotation = objs[1].localRotation;
			objs.Insert(objs.Count, gameObject.transform);
		}
		foreach (Transform obj in objs)
		{
			positions.Add(obj.localPosition);
		}
		Update();
		started = true;
	}

	private void Update()
	{
		if (random)
		{
			fatherObj.gameObject.SetActiveRecursively(true);
		}
		for (int i = 0; i < objs.Count; i++)
		{
			Transform transform = objs[i];
			transform.localPosition = new Vector3(positions[i].x + ajusteX + minXPos + (float)i * (xDist * swipeSmoothFactor) - swipeCtrl.smoothValue * swipeSmoothFactor * xDist, positions[i].y + ajusteY, positions[i].z + ajusteZ);
		}
		if (oldCurrent != swipeCtrl.currentValue)
		{
			if (boing)
			{
				iTween.PunchScale(objs[swipeCtrl.currentValue].gameObject, Vector3.one * 0.1f, 0.5f);
			}
			oldCurrent = swipeCtrl.currentValue;
		}
		if (Mouse.Hit.collider == mouseColl && TutorialBuilder.index == 2)
		{
			TutorialBuilder.action[2] = true;
		}
	}

	public void RandomObj()
	{
		if (swipeCtrl == null)
		{
			return;
		}
		random = true;
		swipeCtrl.currentValue = Random.Range(0, objs.Count);
		swipeCtrl.resetSmoothValue();
		fatherObj.gameObject.SetActiveRecursively(false);
		for (int i = 0; i < objs.Count; i++)
		{
			Transform transform = objs[i];
			if (!(transform == null))
			{
				transform.position = new Vector3(positions[i].x + ajusteX + minXPos + (float)i * (xDist * swipeSmoothFactor) - (float)swipeCtrl.getCurrent * swipeSmoothFactor * xDist + zoomXAdjust, positions[i].y + ajusteY, positions[i].z + ajusteZ);
				float num = Mathf.Abs(transform.position.x - ajusteX - zoomXAdjust);
				float num2 = 4f - num / 2f;
				if (num2 < 1f)
				{
					num2 = 1f;
				}
				if (i != swipeCtrl.currentValue && !base.gameObject.active)
				{
					transform.gameObject.active = false;
				}
			}
		}
	}
}
