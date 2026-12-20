using UnityEngine;

public class EtcetraBlok
{
	public static AndroidJavaObject plugin;

	public static string systemLanguage;

	public static bool isSDCardMounted
	{
		get
		{
			if (plugin == null)
			{
				return true;
			}
			return plugin.Call<bool>("isSDMounted", new object[0]);
		}
	}

	public static string externalStorageFolderPath
	{
		get
		{
			return plugin.Call<string>("getExternalStorageFolderPath", new object[0]);
		}
	}

	static EtcetraBlok()
	{
		systemLanguage = "eng";
		if (Application.platform == RuntimePlatform.Android)
		{
			plugin = new AndroidJavaObject("com.blokwise.etceterablok.EtceteraBlok");
			systemLanguage = plugin.Call<string>("gettLocale", new object[0]).Substring(0, 3).ToLower();
		}
	}

	public static void Start()
	{
		plugin.Call("Start");
	}

	public static void OpenURL(string url)
	{
		plugin.Call("OpenURL", url);
	}

	public static bool OpenMailWithAttachments(string filePath, string type, string to, string title, string message)
	{
		object[] args = new object[5] { filePath, type, to, title, message };
		return plugin.Call<bool>("sendMailWithAttachments", args);
	}

	public static string saveImageToPicFolder(string path, string folder, string fileName)
	{
		object[] args = new object[3] { path, folder, fileName };
		return plugin.Call<string>("saveImageInPictureFolder", args);
	}

	public static void showToastNotification(string text, int time)
	{
		object[] args = new object[2] { text, time };
		plugin.Call("createToast", args);
	}
}
