using UnityEngine;

public class ButtonShare : MonoBehaviour
{
	private void Update()
	{
		if (Mouse.State != Mouse.States.endPress || !(Mouse.Hit.collider == base.GetComponent<Collider>()) || ShareWindow.isActive)
		{
			return;
		}
		if (EtcetraBlok.isSDCardMounted)
		{
			ShareWindow.show();
			Character.takeScreenShot();
			if (TutorialBuilder.index == 5)
			{
				TutorialBuilder.action[5] = true;
			}
		}
		else
		{
			EtcetraBlok.showToastNotification(Localization.GetLocalizedTextString("60"), 2000);
		}
	}
}
