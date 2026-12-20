using System.Collections.Generic;
using UnityEngine;

public class SwipeCounter : MonoBehaviour
{
	private SwipeControl swipeCon;

	private SwipeVertical swipeVer;

	public GameObject trueFalse;

	public Texture trueTexture;

	public Texture falseTexture;

	private int count = -1;

	private int current = -1;

	public Vector3 distance = Vector3.zero;

	public Vector3 position = Vector3.zero;

	private List<GameObject> trueFalses = new List<GameObject>();

	private void Start()
	{
		swipeCon = GetComponent<SwipeControl>();
		if (swipeCon == null)
		{
			Object.Destroy(this);
			Debug.LogError("Object doesn't posesses a SwipeControl script. The SwipeCounter script will be destroyed");
			return;
		}
		swipeVer = GetComponent<SwipeVertical>();
		if (swipeVer == null)
		{
			Object.Destroy(this);
			Debug.LogError("Object doesn't posesses a SwipeVertical script. The SwipeCounter script will be destroyed");
			return;
		}
		if (trueFalse == null)
		{
			Object.Destroy(this);
			Debug.LogError("True-False object for the swipe interface haven't been found. The SwipeCounter script will be destroyed");
			return;
		}
		if (trueTexture == null)
		{
			Object.Destroy(this);
			Debug.LogError("True texture for the swipe interface haven't been found. The SwipeCounter script will be destroyed");
			return;
		}
		if (falseTexture == null)
		{
			Object.Destroy(this);
			Debug.LogError("False texture for the swipe interface haven't been found. The SwipeCounter script will be destroyed");
			return;
		}
		count = swipeVer.getObjs.Count;
		Vector3 vector = distance * count / 2f;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = Object.Instantiate(trueFalse, position + distance * i - vector, Quaternion.Euler(270f, 0f, 0f)) as GameObject;
			gameObject.transform.parent = base.gameObject.transform;
			gameObject.active = false;
			trueFalses.Add(gameObject);
		}
		base.gameObject.active = false;
	}

	private void Update()
	{
		if (current == swipeCon.currentValue)
		{
			return;
		}
		foreach (GameObject trueFalse in trueFalses)
		{
			trueFalse.GetComponent<Renderer>().material.mainTexture = falseTexture;
		}
		current = swipeCon.currentValue;
		trueFalses[current].GetComponent<Renderer>().material.mainTexture = trueTexture;
	}
}
