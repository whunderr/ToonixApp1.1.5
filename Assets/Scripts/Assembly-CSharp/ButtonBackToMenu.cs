using UnityEngine;

public class ButtonBackToMenu : MonoBehaviour
{
	public Color downColor = Color.white;

	public Color pressColor = Color.white;

	private Color oriColor = Color.white;

	private bool press;

	private void Start()
	{
		oriColor = base.gameObject.GetComponent<Renderer>().material.color;
		press = false;
	}

	private void Update()
	{
		if (Mouse.State > Mouse.States.normal)
		{
			if (Mouse.State == Mouse.States.startPress && Mouse.Hit.collider == base.GetComponent<Collider>())
			{
				press = true;
			}
			if (Mouse.State == Mouse.States.press)
			{
				if (Mouse.Hit.collider == base.GetComponent<Collider>() && press)
				{
					base.gameObject.GetComponent<Renderer>().material.color = pressColor;
				}
				else
				{
					press = false;
					base.gameObject.GetComponent<Renderer>().material.color = oriColor;
				}
			}
			if (Mouse.State == Mouse.States.endPress && Mouse.Hit.collider == base.GetComponent<Collider>() && press)
			{
				base.gameObject.GetComponent<Renderer>().material.color = downColor;
				Application.LoadLevel("BackToMenu");
			}
		}
		else
		{
			base.gameObject.GetComponent<Renderer>().material.color = oriColor;
			press = false;
		}
		if (Application.platform == RuntimePlatform.Android && Input.GetKey(KeyCode.Menu))
		{
			Application.LoadLevel("BackToMenu");
		}
	}
}
