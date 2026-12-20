using UnityEngine;

public class StringHelper
{
	public static int findIndexSubString(string text, string pattern, int startIndex, int index)
	{
		return findIndexSubString(text, pattern, startIndex, index, text.Length - pattern.Length - 1);
	}

	public static int findIndexSubString(string text, string pattern, int startIndex, int index, int endIndex)
	{
		int length = pattern.Length;
		int num = startIndex;
		bool flag = false;
		for (int i = 0; i < index; i++)
		{
			if (flag)
			{
				num += length;
			}
			for (int j = num; j <= endIndex; j++)
			{
				flag = false;
				if (text[j] == pattern[0])
				{
					for (int k = 1; k < length; k++)
					{
						if (text[j + k] == pattern[k])
						{
							flag = true;
							continue;
						}
						flag = false;
						break;
					}
				}
				num = j;
				if (flag)
				{
					break;
				}
			}
		}
		return (!flag) ? (-1) : num;
	}

	public static int findIndexChar(string text, char pattern, int startIndex, int index)
	{
		int length = text.Length;
		int num = startIndex;
		bool flag = false;
		for (int i = 0; i < index; i++)
		{
			if (flag)
			{
				num++;
			}
			for (int j = num; j <= length - 1; j++)
			{
				flag = false;
				if (text[j] == pattern)
				{
					flag = true;
					num = j;
					break;
				}
			}
		}
		return (!flag) ? (-1) : num;
	}

	public static string removeCharacter(string text, char ch)
	{
		char[] array = new char[text.Length];
		int num = 0;
		foreach (char c in text)
		{
			if (c != ch)
			{
				array[num] = c;
				num++;
			}
		}
		return new string(array, 0, num);
	}

	public static int findIndexSubString(char[] text, string pattern, int startIndex, int index)
	{
		return findIndexSubString(text, pattern, startIndex, index, text.Length - pattern.Length);
	}

	public static int findIndexSubString(char[] text, string pattern, int startIndex, int index, int endIndex)
	{
		int length = pattern.Length;
		int num = startIndex;
		bool flag = false;
		for (int i = 0; i < index; i++)
		{
			if (flag)
			{
				num += length;
			}
			for (int j = num; j <= endIndex; j++)
			{
				flag = false;
				if (text[j] == pattern[0])
				{
					for (int k = 1; k < length; k++)
					{
						if (text[j + k] == pattern[k])
						{
							flag = true;
							continue;
						}
						flag = false;
						break;
					}
				}
				num = j;
				if (flag)
				{
					break;
				}
			}
		}
		return (!flag) ? (-1) : num;
	}

	public static int findIndexChar(char[] text, char pattern, int startIndex, int index)
	{
		int num = text.Length;
		int num2 = startIndex;
		bool flag = false;
		for (int i = 0; i < index; i++)
		{
			if (flag)
			{
				num2++;
			}
			for (int j = num2; j <= num - 1; j++)
			{
				flag = false;
				if (text[j] == pattern)
				{
					flag = true;
					num2 = j;
					break;
				}
			}
		}
		return (!flag) ? (-1) : num2;
	}

	public static string removeCharacter(char[] text, char ch)
	{
		char[] array = new char[text.Length];
		int num = 0;
		foreach (char c in text)
		{
			if (c != ch)
			{
				array[num] = c;
				num++;
			}
		}
		return new string(array, 0, num);
	}

	public static char[] substring(char[] text, int index, int lenght)
	{
		char[] array = new char[lenght];
		int num = index;
		for (int i = 0; i < lenght; i++)
		{
			array[i] = text[num];
			num++;
		}
		return array;
	}

	public static string removeHTMLCodes(string subs)
	{
		subs = subs.Replace("\n", string.Empty);
		subs = subs.Replace("\t", string.Empty);
		subs = subs.Replace("<p>", string.Empty);
		subs = subs.Replace("</p>", "\n");
		subs = subs.Replace("<br />", "\n");
		subs = subs.Replace("<br/>", "\n");
		subs = subs.Replace("<b>", "\n");
		subs = subs.Replace("</b>", "\n");
		subs = subs.Replace("&#8220;", "\"");
		subs = subs.Replace("&#8221;", "\"");
		subs = subs.Replace("&#8243;", "\"");
		subs = subs.Replace("&#8216;", "'");
		subs = subs.Replace("&#8217;", "'");
		subs = subs.Replace("&#8211;", "-");
		subs = subs.Replace("&nbsp;", " ");
		subs = subs.Replace("<strong>", string.Empty);
		subs = subs.Replace("</strong>", string.Empty);
		subs = subs.Replace("<a>", string.Empty);
		subs = subs.Replace("</a>", string.Empty);
		subs = subs.Replace("<em>", string.Empty);
		subs = subs.Replace("</em>", string.Empty);
		subs = subs.Replace("_blank", string.Empty);
		while (true)
		{
			int num = findIndexSubString(subs, "<a ", 0, 1);
			if (num < 0)
			{
				break;
			}
			int num2 = findIndexChar(subs, '>', num + 9, 1) + 1;
			subs = subs.Remove(num, num2 - num);
		}
		return subs;
	}

	public static string StringBreaker(string input, int lineLenght)
	{
		char[] array = input.ToCharArray();
		int num = 1;
		int num2 = lineLenght;
		int num3 = num;
		while (num2 < array.Length)
		{
			bool flag = false;
			for (int i = num3; i < num2; i++)
			{
				if (array[i] == '\n')
				{
					num3 = i + 1;
					num2 = num3 + lineLenght;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			bool flag2 = false;
			for (int num4 = num2; num4 > num3; num4--)
			{
				if (array[num4] == ' ')
				{
					array[num4] = '\n';
					num3 = num4 + 1;
					num2 = num3 + lineLenght;
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				num3 += lineLenght;
				num2 = num3 + lineLenght;
			}
		}
		return new string(array);
	}

	public static int ReturnCounter(string text)
	{
		int num = 0;
		foreach (char c in text)
		{
			if (c == '\n')
			{
				num++;
			}
		}
		return num;
	}

	public static Color StringHexToColor(string color)
	{
		if (color.StartsWith("0x"))
		{
			color = color.Remove(0, 2);
		}
		float r = ((float)HexToInt(color[1]) + (float)HexToInt(color[0]) * 16f) / 255f;
		float g = ((float)HexToInt(color[3]) + (float)HexToInt(color[2]) * 16f) / 255f;
		float b = ((float)HexToInt(color[5]) + (float)HexToInt(color[4]) * 16f) / 255f;
		float a = ((color.Length <= 6) ? 1f : (((float)HexToInt(color[7]) + (float)HexToInt(color[6]) * 16f) / 255f));
		return new Color(r, g, b, a);
	}

	private static int HexToInt(char h)
	{
		switch (h)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		case 'A':
		case 'a':
			return 10;
		case 'B':
		case 'b':
			return 11;
		case 'C':
		case 'c':
			return 12;
		case 'D':
		case 'd':
			return 13;
		case 'E':
		case 'e':
			return 14;
		case 'F':
		case 'f':
			return 15;
		default:
			return 0;
		}
	}

	public static TextAlignment StringToAlignment(string alignment)
	{
		switch (alignment)
		{
		case "center":
			return TextAlignment.Center;
		default:
			return TextAlignment.Left;
		case "right":
			return TextAlignment.Right;
		}
	}

	public static Vector3 StringToVector3(string vector)
	{
		int num = findIndexChar(vector, ',', 0, 1) + 1;
		int num2 = findIndexChar(vector, ',', num, 1) + 1;
		int length = vector.Length;
		return new Vector3(float.Parse(vector.Substring(0, num - 1)), float.Parse(vector.Substring(num, num2 - 1 - num)), float.Parse(vector.Substring(num2, length - num2)));
	}

	public static TextAnchor StringToAnchor(string anchor)
	{
		switch (anchor)
		{
		default:
			return TextAnchor.UpperLeft;
		case "uc":
			return TextAnchor.UpperCenter;
		case "ur":
			return TextAnchor.UpperRight;
		case "ml":
			return TextAnchor.MiddleLeft;
		case "mc":
			return TextAnchor.MiddleCenter;
		case "mr":
			return TextAnchor.MiddleRight;
		case "ll":
			return TextAnchor.LowerLeft;
		case "lc":
			return TextAnchor.LowerCenter;
		case "lr":
			return TextAnchor.LowerRight;
		}
	}

	public static SystemLanguage StringToLanguage(string language)
	{
		switch (language)
		{
		case "pt":
			return SystemLanguage.Portuguese;
		case "es":
			return SystemLanguage.Spanish;
		default:
			return SystemLanguage.English;
		case "fr":
			return SystemLanguage.French;
		case "it":
			return SystemLanguage.Italian;
		case "ru":
			return SystemLanguage.Russian;
		case "ar":
			return SystemLanguage.Arabic;
		case "tr":
			return SystemLanguage.Turkish;
		case "de":
			return SystemLanguage.Dutch;
		}
	}

	public static string LanguageToString(SystemLanguage language)
	{
		switch (language)
		{
		case SystemLanguage.Portuguese:
			return "pt";
		case SystemLanguage.Spanish:
			return "es";
		default:
			return "en";
		case SystemLanguage.French:
			return "fr";
		case SystemLanguage.Italian:
			return "it";
		case SystemLanguage.Russian:
			return "ru";
		case SystemLanguage.Arabic:
			return "ar";
		case SystemLanguage.Turkish:
			return "tr";
		case SystemLanguage.Dutch:
			return "de";
		}
	}
}
