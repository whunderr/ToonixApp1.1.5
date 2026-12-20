using System.Collections.Generic;
using UnityEngine;

public class TutorialBuilder : MonoBehaviour
{
	public ButtonPressColor exit;

	public ButtonPressColor noMore;

	public List<GameObject> texts;

	public List<GameObject> ballons;

	public static List<bool> action = new List<bool>();

	private List<Vector3> scaleBackText = new List<Vector3>();

	private List<Vector3> scaleBackBall = new List<Vector3>();

	private float timmer;

	public static int index = 0;

	private static TutorialBuilder inst;

	private void Awake()
	{
		inst = this;
	}

	private void Start()
	{
		if (PlayerPrefs.GetInt("ShowTuto", 1) == 0)
		{
			completeDestroy();
		}
		index = 0;
		action = new List<bool>();
		for (int i = 0; i < texts.Count; i++)
		{
			action.Add(false);
		}
		for (int j = 0; j < texts.Count; j++)
		{
			scaleBackText.Add(texts[j].transform.localScale);
			texts[j].transform.localScale = Vector3.zero;
		}
		for (int k = 0; k < ballons.Count; k++)
		{
			scaleBackBall.Add(ballons[k].transform.localScale);
			ballons[k].transform.localScale = Vector3.zero;
		}
		iTween.ColorTo(base.gameObject, iTween.Hash("a", 0, "easetype", "easeInQuad", "OnComplete", "completeDestroy", "time", 0.5f, "delay", texts.Count * 10 + 5));
	}

	private void Update()
	{
		if (exit.click)
		{
			Hide();
		}
		else if (noMore.click)
		{
			iTween.ColorTo(base.gameObject, iTween.Hash("a", 0, "easetype", "easeInQuad", "OnComplete", "completeDestroy", "time", 0.5f));
			PlayerPrefs.SetInt("ShowTuto", 0);
		}
		if (timmer == 0f)
		{
			iTween.ScaleTo(texts[index], iTween.Hash("scale", scaleBackText[index], "easetype", "easeInOutExpo", "time", 1f));
			iTween.ScaleTo(ballons[index], iTween.Hash("scale", scaleBackBall[index], "easetype", "easeInOutExpo", "time", 1f));
			timmer += Time.deltaTime;
		}
		else if (timmer >= 10f || action[index])
		{
			iTween.ScaleTo(texts[index], iTween.Hash("scale", Vector3.zero, "easetype", "easeInOutExpo", "time", 1f));
			iTween.ScaleTo(ballons[index], iTween.Hash("scale", Vector3.zero, "easetype", "easeInOutExpo", "time", 1f));
			if (index < texts.Count - 1)
			{
				index++;
				timmer = 0f;
				return;
			}
			index = 0;
			iTween.ColorTo(base.gameObject, iTween.Hash("0", 0, "easetype", "easeInQuad", "OnComplete", "completeDestroy", "time", 0.5f));
			timmer = -100f;
		}
		else
		{
			timmer += Time.deltaTime;
		}
	}

	private void completeDestroy()
	{
		Object.Destroy(base.gameObject);
		Object.Destroy(this);
	}

	public static void Hide()
	{
		if (!(inst == null))
		{
			iTween.ColorTo(inst.gameObject, iTween.Hash("a", 0, "easetype", "easeInQuad", "OnComplete", "completeDestroy", "time", 0.5f));
		}
	}
}
