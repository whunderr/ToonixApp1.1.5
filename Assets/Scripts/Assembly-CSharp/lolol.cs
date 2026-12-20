using UnityEngine;

public class lolol : MonoBehaviour
{
	public Transform target;

	public Vector3 targetScale;

	public Vector3 temp;

	public Rect areaEscalonador = new Rect(15f, 429f, 288f, 45f);

	public float x;

	public float y;

	public float z;

	private void OnGUI()
	{
	}

	private void Start()
	{
		temp = target.transform.localScale;
	}

	private void Update()
	{
		targetScale.x = target.transform.localScale.x;
		targetScale.y = target.transform.localScale.y;
		targetScale.z = target.transform.localScale.z;
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch touch = touches[i];
			if (touch.phase == TouchPhase.Moved && areaEscalonador.Contains(touch.position))
			{
				Vector3 vector = touch.deltaPosition;
				if (targetScale.x < 6f && targetScale.y < 6f && targetScale.z < 6f && targetScale.x > 0.5f && targetScale.y > 0.5f && targetScale.z > 0.5f)
				{
					target.gameObject.transform.localScale = new Vector3(targetScale.x + vector.x / 2f * Time.deltaTime, targetScale.y + vector.x / 2f * Time.deltaTime, targetScale.z + vector.x / 2f * Time.deltaTime);
				}
			}
		}
		if (targetScale.magnitude >= new Vector3(6f, 6f, 6f).magnitude)
		{
			target.transform.localScale = new Vector3(5.999f, 5.99f, 5.999f);
		}
		if (targetScale.magnitude <= new Vector3(0.5f, 0.5f, 0.5f).magnitude)
		{
			target.transform.localScale = new Vector3(0.5111f, 0.52f, 0.5111f);
		}
	}

	private void LateUpdate()
	{
	}
}
