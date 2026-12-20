using UnityEngine;

public class MobwiseManagerTwo : MonoBehaviour
{
	public GameObject banner;

	public GameObject bannerAbout1;

	public GameObject bannerAbout2;

	public GameObject background;

	private Collider backCollider;

	private Material backMat;

	private float backAlpha;

	private static MobwiseManagerTwo inst;

	private static bool show;

	private float animTime;

	public BasicButton buttonClose;

	public BasicButton buttonMore;

	private void Awake()
	{
		if (inst != null)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		inst = this;
		Object.DontDestroyOnLoad(base.gameObject);
		backCollider = background.GetComponent<Collider>();
		backMat = background.GetComponent<Renderer>().material;
		backAlpha = backMat.color.a;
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
			banner.active = false;
			bannerAbout1.active = true;
			bannerAbout2.active = true;
		}
	}

	public static void Show()
	{
		if (!(inst == null))
		{
			inst.banner.active = true;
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
			inst.banner.active = false;
			inst.bannerAbout1.active = false;
			inst.bannerAbout2.active = false;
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
			inst.bannerAbout1.active = true;
			inst.bannerAbout2.active = true;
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
