using UnityEngine;

public class ShareWindow : MonoBehaviour
{
	private static GameObject instanceGO = null;

	private static ShareWindow instance = null;

	private static Vector3 originalPos = Vector3.zero;

	private bool sActive;

	public static bool isActive
	{
		get
		{
			if (instance != null)
			{
				return instance.sActive;
			}
			return false;
		}
	}

	private void Awake()
	{
		instanceGO = base.gameObject;
		instance = this;
		originalPos = base.gameObject.transform.position;
		instanceGO.SetActiveRecursively(false);
		sActive = false;
	}

	private void Update()
	{
		if (Mouse.State == Mouse.States.endPress && Mouse.Hit.collider == base.GetComponent<Collider>())
		{
			hide();
		}
		if (Application.platform == RuntimePlatform.Android && Input.GetKey(KeyCode.Escape))
		{
			hide();
		}
	}

	public static void show()
	{
		if (instanceGO != null)
		{
			instanceGO.SetActiveRecursively(true);
			iTween.MoveTo(instanceGO, iTween.Hash("y", 0, "easeType", "easeInOutExpo"));
			instance.sActive = true;
			TutorialBuilder.Hide();
		}
	}

	public static void hide()
	{
		if (instanceGO != null)
		{
			iTween.MoveTo(instanceGO, iTween.Hash("y", originalPos.y, "easeType", "easeInOutExpo", "OnComplete", "end"));
		}
	}

	public void end()
	{
		base.gameObject.SetActiveRecursively(false);
		sActive = false;
	}
}
