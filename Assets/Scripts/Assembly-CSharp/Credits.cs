using System.Collections;
using UnityEngine;

public class Credits : MonoBehaviour
{
	public float speed;

	public Transform t;

	public float textNormalSpeed;

	private static Credits instance;

	private static bool canPress;

	public BasicButton backButton;

	private void Awake()
	{
		instance = this;
	}

	public static void startCredits()
	{
		if (!(instance == null))
		{
			instance.activateCredits();
			instance.StartCoroutine(instance.hideAllText());
			instance.StartCoroutine(instance.wait());
			canPress = true;
		}
	}

	private void activateCredits()
	{
		if (t != null)
		{
			t.gameObject.SetActive(true);
			foreach (Transform item in t)
			{
				string text = item.name;
				if (text == "Linha 2" || text == "Linha 3")
				{
					item.gameObject.SetActive(false);
				}
				else
				{
					item.gameObject.SetActive(true);
				}
			}
		}
		if (base.transform.parent != null)
		{
			Transform cmTransform = base.transform.parent.Find("CreditsMain");
			if (cmTransform != null)
			{
				cmTransform.gameObject.SetActive(true);
			}
		}
	}

	private IEnumerator hideAllText()
	{
		yield return null;
		if (t == null)
		{
			yield break;
		}
		foreach (Transform item in t)
		{
			if (!item.gameObject.activeInHierarchy)
			{
				continue;
			}
			Renderer component = item.GetComponent<Renderer>();
			if (component != null)
			{
				Color color = component.material.color;
				color.a = 0f;
				component.material.color = color;
			}
		}
	}

	private IEnumerator wait()
	{
		yield return new WaitForSeconds(0.9f);
		instance.t.localPosition = new Vector3(0f, -17f, 0f);
	}

	private void Start()
	{
		speed = textNormalSpeed;
	}

	private void Update()
	{
		float y = t.localPosition.y;
		t.localPosition = new Vector3(0f, y += speed * Time.deltaTime, 0f);
		if (y > 37f)
		{
			t.localPosition = new Vector3(0f, -15f, 0f);
		}
		if (y < -20f)
		{
			t.localPosition = new Vector3(0f, 10f, 0f);
		}
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch touch = touches[i];
			switch (touch.phase)
			{
			case TouchPhase.Began:
				speed = touch.deltaPosition.y * 2f;
				break;
			case TouchPhase.Moved:
				speed = touch.deltaPosition.y * 2f;
				break;
			case TouchPhase.Stationary:
				speed = touch.deltaPosition.y * 2f;
				break;
			case TouchPhase.Ended:
				speed = textNormalSpeed;
				break;
			}
		}
		if (canPress)
		{
			if (backButton.click)
			{
				canPress = false;
				ClickMenu.gotoMenu();
			}
			if (Application.platform == RuntimePlatform.Android && Input.GetKey(KeyCode.Escape))
			{
				ClickMenu.gotoMenu();
				canPress = false;
			}
		}
	}
}
