using UnityEngine;

public class ButtonPressColor : MonoBehaviour
{
	public Color pressCol = Color.gray;

	public Color downCol = Color.black;

	public Vector3 punchAmount = Vector3.one;

	public float punchTime = 1.5f;

	private Color oCol = Color.white;

	private Material mat;

	[HideInInspector]
	public bool click;

	private void Start()
	{
		mat = base.GetComponent<Renderer>().material;
		oCol = mat.color;
	}

	private void Update()
	{
		click = false;
		if ((Mouse.State == Mouse.States.startPress || Mouse.State == Mouse.States.press) && Mouse.Hit.collider == base.GetComponent<Collider>())
		{
			iTween.ColorTo(base.gameObject, pressCol, 0.05f);
		}
		else if (Mouse.State == Mouse.States.endPress && Mouse.Hit.collider == base.GetComponent<Collider>())
		{
			if (punchAmount != Vector3.zero)
			{
				iTween.PunchScale(base.gameObject, punchAmount, 0.2f);
			}
			iTween.ColorTo(base.gameObject, downCol, 0.5f);
			click = true;
		}
		else if (mat.color != oCol)
		{
			iTween.ColorTo(base.gameObject, oCol, 0.1f);
		}
	}
}
