using UnityEngine;

public class MakeManager : MonoBehaviour
{
	private static MakeManager instance;

	private bool shake;

	private float erase = 2.5f;

	public static bool isShaking
	{
		get
		{
			if (instance == null)
			{
				return false;
			}
			return instance.shake;
		}
		set
		{
			instance.shake = value;
		}
	}

	private void Awake()
	{
		instance = this;
	}

	private void Update()
	{
		Mouse.Instance.Update();
		AccelerationHelper.OnUpdate();
		if (RumbleAtWaiting.buttonShake)
		{
			return;
		}
		Vector3 acceleration = Input.acceleration;
		float num = Mathf.Sqrt(acceleration.x * acceleration.x + acceleration.y * acceleration.y + acceleration.z * acceleration.z);
		if (num >= erase)
		{
			shake = true;
			if (TutorialBuilder.index == 4)
			{
				TutorialBuilder.action[4] = true;
			}
		}
		else
		{
			shake = false;
		}
	}
}
