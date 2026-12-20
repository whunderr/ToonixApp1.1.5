using System.Collections.Generic;
using UnityEngine;

public class AnimCounter : MonoBehaviour
{
	public TextMesh texto;

	public TextMesh TxtReveal;

	public int numeroAnims;

	public int animsDescobertas;

	public List<string> listaAnims = new List<string>();

	public GameObject toonix;

	public GameObject xpMeter;

	public Texture2D l1;

	public Texture2D l2;

	public Texture2D l3;

	public Texture2D l4;

	public int AnimsNaoUsadas = 22;

	private string unblockS = " desbloqueada!!";

	private string deS = " de ";

	private void Start()
	{
		numeroAnims = 24;
		texto.text = 0 + " de " + numeroAnims.ToString();
		unblockS = Localization.GetLocalizedTextString("29");
		deS = Localization.GetLocalizedTextString("55");
		xpMeter.gameObject.GetComponent<Renderer>().material.mainTexture = l1;
	}

	public void showXpMeter(Texture2D tex)
	{
	}

	public void firedAnimation(string animation)
	{
		if (!listaAnims.Contains(animation))
		{
			listaAnims.Add(animation);
			animsDescobertas++;
			if (Localization.PreferedLanguage == SystemLanguage.Arabic)
			{
				texto.text = numeroAnims + deS + animsDescobertas;
			}
			else
			{
				texto.text = animsDescobertas + deS + numeroAnims;
			}
			showText(animation);
			iTween.FadeTo(xpMeter.gameObject, iTween.Hash("alpha", 1, "time", 0.5f));
			iTween.FadeTo(xpMeter.gameObject, iTween.Hash("alpha", 0, "time", 1, "delay", 2.5f));
			iTween.FadeTo(texto.gameObject, iTween.Hash("alpha", 1, "time", 0.5f));
			iTween.FadeTo(texto.gameObject, iTween.Hash("alpha", 0, "time", 1, "delay", 2.5f));
			if (animsDescobertas == Mathf.FloorToInt(numeroAnims / 4) * 1)
			{
				xpMeter.gameObject.GetComponent<Renderer>().material.mainTexture = l1;
			}
			if (animsDescobertas == Mathf.FloorToInt(numeroAnims / 4) * 2)
			{
				xpMeter.gameObject.GetComponent<Renderer>().material.mainTexture = l2;
			}
			if (animsDescobertas == Mathf.FloorToInt(numeroAnims / 4) * 3)
			{
				xpMeter.gameObject.GetComponent<Renderer>().material.mainTexture = l3;
			}
			if (animsDescobertas == Mathf.FloorToInt(numeroAnims / 4) * 4)
			{
				xpMeter.gameObject.GetComponent<Renderer>().material.mainTexture = l4;
			}
		}
	}

	private void showText(string anim)
	{
		TxtReveal.text = anim + unblockS;
		iTween.FadeTo(TxtReveal.gameObject, iTween.Hash("alpha", 1, "time", 0.5f));
		iTween.ShakeRotation(TxtReveal.gameObject, iTween.Hash("amount", new Vector3(8f, 8f, 3f), "time", 1));
		iTween.FadeTo(TxtReveal.gameObject, iTween.Hash("alpha", 0, "time", 1, "delay", 1.5f));
	}
}
