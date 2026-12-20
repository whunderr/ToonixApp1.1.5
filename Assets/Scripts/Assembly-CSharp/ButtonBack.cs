using System.Collections.Generic;
using UnityEngine;

public class ButtonBack : MonoBehaviour
{
	public List<GameObject> activates = new List<GameObject>();

	public List<GameObject> deactivates = new List<GameObject>();

	public List<GameObject> keepActive = new List<GameObject>();

	private List<SwipeControl> keepSwipe = new List<SwipeControl>();

	private List<SwipeVertical> keepVert = new List<SwipeVertical>();

	private void Start()
	{
		foreach (GameObject item in keepActive)
		{
			SwipeControl component = item.GetComponent<SwipeControl>();
			if (!(component == null))
			{
				SwipeVertical component2 = item.GetComponent<SwipeVertical>();
				if (!(component2 == null))
				{
					keepSwipe.Add(component);
					keepVert.Add(component2);
				}
			}
		}
		foreach (GameObject activate in activates)
		{
			activate.SetActiveRecursively(true);
		}
	}

	private void Update()
	{
		if (Mouse.State == Mouse.States.startPress && !(Mouse.Hit.collider == base.GetComponent<Collider>()))
		{
		}
	}

	public void deactivate()
	{
	}
}
