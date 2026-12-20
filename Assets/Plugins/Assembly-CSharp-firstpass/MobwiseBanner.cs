using System.Collections;
using System.IO;
using UnityEngine;

[RequireComponent(typeof(BasicButton))]
public class MobwiseBanner : MonoBehaviour
{
	public string backupID;

	private string url;

	private string backupPath;

	private string linkUrl;

	private BasicButton button;

	private bool canShow;

	private void Awake()
	{
		base.GetComponent<Renderer>().enabled = false;
		base.enabled = false;
		button = GetComponent<BasicButton>();
		base.GetComponent<Collider>().enabled = false;
	}

	private void Update()
	{
		if (button.click)
		{
			base.GetComponent<Renderer>().material.color = Color.white * 0.75f;
			EtceteraAndroid.showWebView(linkUrl);
		}
	}

	public void Load(string link)
	{
		url = link;
		backupPath = Application.persistentDataPath + "/Banner" + backupID + ".xml";
		StartCoroutine(LoadBanner());
	}

	private IEnumerator LoadBanner()
	{
		string text = string.Empty;
		using (WWW data = new WWW(url))
		{
			yield return data;
			if (data.error != null)
			{
				if (!File.Exists(backupPath))
				{
					yield break;
				}
				text = File.ReadAllText(backupPath);
			}
			else
			{
				text = data.text;
				if (!text.StartsWith("<?xml"))
				{
					if (!File.Exists(backupPath))
					{
						yield break;
					}
					text = File.ReadAllText(backupPath);
				}
				else
				{
					File.WriteAllText(backupPath, text);
				}
			}
		}
		int index = 0;
		int endIndex = 0;
		index = StringHelper.findIndexSubString(text, "<Banner>", index, 1);
		if (index < 0)
		{
			yield break;
		}
		index += 9;
		while (true)
		{
			index = StringHelper.findIndexChar(text, '<', index, 1) + 1;
			endIndex = StringHelper.findIndexChar(text, '>', index, 1);
			string tag = text.Substring(index, endIndex - index);
			index = endIndex + 1;
			switch (tag)
			{
			case "Root":
				endIndex = StringHelper.findIndexChar(text, '<', index, 1);
				StartCoroutine(LoadImage(text.Substring(index, endIndex - index)));
				index = endIndex;
				break;
			case "URL":
				endIndex = StringHelper.findIndexChar(text, '<', index, 1);
				linkUrl = text.Substring(index, endIndex - index);
				index = endIndex;
				base.enabled = true;
				break;
			case "/Banner":
				yield break;
			}
		}
	}

	private IEnumerator LoadImage(string link)
	{
		Texture2D tex = new Texture2D(0, 0, TextureFormat.RGB24, false);
		using (WWW data = new WWW(link))
		{
			yield return data;
			if (data.error != null)
			{
				yield break;
			}
			tex.LoadImage(data.bytes);
		}
		base.GetComponent<Renderer>().material.mainTexture = tex;
		base.transform.localScale = new Vector3((float)tex.width * 0.01f, (float)tex.height * 0.01f, 1f);
		if (canShow)
		{
			base.GetComponent<Renderer>().enabled = true;
		}
	}

	public void Show()
	{
		canShow = true;
		if (base.GetComponent<Renderer>().material.mainTexture != null)
		{
			base.GetComponent<Renderer>().enabled = true;
		}
		base.GetComponent<Collider>().enabled = true;
	}

	public void Hide()
	{
		canShow = false;
		base.GetComponent<Renderer>().enabled = false;
		base.GetComponent<Collider>().enabled = false;
	}
}
