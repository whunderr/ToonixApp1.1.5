using UnityEngine;

public class MouseUpdate : MonoBehaviour
{
	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
		Mouse.Instance.Update();
	}
}
