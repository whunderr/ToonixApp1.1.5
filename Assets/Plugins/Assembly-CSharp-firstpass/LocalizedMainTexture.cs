using System;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class LocalizedMainTexture : MonoBehaviour
{
	public string id;

	private Texture texture;

	private void Awake()
	{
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
		string localizedTexturePath = Localization.GetLocalizedTexturePath(id);
		if (localizedTexturePath != null && localizedTexturePath.Length >= 1)
		{
			if (this.texture != null)
			{
				Resources.UnloadAsset(this.texture);
			}
			Texture texture = Resources.Load(localizedTexturePath, typeof(Texture)) as Texture;
			if (!(texture == null))
			{
				base.GetComponent<Renderer>().material.mainTexture = (this.texture = texture);
			}
		}
	}
}
