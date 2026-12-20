using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityArabicSupport;
using UnityEngine;

public class Localization : MonoBehaviour
{
	private const string PREFLANGUAGE = "PREFLANGUAGE";

	private const string PREFLANGUAGESAVED = "PREFLANGUAGESAVED";

	private static Localization inst;

	public string url;

	private static SystemLanguage defaultLang = SystemLanguage.English;

	private static SystemLanguage preferedLanguage = SystemLanguage.English;

	private Dictionary<string, LocationText> texts = new Dictionary<string, LocationText>();

	private Dictionary<string, LocationTexture> textures = new Dictionary<string, LocationTexture>();

	private Dictionary<string, LocationAudio> audios = new Dictionary<string, LocationAudio>();

	public static Action onReload;

	public static Action onPreferedLanguageChange;

	public static SystemLanguage DefaultLanguage
	{
		get
		{
			return defaultLang;
		}
	}

	public static SystemLanguage PreferedLanguage
	{
		get
		{
			return preferedLanguage;
		}
		set
		{
			if (preferedLanguage != value)
			{
				preferedLanguage = value;
				PlayerPrefs.SetString("PREFLANGUAGE", StringHelper.LanguageToString(value));
				PlayerPrefs.SetInt("PREFLANGUAGESAVED", 1);
				if (onPreferedLanguageChange != null)
				{
					onPreferedLanguageChange();
				}
			}
		}
	}

	private void Awake()
	{
		if (inst != null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (PlayerPrefs.GetInt("PREFLANGUAGESAVED", 0) == 0)
		{
			preferedLanguage = Application.systemLanguage;
		}
		else
		{
			preferedLanguage = StringHelper.StringToLanguage(PlayerPrefs.GetString("PREFLANGUAGE", "en"));
		}
		inst = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		StartCoroutine(Load());
	}

	private IEnumerator Load()
	{
		string filePath = Application.persistentDataPath + "/localizations.xml";
		while (true)
		{
			string text;
			if (File.Exists(filePath))
			{
				text = File.ReadAllText(filePath);
			}
			else
			{
				TextAsset xmlFile = Resources.Load("Language/localization") as TextAsset;
				text = xmlFile.text;
			}
			ReadData(text);
			if (url.Length < 1)
			{
				break;
			}
			using (WWW webData = new WWW(url))
			{
				yield return webData;
				if (webData.error != null)
				{
					break;
				}
				text = webData.text;
			}
			ReadData(text);
			File.WriteAllText(filePath, text);
			yield return new WaitForSeconds(300f);
		}
	}

	private void ReadData(string data)
	{
		texts.Clear();
		textures.Clear();
		audios.Clear();
		int startIndex = 0;
		int num = 0;
		startIndex = StringHelper.findIndexSubString(data, "<localization>", startIndex, 1);
		if (startIndex < 0)
		{
			return;
		}
		startIndex += 14;
		while (true)
		{
			startIndex = StringHelper.findIndexChar(data, '<', startIndex, 1) + 1;
			num = StringHelper.findIndexChar(data, '>', startIndex, 1);
			string text = data.Substring(startIndex, num - startIndex);
			startIndex = num + 1;
			switch (text)
			{
			case "default":
				num = StringHelper.findIndexChar(data, '<', startIndex, 1);
				defaultLang = StringHelper.StringToLanguage(data.Substring(startIndex, num - startIndex));
				startIndex = num;
				break;
			case "text":
				startIndex = ReadText(data, startIndex, num);
				break;
			case "texture":
				startIndex = ReadTexture(data, startIndex, num);
				break;
			case "audio":
				startIndex = ReadAudio(data, startIndex, num);
				break;
			case "/localization":
				if (onReload != null)
				{
					onReload();
				}
				return;
			}
		}
	}

	private int ReadText(string data, int index, int endIndex)
	{
		LocationText locationText = new LocationText();
		while (true)
		{
			index = StringHelper.findIndexChar(data, '<', index, 1) + 1;
			endIndex = StringHelper.findIndexChar(data, '>', index, 1);
			string text = data.Substring(index, endIndex - index);
			index = endIndex + 1;
			switch (text)
			{
			case "id":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationText.id = data.Substring(index, endIndex - index);
				index = endIndex;
				break;
			case "font":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationText.font = data.Substring(index, endIndex - index);
				index = endIndex;
				break;
			case "color":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationText.color = StringHelper.StringHexToColor(data.Substring(index, endIndex - index));
				index = endIndex;
				break;
			case "linespace":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationText.linespace = float.Parse(data.Substring(index, endIndex - index));
				index = endIndex;
				break;
			case "alignment":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationText.alignment = StringHelper.StringToAlignment(data.Substring(index, endIndex - index).ToLower());
				index = endIndex;
				break;
			case "pos":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationText.pos = StringHelper.StringToVector3(data.Substring(index, endIndex - index));
				index = endIndex;
				break;
			case "scale":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationText.scale = float.Parse(data.Substring(index, endIndex - index));
				index = endIndex;
				break;
			case "anchor":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationText.anchor = StringHelper.StringToAnchor(data.Substring(index, endIndex - index).ToLower());
				index = endIndex;
				break;
			case "/text":
				if (locationText.id.Length > 0)
				{
					texts.Add(locationText.id, locationText);
				}
				return endIndex;
			}
			if (!text.StartsWith("string "))
			{
				continue;
			}
			int num = (endIndex = StringHelper.findIndexChar(data, '<', index, 1));
			string text2 = data.Substring(index, endIndex - index);
			SystemLanguage systemLanguage = defaultLang;
			if ((index = StringHelper.findIndexSubString(text, "lang=", 0, 1)) > 0)
			{
				index += 5;
				index = StringHelper.findIndexChar(text, '"', index, 1) + 1;
				endIndex = StringHelper.findIndexChar(text, '"', index, 1);
				systemLanguage = StringHelper.StringToLanguage(text.Substring(index, endIndex - index));
			}
			index = num;
			string key = string.Empty;
			if ((index = StringHelper.findIndexSubString(text, "font=", 0, 1)) > 0)
			{
				index += 5;
				index = StringHelper.findIndexChar(text, '"', index, 1) + 1;
				endIndex = StringHelper.findIndexChar(text, '"', index, 1);
				key = text.Substring(index, endIndex - index);
			}
			bool flag = true;
			if ((index = StringHelper.findIndexSubString(text, "in=", 0, 1)) > 0)
			{
				index += 3;
				index = StringHelper.findIndexChar(text, '"', index, 1) + 1;
				endIndex = StringHelper.findIndexChar(text, '"', index, 1);
				switch (text.Substring(index, endIndex - index).ToLower())
				{
				case "0":
				case "false":
					flag = false;
					break;
				}
			}
			if (flag && systemLanguage == SystemLanguage.Arabic)
			{
				text2 = ArabicFixer.Fix(text2);
			}
			locationText.texts.Add(systemLanguage, new KeyValuePair<string, string>(key, text2));
			index = num;
		}
	}

	private int ReadTexture(string data, int index, int endIndex)
	{
		LocationTexture locationTexture = new LocationTexture();
		while (true)
		{
			index = StringHelper.findIndexChar(data, '<', index, 1) + 1;
			endIndex = StringHelper.findIndexChar(data, '>', index, 1);
			string text = data.Substring(index, endIndex - index);
			index = endIndex + 1;
			switch (text)
			{
			case "id":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationTexture.id = data.Substring(index, endIndex - index);
				index = endIndex;
				break;
			case "location":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationTexture.location = data.Substring(index, endIndex - index);
				index = endIndex;
				break;
			case "/texture":
				if (locationTexture.id.Length > 0)
				{
					textures.Add(locationTexture.id, locationTexture);
				}
				return endIndex;
			}
		}
	}

	private int ReadAudio(string data, int index, int endIndex)
	{
		LocationAudio locationAudio = new LocationAudio();
		while (true)
		{
			index = StringHelper.findIndexChar(data, '<', index, 1) + 1;
			endIndex = StringHelper.findIndexChar(data, '>', index, 1);
			string text = data.Substring(index, endIndex - index);
			index = endIndex + 1;
			switch (text)
			{
			case "id":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationAudio.id = data.Substring(index, endIndex - index);
				index = endIndex;
				break;
			case "location":
				endIndex = StringHelper.findIndexChar(data, '<', index, 1);
				locationAudio.location = data.Substring(index, endIndex - index);
				index = endIndex;
				break;
			case "/audio":
				if (locationAudio.id.Length > 0)
				{
					audios.Add(locationAudio.id, locationAudio);
				}
				return endIndex;
			}
		}
	}

	public static string GetLocalizedTextString(string id)
	{
		LocationText localizedText = GetLocalizedText(id);
		if (localizedText == null)
		{
			return string.Empty;
		}
		if (!localizedText.texts.ContainsKey(preferedLanguage))
		{
			if (!localizedText.texts.ContainsKey(defaultLang))
			{
				return string.Empty;
			}
			return localizedText.texts[defaultLang].Value;
		}
		return localizedText.texts[preferedLanguage].Value;
	}

	public static string GetLocalizedTextString(string id, SystemLanguage language)
	{
		LocationText localizedText = GetLocalizedText(id);
		if (localizedText == null)
		{
			return string.Empty;
		}
		if (!localizedText.texts.ContainsKey(language))
		{
			return string.Empty;
		}
		return localizedText.texts[language].Value;
	}

	public static LocationText GetLocalizedText(string id)
	{
		if (inst == null)
		{
			return null;
		}
		if (!inst.texts.ContainsKey(id))
		{
			return null;
		}
		return inst.texts[id];
	}

	public static string GetLocalizedTexturePath(string id)
	{
		return GetLocalizedTexturePath(id, preferedLanguage);
	}

	public static string GetLocalizedTexturePath(string id, SystemLanguage language)
	{
		if (inst == null)
		{
			return string.Empty;
		}
		if (!inst.textures.ContainsKey(id))
		{
			return string.Empty;
		}
		return "Language/Textures/" + StringHelper.LanguageToString(language) + "/" + inst.textures[id].location;
	}

	public static string GetLocalizedAudioPath(string id)
	{
		return GetLocalizedAudioPath(id, defaultLang);
	}

	public static string GetLocalizedAudioPath(string id, SystemLanguage language)
	{
		if (inst == null)
		{
			return string.Empty;
		}
		if (!inst.audios.ContainsKey(id))
		{
			return string.Empty;
		}
		return "Language/Audios/" + StringHelper.LanguageToString(language) + inst.audios[id];
	}

	public static void SetPrefDoDefault()
	{
		preferedLanguage = defaultLang;
		PlayerPrefs.SetString("PREFLANGUAGE", StringHelper.LanguageToString(preferedLanguage));
		if (onPreferedLanguageChange != null)
		{
			onPreferedLanguageChange();
		}
	}

	public static void RestoreDefault()
	{
		preferedLanguage = Application.systemLanguage;
		PlayerPrefs.SetString("PREFLANGUAGE", StringHelper.LanguageToString(Application.systemLanguage));
		PlayerPrefs.SetInt("PREFLANGUAGESAVED", 0);
		if (onPreferedLanguageChange != null)
		{
			onPreferedLanguageChange();
		}
	}
}
