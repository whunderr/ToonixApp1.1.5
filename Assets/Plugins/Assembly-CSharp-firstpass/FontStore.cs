using System.Collections.Generic;
using UnityEngine;

public class FontStore : MonoBehaviour
{
	private struct FountCount
	{
		public int nr;

		public Font font;
	}

	private static Dictionary<string, FountCount> fonts = new Dictionary<string, FountCount>();

	public static Font GetFont(string name)
	{
		if (fonts.ContainsKey(name))
		{
			FountCount fountCount = fonts[name];
			fountCount.nr++;
			return fountCount.font;
		}
		Font font = Resources.Load("Fonts/" + name, typeof(Font)) as Font;
		if (font == null)
		{
			return null;
		}
		FountCount fountCount2 = new FountCount
		{
			nr = 0,
			font = font
		};
		return font;
	}

	public static void ReleaseFont(string name)
	{
		if (name != null && fonts.ContainsKey(name))
		{
			FountCount fountCount = fonts[name];
			fountCount.nr--;
			if (fountCount.nr < 1)
			{
				Resources.UnloadAsset(fountCount.font);
				fonts.Remove(name);
			}
		}
	}
}
