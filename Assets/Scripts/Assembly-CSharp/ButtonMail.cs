using UnityEngine;

public class ButtonMail : MonoBehaviour
{
	public static string netMess = string.Empty;

	private void Awake()
	{
		netMess = Localization.GetLocalizedTextString("17");
	}

	private void Update()
	{
		if (Mouse.State != Mouse.States.endPress || !(Mouse.Hit.collider == base.GetComponent<Collider>()))
		{
			return;
		}
		if (!InternetCheck.Check())
		{
			EtcetraBlok.showToastNotification(Localization.GetLocalizedTextString("17"), 5);
			return;
		}
		Character.saveScreenShot();
		if (!EtcetraBlok.OpenMailWithAttachments("file://" + Character.getScreenShotPath, "image/png", string.Empty, Localization.GetLocalizedTextString("18"), Localization.GetLocalizedTextString("19")))
		{
			EtcetraBlok.showToastNotification(Localization.GetLocalizedTextString("20"), 5);
		}
	}
}
