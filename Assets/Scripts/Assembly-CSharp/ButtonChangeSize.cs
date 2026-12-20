using UnityEngine;

public class ButtonChangeSize : MonoBehaviour
{
	private int state;

	private bool press;

	public Texture zoomOut;

	private Texture zoomIn;

	private void Awake()
	{
		zoomIn = base.GetComponent<Renderer>().material.mainTexture;
	}

	private void Start()
	{
		state = 0;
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
			if (Mouse.State == Mouse.States.press && (!(Mouse.Hit.collider == base.GetComponent<Collider>()) || !press))
			{
				press = false;
			}
			if (Mouse.State == Mouse.States.endPress && Mouse.Hit.collider == base.GetComponent<Collider>() && press)
			{
				if (state == 0)
				{
					state = 1;
					base.GetComponent<Renderer>().material.mainTexture = zoomOut;
					iTween.ScaleTo(Character.GOInstance, iTween.Hash("x", 6.5f, "z", 6.5f));
					iTween.MoveTo(Character.GOInstance, iTween.Hash("y", 1.6f));
				}
				else if (state == 1)
				{
					state = 0;
					base.GetComponent<Renderer>().material.mainTexture = zoomIn;
					iTween.ScaleTo(Character.GOInstance, iTween.Hash("x", 4.3f, "z", 4.3f));
					iTween.MoveTo(Character.GOInstance, iTween.Hash("y", 0.125f));
				}
				if (TutorialBuilder.index == 3)
				{
					TutorialBuilder.action[3] = true;
				}
			}
		}
		else
		{
			press = false;
		}
	}
}
