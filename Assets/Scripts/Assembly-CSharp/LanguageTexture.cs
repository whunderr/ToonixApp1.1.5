using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class LanguageTexture : MonoBehaviour
{
	public Texture textEN;

	public Texture textPT;

	private void Awake()
	{
		Material material = base.gameObject.GetComponent<Renderer>().material;
		string systemLanguage = EtcetraBlok.systemLanguage;
		if (systemLanguage == "eng")
		{
			material.mainTexture = textEN;
		}
		else if (systemLanguage == "por")
		{
			material.mainTexture = textPT;
		}
		Object.Destroy(this);
	}
}
