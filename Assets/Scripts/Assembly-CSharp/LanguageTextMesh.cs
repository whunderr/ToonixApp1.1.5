using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TextMesh))]
public class LanguageTextMesh : MonoBehaviour
{
	public List<LangText> translations = new List<LangText>();

	private void Awake()
	{
		TextMesh component = GetComponent<TextMesh>();
		string systemLanguage = EtcetraBlok.systemLanguage;
		foreach (LangText translation in translations)
		{
			bool flag = false;
			foreach (string language in translation.languages)
			{
				if (language.ToLower() == systemLanguage)
				{
					flag = true;
					component.text = translation.translation;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		Object.Destroy(this);
	}
}
