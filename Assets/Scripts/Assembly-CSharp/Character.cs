using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Character : MonoBehaviour
{
	public List<Color> colors = new List<Color>();

	public SwipeVertical colorSwipe;

	public List<ButtonBack> buttons = new List<ButtonBack>();

	public List<Renderer> picVanish = new List<Renderer>();

	public GameObject pic;

	public static Texture2D screenShot;

	private static string picPath = string.Empty;

	private static Character instance;

	private static Material mat;

	private static Color currentColor;

	private float currentVelR;

	private float currentVelG;

	private float currentVelB;

	public static Color setColor
	{
		set
		{
			currentColor = value;
		}
	}

	public static GameObject GOInstance
	{
		get
		{
			return instance.gameObject;
		}
	}

	public static string getScreenShotPath
	{
		get
		{
			return picPath;
		}
	}

	private void Awake()
	{
		if (colorSwipe == null)
		{
			Debug.LogError("A SwipeVertical object countaining a vector of colors haven't been declared, please insert a valid value in the \"Color Swipe\" variable. Script Character from the current object will be destroyed.");
			Object.Destroy(this);
			return;
		}
		instance = this;
		mat = base.gameObject.GetComponent<Renderer>().material;
		currentColor = mat.color;
		screenShot = new Texture2D(1, 1, TextureFormat.RGB24, false);
		screenShot.wrapMode = TextureWrapMode.Clamp;
		picPath = "/sdcard/MyToonix.png";
	}

	private void Start()
	{
		GameSong.PlaySound(0);
	}

	private void Update()
	{
		if (MakeManager.isShaking)
		{
			iTween.PunchScale(base.gameObject, iTween.Hash("amount", Vector3.one, "time", 0.25f));
		}
		Color color = mat.color;
		color.r = Mathf.SmoothDamp(mat.color.r, currentColor.r, ref currentVelR, 0.1f);
		color.g = Mathf.SmoothDamp(mat.color.g, currentColor.g, ref currentVelG, 0.1f);
		color.b = Mathf.SmoothDamp(mat.color.b, currentColor.b, ref currentVelB, 0.1f);
		mat.color = color;
	}

	public static void takeScreenShot()
	{
		if (!(instance == null))
		{
			instance.StartCoroutine(instance.picture());
		}
	}

	private IEnumerator picture()
	{
		Camera main = Camera.main;
		main.enabled = false;
		yield return new WaitForEndOfFrame();
		screenShot.Resize(Screen.width, Screen.height, TextureFormat.RGB24, false);
		screenShot.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
		screenShot.Apply();
		pic.GetComponent<Renderer>().material.mainTexture = screenShot;
		main.enabled = true;
	}

	public static void saveScreenShotInLibrary()
	{
		if (instance == null)
		{
			return;
		}
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
		saveScreenShotAsPNG();
#else
		saveScreenShot();
		string text = EtcetraBlok.saveImageToPicFolder(picPath, "Toonix", "Toonix.png");
		if (text == string.Empty)
		{
			EtcetraBlok.showToastNotification(Localization.GetLocalizedTextString("21"), 2000);
		}
		else
		{
			EtcetraBlok.showToastNotification(Localization.GetLocalizedTextString("22") + text, 2000);
		}
		deleteScreenShot();
#endif
	}

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
	private const int OFN_OVERWRITEPROMPT = 2;

	private const int OFN_HIDEREADONLY = 4;

	private const int OFN_NOCHANGEDIR = 8;

	private const int OFN_PATHMUSTEXIST = 2048;

	private const int OFN_EXPLORER = 524288;

	[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
	private struct OpenFileName
	{
		public int lStructSize;

		public System.IntPtr hwndOwner;

		public System.IntPtr hInstance;

		public string lpstrFilter;

		public string lpstrCustomFilter;

		public int nMaxCustFilter;

		public int nFilterIndex;

		public System.Text.StringBuilder lpstrFile;

		public int nMaxFile;

		public string lpstrFileTitle;

		public int nMaxFileTitle;

		public string lpstrInitialDir;

		public string lpstrTitle;

		public int Flags;

		public short nFileOffset;

		public short nFileExtension;

		public string lpstrDefExt;

		public System.IntPtr lCustData;

		public System.IntPtr lpfnHook;

		public string lpTemplateName;

		public System.IntPtr pvReserved;

		public int dwReserved;

		public int FlagsEx;
	}

	[System.Runtime.InteropServices.DllImport("comdlg32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
	private static extern bool GetSaveFileName(ref OpenFileName ofn);

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern System.IntPtr GetActiveWindow();

	private static string ShowSaveToonixDialog()
	{
		OpenFileName openFileName = default(OpenFileName);
		openFileName.lStructSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(OpenFileName));
		openFileName.hwndOwner = GetActiveWindow();
		openFileName.lpstrFilter = "PNG Image (*.png)\0*.png\0All Files (*.*)\0*.*\0\0";
		openFileName.nFilterIndex = 1;
		openFileName.lpstrFile = new System.Text.StringBuilder(1024);
		openFileName.lpstrFile.Append("MyToonix.png");
		openFileName.nMaxFile = 1024;
		openFileName.lpstrTitle = "Save Toonix as PNG";
		openFileName.lpstrDefExt = "png";
		openFileName.Flags = OFN_OVERWRITEPROMPT | OFN_PATHMUSTEXIST | OFN_EXPLORER | OFN_NOCHANGEDIR | OFN_HIDEREADONLY;
		try
		{
			openFileName.lpstrInitialDir = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyPictures);
		}
		catch
		{
		}
		if (!GetSaveFileName(ref openFileName))
		{
			return null;
		}
		return openFileName.lpstrFile.ToString();
	}

	private static void saveScreenShotAsPNG()
	{
		if (screenShot == null || screenShot.width <= 1 || screenShot.height <= 1)
		{
			Debug.LogWarning("Toonix screenshot is not ready yet.");
			return;
		}
		string text = ShowSaveToonixDialog();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			File.WriteAllBytes(text, screenShot.EncodeToPNG());
			Debug.Log("Saved Toonix PNG to " + text);
		}
		catch (System.Exception ex)
		{
			Debug.LogError("Could not save Toonix PNG: " + ex.Message);
		}
	}
#endif

	private void OnDestroy()
	{
		if (EtcetraBlok.isSDCardMounted)
		{
			deleteScreenShot();
		}
	}

	public static void saveScreenShot()
	{
		File.WriteAllBytes(picPath, screenShot.EncodeToPNG());
	}

	public static void deleteScreenShot()
	{
		if (File.Exists(picPath))
		{
			File.Delete(picPath);
		}
	}
}
