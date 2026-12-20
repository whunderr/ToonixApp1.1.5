using UnityEngine;

public class ColorWindow : MonoBehaviour
{
	private Transform butCol;

	private Transform col;

	private int state;

	private void Awake()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			switch (base.transform.GetChild(i).name)
			{
			case "ButtonColor":
				butCol = base.transform.GetChild(i);
				break;
			case "Colors":
				col = base.transform.GetChild(i);
				break;
			}
		}
		if (butCol == null || butCol.GetComponent<Collider>() == null)
		{
			Object.Destroy(this);
		}
		else if (col == null)
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
		if (MakeManager.isShaking)
		{
			Color color = col.GetChild(Random.Range(0, col.childCount)).GetComponent<Renderer>().material.color;
			Character.setColor = color;
		}
		if (state == 0)
		{
			if (Mouse.State == Mouse.States.startPress && Mouse.Hit.collider == butCol.GetComponent<Collider>())
			{
				iTween.Stop(col.gameObject);
				col.position = new Vector3(8f, -3.5f, -1.2f);
				iTween.MoveTo(col.gameObject, iTween.Hash("x", 0f));
				state = 1;
				if (TutorialBuilder.index == 1)
				{
					TutorialBuilder.action[1] = true;
				}
			}
		}
		else
		{
			if (state != 1)
			{
				return;
			}
			if (Mouse.State == Mouse.States.press)
			{
				for (int i = 0; i < col.childCount; i++)
				{
					if (Mouse.Hit.collider == col.GetChild(i).GetComponent<Collider>())
					{
						Color color2 = col.GetChild(i).GetComponent<Renderer>().material.color;
						Character.setColor = color2;
					}
				}
			}
			else
			{
				if (Mouse.State != Mouse.States.endPress)
				{
					return;
				}
				for (int j = 0; j < col.childCount; j++)
				{
					if (Mouse.Hit.collider == col.GetChild(j).GetComponent<Collider>())
					{
						Color color3 = col.GetChild(j).GetComponent<Renderer>().material.color;
						Character.setColor = color3;
						state = 0;
						iTween.MoveTo(col.gameObject, iTween.Hash("x", -8f));
					}
				}
			}
		}
	}
}
