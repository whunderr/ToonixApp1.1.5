using UnityEngine;

public class PNGEncoder
{
	public static AndroidJavaObject plugin;

	static PNGEncoder()
	{
		plugin = new AndroidJavaObject("com.herbert.PNGEncoder");
	}

	public static void EncodeAndSave(Texture2D texture, string fileName)
	{
		Color32[] pixels = texture.GetPixels32();
		byte[] array = new byte[pixels.Length * 3];
		int num = 0;
		Color32[] array2 = pixels;
		for (int i = 0; i < array2.Length; i++)
		{
			Color32 color = array2[i];
			array[num++] = color.r;
			array[num++] = color.g;
			array[num++] = color.b;
		}
		object[] args = new object[4] { array, texture.width, texture.height, fileName };
		plugin.Call("EncodeAndSave", args);
	}
}
