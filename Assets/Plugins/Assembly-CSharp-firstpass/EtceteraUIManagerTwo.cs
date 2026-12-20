using UnityEngine;

public class EtceteraUIManagerTwo : MonoBehaviour
{
	private void OnGUI()
	{
		float num = 5f;
		float left = 5f;
		float num2 = ((Screen.width < 800 && Screen.height < 800) ? 160 : 320);
		float num3 = ((Screen.width < 800 && Screen.height < 800) ? 30 : 55);
		float num4 = num3 + 3f;
		if (GUI.Button(new Rect(left, num, num2, num3), "Show Inline Web View"))
		{
			EtceteraAndroid.inlineWebViewShow("http://www.prime31.com", 160, 30, Screen.width - 160, Screen.height - 100);
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Close Inline Web View"))
		{
			EtceteraAndroid.inlineWebViewClose();
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Set Url of Inline Web View"))
		{
			EtceteraAndroid.inlineWebViewSetUrl("http://google.com");
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Set Frame of Inline Web View"))
		{
			EtceteraAndroid.inlineWebViewSetFrame(80, 50, 300, 400);
		}
		if (GUI.Button(new Rect(left, num += num4 * 2f, num2, num3), "Previous Scene"))
		{
			Application.LoadLevel("EtceteraTestScene");
		}
		left = (float)Screen.width - num2 - 5f;
		num = 5f;
		if (GUI.Button(new Rect(left, num, num2, num3), "Enable Push"))
		{
			EtceteraAndroid.urbanAirshipEnablePush();
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Activity Started"))
		{
			EtceteraAndroid.urbanAirshipActivityStarted();
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Activity Stopped"))
		{
			EtceteraAndroid.urbanAirshipActivityStopped();
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Get APID"))
		{
			string text = EtceteraAndroid.urbanAirshipGetAPID();
			Debug.Log("apid: " + text);
		}
	}
}
