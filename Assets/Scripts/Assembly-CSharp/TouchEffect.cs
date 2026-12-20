using UnityEngine;

public class TouchEffect : MonoBehaviour
{
	public int finger;

	public bool mouse;

	private bool animScale;

	private void Start()
	{
		Color color = base.GetComponent<Renderer>().material.color;
		color.a = 0f;
		base.GetComponent<Renderer>().material.color = color;
		if (finger < 0)
		{
			finger = 0;
		}
		else if (finger >= 5)
		{
			finger = 4;
		}
	}

	private void Update()
	{
		if (mouse)
		{
			if (Mouse.State == Mouse.States.startPress || Mouse.State == Mouse.States.press)
			{
				bool flag = false;
				if (Mouse.currentColl != null)
				{
					switch (Mouse.currentColl.name)
					{
					case "COL_PulinhosEsq":
					case "COL_PulinhosDir":
					case "COL_OlhoEsq":
					case "COL_OlhoDir":
					case "COL_Suco":
					case "COL_Flor":
					case "COL_Corpo":
					case "COL_Nariz":
					case "COL_CBCDIR":
					case "COL_CBCESQ":
						flag = true;
						break;
					}
				}
				if (flag)
				{
					if (!animScale)
					{
						animScale = true;
						base.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
						iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(0.05f, 0.05f, 1f), "looptype", iTween.LoopType.pingPong, "time", 0.3f));
						iTween.ColorTo(base.gameObject, iTween.Hash("a", 1f, "time", 0.1f));
					}
				}
				else
				{
					iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(0.1f, 0.1f, 1f), "time", 0.3f));
					iTween.ColorTo(base.gameObject, iTween.Hash("a", 0, "time", 0.2f));
					animScale = false;
				}
				base.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 1f));
			}
			else if (Mouse.State == Mouse.States.endPress)
			{
				iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(0.1f, 0.1f, 1f), "time", 0.3f));
				iTween.ColorTo(base.gameObject, iTween.Hash("a", 0, "time", 0.2f));
				animScale = false;
			}
			return;
		}
		if (finger >= Mouse.HitTouches.Count)
		{
			iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(0.1f, 0.1f, 1f), "time", 0.3f));
			iTween.ColorTo(base.gameObject, iTween.Hash("a", 0, "time", 0.2f));
			animScale = false;
			return;
		}
		SimpleTouch simpleTouch = Mouse.HitTouches[finger];
		if (simpleTouch.synthetic)
		{
			iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(0.1f, 0.1f, 1f), "time", 0.3f));
			iTween.ColorTo(base.gameObject, iTween.Hash("a", 0, "time", 0.2f));
			animScale = false;
			return;
		}
		switch (simpleTouch.phase)
		{
		case TouchPhase.Began:
		case TouchPhase.Moved:
		case TouchPhase.Stationary:
		{
			bool flag2 = false;
			if (simpleTouch.currentColl != null)
			{
				switch (simpleTouch.currentColl.name)
				{
				case "COL_PulinhosEsq":
				case "COL_PulinhosDir":
				case "COL_OlhoEsq":
				case "COL_OlhoDir":
				case "COL_Suco":
				case "COL_Flor":
				case "COL_Corpo":
				case "COL_Nariz":
				case "COL_CBCDIR":
				case "COL_CBCESQ":
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				if (!animScale)
				{
					animScale = true;
					base.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
					iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(0.05f, 0.05f, 1f), "looptype", iTween.LoopType.pingPong, "time", 0.3f));
					iTween.ColorTo(base.gameObject, iTween.Hash("a", 1f, "time", 0.1f));
				}
			}
			else
			{
				iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(0.1f, 0.1f, 1f), "time", 0.3f));
				iTween.ColorTo(base.gameObject, iTween.Hash("a", 0, "time", 0.2f));
				animScale = false;
			}
			base.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(simpleTouch.currentPos.x, simpleTouch.currentPos.y, 1f));
			break;
		}
		case TouchPhase.Ended:
		case TouchPhase.Canceled:
			iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(0.1f, 0.1f, 1f), "time", 0.3f));
			iTween.ColorTo(base.gameObject, iTween.Hash("a", 0, "time", 0.2f));
			animScale = false;
			break;
		}
	}

	private void fadeOut()
	{
		base.GetComponent<Renderer>().enabled = false;
	}
}
