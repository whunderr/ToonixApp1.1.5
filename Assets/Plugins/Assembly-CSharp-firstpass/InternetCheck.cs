using UnityEngine;

public class InternetCheck
{
	public static AndroidJavaObject plugin;

	static InternetCheck()
	{
		plugin = new AndroidJavaObject("com.herbert.InternetCheck");
	}

	public static bool Check()
	{
		return Application.internetReachability != NetworkReachability.NotReachable;
	}
}
