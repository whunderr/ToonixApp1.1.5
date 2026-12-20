using System;
using UnityEngine;

[RequireComponent(typeof(TextMesh))]
public class LocalizedText : MonoBehaviour
{
	public string id;

	private TextMesh text;

	private Vector3 oPos;

	private string oldText;

	private Font font;

	private void Awake()
	{
		text = GetComponent<TextMesh>();
		oPos = base.transform.localPosition;
		Localization.onReload = (Action)Delegate.Combine(Localization.onReload, new Action(OnLoadLanguage));
		Localization.onPreferedLanguageChange = (Action)Delegate.Combine(Localization.onPreferedLanguageChange, new Action(OnLoadLanguage));
	}

	private void OnDestroy()
	{
		Localization.onReload = (Action)Delegate.Remove(Localization.onReload, new Action(OnLoadLanguage));
		Localization.onPreferedLanguageChange = (Action)Delegate.Remove(Localization.onPreferedLanguageChange, new Action(OnLoadLanguage));
	}

	private void Start()
	{
		OnLoadLanguage();
	}

	private void OnLoadLanguage()
	{
		LocationText localizedText = Localization.GetLocalizedText(id);
		if (localizedText == null)
		{
			return;
		}
		SystemLanguage key = Localization.PreferedLanguage;
		if (!localizedText.texts.ContainsKey(key))
		{
			if (!localizedText.texts.ContainsKey(Localization.DefaultLanguage))
			{
				return;
			}
			key = Localization.DefaultLanguage;
		}
		if (!localizedText.texts[key].Key.Equals(oldText))
		{
			font = null;
			FontStore.ReleaseFont(oldText);
			font = FontStore.GetFont(oldText = localizedText.texts[key].Key);
			if (font == null)
			{
				font = FontStore.GetFont(oldText = localizedText.font);
			}
		}
		if (font != null)
		{
			text.font = font;
			base.GetComponent<Renderer>().material = font.material;
		}
		text.text = localizedText.texts[key].Value;
		base.GetComponent<Renderer>().material.color = localizedText.color;
		text.alignment = localizedText.alignment;
		text.lineSpacing = localizedText.linespace;
		text.anchor = localizedText.anchor;
		text.characterSize = localizedText.scale * 0.1f;
		base.transform.localPosition = oPos + localizedText.pos;
	}
}
