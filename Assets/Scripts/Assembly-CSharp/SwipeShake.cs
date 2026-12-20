using System.Collections.Generic;
using UnityEngine;

public class SwipeShake : MonoBehaviour
{
	private List<SwipeVertical> swipes = new List<SwipeVertical>();

	private void Awake()
	{
		for (int i = 0; i < base.gameObject.transform.childCount; i++)
		{
			SwipeVertical component = base.gameObject.transform.GetChild(i).gameObject.GetComponent<SwipeVertical>();
			if (!(component == null))
			{
				swipes.Add(component);
			}
		}
	}

	private void Update()
	{
		if (!MakeManager.isShaking)
		{
			return;
		}
		foreach (SwipeVertical swipe in swipes)
		{
			swipe.RandomObj();
		}
	}
}
