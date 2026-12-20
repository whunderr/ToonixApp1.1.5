using System.Collections.Generic;
using UnityEngine;

public class HelpManager : MonoBehaviour
{
	private static HelpManager instance;

	public List<GameObject> objs = new List<GameObject>();

	private List<Vector3> sizes = new List<Vector3>();

	public GameObject paisage;

	public GameObject toonix;

	private bool canPress;

	private bool pressCredits;

	private void Awake()
	{
		instance = this;
		foreach (GameObject obj in objs)
		{
			sizes.Add(obj.transform.localScale);
		}
	}

	public static void startAnimation()
	{
		if (!(instance == null))
		{
			instance.animate();
		}
	}

	private void animate()
	{
		canPress = true;
		iTween.MoveTo(paisage, iTween.Hash("position", paisage.transform.localPosition, "easetype", "easeOutExpo", "delay", 1.2f, "islocal", true));
		paisage.transform.localPosition = new Vector3(0f, -13.5f, -0.1f);
		toonix.transform.localScale = Vector3.zero;
		iTween.ScaleTo(toonix, iTween.Hash("scale", new Vector3(7.495302f, 7.495302f, 7.495302f), "easetype", "easeOutElastic", "delay", 1.5f, "islocal", true));
		for (int i = 0; i < objs.Count; i++)
		{
			iTween.Stop(objs[i]);
			iTween.ScaleTo(objs[i], iTween.Hash("scale", sizes[i], "easetype", "easeOutElastic", "time", 0.5f, "delay", (float)i * 0.2f + 1.5f));
			objs[i].transform.localScale = Vector3.zero;
		}
	}

	private void Update()
	{
		if (Mouse.State != Mouse.States.endPress)
		{
			return;
		}
		if (canPress)
		{
			switch (Mouse.Hit.transform.name)
			{
			case "ButtonBackHelp":
				canPress = false;
				ClickMenu.gotoMenu();
				break;
			case "ButtonCreditsHelp":
				canPress = false;
				pressCredits = true;
				ClickMenu.gotoCredits();
				break;
			}
		}
		if (Mouse.Hit.transform != null && Mouse.Hit.transform.name == "ButtonBackCredits" && pressCredits)
		{
			pressCredits = false;
			ClickMenu.gotoHelp();
		}
	}
}
