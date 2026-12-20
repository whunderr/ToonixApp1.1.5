using System.Collections.Generic;
using UnityEngine;

public class TwitterGUIManager : MonoBehaviour
{
	public bool canUseTweetSheet;

	private void Start()
	{
		canUseTweetSheet = TwitterBinding.isTweetSheetSupported() && TwitterBinding.canUserTweet();
		ScreenCapture.CaptureScreenshot(FacebookGUIManager.screenshotFilename);
	}

	private void completionHandler(string error, object result)
	{
		if (error != null)
		{
			Debug.LogError(error);
		}
		else
		{
			ResultLogger.logObject(result);
		}
	}

	private void OnGUI()
	{
		float num = 5f;
		float left = 5f;
		float num2 = ((Screen.width < 960 && Screen.height < 960) ? 160 : 320);
		float num3 = ((Screen.width < 960 && Screen.height < 960) ? 30 : 70);
		float num4 = num3 + 10f;
		if (GUI.Button(new Rect(left, num, num2, num3), "Initialize Twitter"))
		{
			TwitterBinding.init("INSERT_YOUR_INFO_HERE", "INSERT_YOUR_INFO_HERE");
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Is Logged In?"))
		{
			bool flag = TwitterBinding.isLoggedIn();
			Debug.Log("Twitter is logged in: " + flag);
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Logged in Username"))
		{
			string text = TwitterBinding.loggedInUsername();
			Debug.Log("Twitter username: " + text);
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Login with Oauth"))
		{
			TwitterBinding.showOauthLoginDialog();
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Logout"))
		{
			TwitterBinding.logout();
		}
		if (GUI.Button(new Rect(left, num += num4 * 2f, num2, num3), "Facebook..."))
		{
			Application.LoadLevel("FacebookTestScene");
		}
		left = (float)Screen.width - num2 - 5f;
		num = 5f;
		if (GUI.Button(new Rect(left, num, num2, num3), "Post Status Update"))
		{
			TwitterBinding.postStatusUpdate("im posting this from Unity: " + Time.deltaTime);
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Show Tweet Sheet"))
		{
			string pathToImage = Application.persistentDataPath + "/" + FacebookGUIManager.screenshotFilename;
			TwitterBinding.showTweetComposer("I'm posting this from Unity with a fancy image: " + Time.deltaTime, pathToImage);
		}
		if (canUseTweetSheet && GUI.Button(new Rect(left, num += num4, num2, num3), "Post Status Update + Image"))
		{
			string pathToImage2 = Application.persistentDataPath + "/" + FacebookGUIManager.screenshotFilename;
			TwitterBinding.postStatusUpdate("I'm posting this from Unity with a fancy image: " + Time.deltaTime, pathToImage2);
		}
		if (GUI.Button(new Rect(left, num += num4, num2, num3), "Custom Request"))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("status", "word up with a boogie boogie update");
			TwitterBinding.performRequest("POST", "/statuses/update.json", dictionary);
		}
	}
}
