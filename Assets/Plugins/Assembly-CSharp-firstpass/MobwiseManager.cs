using System;
using UnityEngine;

public class MobwiseManager : MonoBehaviour
{
	[Serializable]
	public class UrlMobwise
	{
		public string iPhonePortrait;

		public string iPhoneLandscape;

		public string iPadPortrait;

		public string iPadLandscape;

		public string AndroidPortrait;

		public string AndroidLandscape;
	}

	public UrlMobwise splash;

	public UrlMobwise about1;

	public UrlMobwise about2;

	public MobwiseBanner banner;

	public MobwiseBanner bannerAbout1;

	public MobwiseBanner bannerAbout2;

	public GameObject background;

	private Collider backCollider;

	private Material backMat;

	private float backAlpha;

	private string urlSplash;

	private string urlAbout1;

	private string urlAbout2;

	private static MobwiseManager inst;

	private static bool show;

	private float animTime;

	public BasicButton buttonClose;

	public BasicButton buttonMore;

	private void Awake()
	{
		if (inst != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		inst = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		backCollider = background.GetComponent<Collider>();
		backMat = background.GetComponent<Renderer>().material;
		backAlpha = backMat.color.a;
		bool flag = false;
		if (Screen.orientation == ScreenOrientation.LandscapeLeft || Screen.orientation == ScreenOrientation.LandscapeLeft || Screen.orientation == ScreenOrientation.LandscapeRight)
		{
			flag = true;
		}
		urlSplash = splash.AndroidPortrait;
		urlAbout1 = about1.AndroidPortrait;
		urlAbout2 = about2.AndroidPortrait;
		if (flag)
		{
			urlSplash = splash.AndroidLandscape;
			urlAbout1 = about1.AndroidLandscape;
			urlAbout2 = about2.AndroidLandscape;
		}
		banner.Load(urlSplash);
		bannerAbout1.Load(urlAbout1);
		bannerAbout2.Load(urlAbout2);
		Hide();
	}

	private void Update()
	{
		animTime += Time.deltaTime * (float)(show ? 1 : (-1));
		animTime = Mathf.Clamp(animTime, 0f, 1f);
		Color color = backMat.color;
		color.a = Mathf.Lerp(0f, backAlpha, animTime);
		backMat.color = color;
		if (buttonClose.click)
		{
			Hide();
		}
		if (buttonMore.click)
		{
			banner.Hide();
			bannerAbout1.Show();
			bannerAbout2.Show();
		}
	}

	public static void Show()
	{
		if (!(inst == null))
		{
			inst.banner.Show();
			inst.backCollider.enabled = true;
			show = true;
			inst.buttonClose.gameObject.active = true;
			inst.buttonMore.gameObject.active = true;
		}
	}

	public static void Hide()
	{
		if (!(inst == null))
		{
			inst.banner.Hide();
			inst.bannerAbout1.Hide();
			inst.bannerAbout2.Hide();
			inst.backCollider.enabled = false;
			show = false;
			inst.buttonClose.gameObject.active = false;
			inst.buttonMore.gameObject.active = false;
		}
	}

	public static void ShowAbout(bool background)
	{
		if (!(inst == null))
		{
			inst.bannerAbout1.Show();
			inst.bannerAbout2.Show();
			if (background)
			{
				inst.backCollider.enabled = true;
				show = true;
				inst.buttonClose.gameObject.active = true;
				inst.buttonMore.gameObject.active = true;
			}
		}
	}
}
