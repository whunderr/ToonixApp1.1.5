using System.Collections;
using UnityEngine;

public class ClickMenu : MonoBehaviour
{
	public GameObject GoToonix;

	public GameObject GoMakeover;

	public GameObject GoHelp;

	public Color cor1;

	public Color cor2;

	public Color cor3;

	public CMTransition FadeIn;

	public CMTransition FadeOut;

	public GameObject fundopreto;

	public GameObject paisage;

	public GameObject toonixLogo;

	public GameObject toonix01;

	public GameObject toonix02;

	public GameObject toonix03;

	public GameObject bal01;

	public GameObject bal02;

	public GameObject bal03;

	public GameObject reactivateTutos;

	public GameObject bixim;

	public Renderer activate;

	public Renderer deactivate;

	private static ClickMenu instance;

	private static bool inGame;

	private bool canPress;

	public GameObject link;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		if (!inGame)
		{
			StartCoroutine(initialAnim());
		}
		else
		{
			mainMenuAnim();
		}
		GameSong.PlaySound(0);
	}

	private void Update()
	{
		Mouse.Instance.Update();
		if (Mouse.State != Mouse.States.endPress || !canPress || Mouse.Hit.transform == null)
		{
			return;
		}
		switch (Mouse.Hit.transform.name)
		{
		case "GoToonix":
			FadeIn.StopTransition();
			FadeIn.ResetTransition();
			FadeIn.StartTransition();
			StartCoroutine(fade("ToonixLoader"));
			canPress = false;
			GameSong.FadeOutAll();
			break;
		case "GoMakeover":
			FadeIn.ResetTransition();
			FadeIn.StopTransition();
			FadeIn.StartTransition();
			StartCoroutine(fade("AvatarLoader"));
			GameSong.FadeOutAll();
			canPress = false;
			break;
		case "GoHelp":
			StopAllCoroutines();
			gotoCredits();
			canPress = false;
			break;
		case "VolverAoMenu":
			FadeIn.ResetTransition();
			FadeIn.StopTransition();
			FadeIn.StartTransition();
			StartCoroutine(fade("NewMenu"));
			canPress = false;
			break;
		case "KeedpPlayingSite":
			break;
		case "ReactivateTutos":
			if (PlayerPrefs.GetInt("ShowTuto", 1) == 0)
			{
				PlayerPrefs.SetInt("ShowTuto", 1);
				activate.enabled = false;
				deactivate.enabled = true;
			}
			else
			{
				PlayerPrefs.SetInt("ShowTuto", 0);
				activate.enabled = true;
				deactivate.enabled = false;
			}
			break;
		}
	}

	private IEnumerator fade(string level)
	{
		yield return new WaitForSeconds(0.95f);
		Application.LoadLevel(level);
	}

	private IEnumerator initialAnim()
	{
		Camera.main.transform.position = new Vector3(-20f, 1f, -10f);
		FadeOut.StopTransition();
		FadeOut.ResetTransition();
		FadeOut.StartTransition();
		yield return new WaitForSeconds(2f);
		FadeIn.StopTransition();
		FadeIn.ResetTransition();
		FadeIn.StartTransition();
		yield return new WaitForSeconds(1f);
		inGame = true;
		mainMenuAnim();
		yield return new WaitForSeconds(6f);
		MobwiseManagerTwo.Show();
	}

	private void mainMenuAnim()
	{
		canPress = true;
		FadeOut.StopTransition();
		FadeOut.ResetTransition();
		FadeOut.StartTransition();
		Camera.main.transform.position = new Vector3(0f, 1f, -10f);
		paisage.transform.localPosition = new Vector3(0f, -13.5f, -0.1f);
		iTween.MoveTo(paisage, iTween.Hash("y", 1f, "easetype", "easeOutExpo", "delay", 0.5f, "islocal", true));
		toonixLogo.transform.localScale = Vector3.zero;
		iTween.ScaleTo(toonixLogo, iTween.Hash("scale", new Vector3(3.8f, 1f, 0.93f), "easetype", "easeOutElastic", "delay", 2f, "islocal", true));
		toonix01.transform.localScale = Vector3.zero;
		iTween.ScaleTo(toonix01, iTween.Hash("scale", new Vector3(3.387358f, 3.387358f, 3.387358f), "easetype", "easeOutElastic", "delay", 2.5f, "islocal", true));
		reactivateTutos.transform.localScale = Vector3.zero;
		if (!PlayerPrefs.HasKey("ShowTuto"))
		{
			PlayerPrefs.SetInt("ShowTuto", 1);
		}
		if (PlayerPrefs.GetInt("ShowTuto") == 0)
		{
			activate.enabled = true;
			deactivate.enabled = false;
		}
		else
		{
			activate.enabled = false;
			deactivate.enabled = true;
		}
		iTween.ScaleTo(reactivateTutos, iTween.Hash("scale", new Vector3(0.8205092f, 0.4546269f, 0.5775428f), "easetype", "easeOutElastic", "delay", 2.75f, "islocal", true));
		bixim.transform.localScale = Vector3.zero;
		iTween.ScaleTo(bixim, iTween.Hash("scale", new Vector3(3.430131f, 3.430131f, 3.430131f), "easetype", "easeOutElastic", "delay", 2.75f, "islocal", true));
		bal01.transform.localScale = Vector3.zero;
		iTween.ScaleTo(bal01, iTween.Hash("scale", new Vector3(1.9f, 1f, 1.28f), "easetype", "easeOutElastic", "delay", 3f, "islocal", true));
		toonix02.transform.localScale = Vector3.zero;
		iTween.ScaleTo(toonix02, iTween.Hash("scale", new Vector3(4.955289f, 4.955289f, 4.955289f), "easetype", "easeOutElastic", "delay", 3.5f, "islocal", true));
		bal02.transform.localScale = Vector3.zero;
		iTween.ScaleTo(bal02, iTween.Hash("scale", new Vector3(2.1f, 1f, 1.51f), "easetype", "easeOutElastic", "delay", 4f, "islocal", true));
		toonix03.transform.localScale = Vector3.zero;
		iTween.ScaleTo(toonix03, iTween.Hash("scale", new Vector3(8.51297f, 8.51297f, 8.51297f), "easetype", "easeOutElastic", "delay", 4.5f, "islocal", true));
		bal03.transform.localScale = Vector3.zero;
		iTween.ScaleTo(bal03, iTween.Hash("scale", new Vector3(2.4f, 1f, 1.56f), "easetype", "easeOutElastic", "delay", 5f, "islocal", true));
	}

	private IEnumerator doFadeOut(float time, Vector3 pos)
	{
		yield return new WaitForSeconds(time);
		FadeOut.StopTransition();
		FadeOut.ResetTransition();
		FadeOut.StartTransition();
		yield return new WaitForSeconds(0.1f);
		Camera.main.transform.position = pos;
	}

	public static void gotoMenu()
	{
		if (!(instance == null))
		{
			instance.FadeIn.StopTransition();
			instance.FadeIn.ResetTransition();
			instance.FadeIn.StartTransition();
			instance.StartCoroutine(instance.gotoMenuTime());
			GameSong.PlaySound(0);
		}
	}

	private IEnumerator gotoMenuTime()
	{
		yield return new WaitForSeconds(0.9f);
		MobwiseManagerTwo.Hide();
		mainMenuAnim();
	}

	public static void gotoHelp()
	{
		if (!(instance == null))
		{
			instance.FadeIn.StopTransition();
			instance.FadeIn.ResetTransition();
			instance.FadeIn.StartTransition();
			HelpManager.startAnimation();
			instance.StartCoroutine(instance.doFadeOut(0.9f, new Vector3(20f, 1f, -10f)));
			GameSong.PlaySound(0);
		}
	}

	public static void gotoCredits()
	{
		if (!(instance == null))
		{
			instance.FadeIn.StopTransition();
			instance.FadeIn.ResetTransition();
			instance.FadeIn.StartTransition();
			Credits.startCredits();
			instance.StartCoroutine(instance.doFadeOut(0.9f, new Vector3(40f, 1f, -10f)));
			instance.StartCoroutine(instance.ShowAboutBanner());
			GameSong.PlaySound(1);
		}
	}

	private IEnumerator ShowAboutBanner()
	{
		yield return new WaitForSeconds(1f);
		MobwiseManagerTwo.ShowAbout(false);
	}
}
