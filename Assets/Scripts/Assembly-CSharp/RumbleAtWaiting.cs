using UnityEngine;

public class RumbleAtWaiting : MonoBehaviour
{
	public float time = 7f;

	private float waitTime;

	private bool shaking;

	[HideInInspector]
	public static bool buttonShake;

	private void Start()
	{
		waitTime = Time.time;
		shaking = false;
	}

	private void Update()
	{
		if (MakeManager.isShaking || Mouse.State > Mouse.States.normal)
		{
			waitTime = Time.time;
		}
		if (Time.time - waitTime > time && !shaking)
		{
			iTween.PunchRotation(base.gameObject, iTween.Hash("y", -40f, "time", 1f, "OnComplete", "rumbleEnd"));
			shaking = true;
		}
		buttonShake = false;
		if (Mouse.State == Mouse.States.endPress && Mouse.Hit.collider == base.GetComponent<Collider>())
		{
			MakeManager.isShaking = true;
			buttonShake = true;
			if (TutorialBuilder.index == 4)
			{
				TutorialBuilder.action[4] = true;
			}
		}
	}

	public void rumbleEnd()
	{
		shaking = false;
	}
}
