using UnityArabicSupport;
using UnityEngine;

public class SetArabic3dTextHindu : MonoBehaviour
{
	public string text;

	private void Start()
	{
		ArabicFixer.UseHinduNumbers();
		base.gameObject.GetComponent<TextMesh>().text = ArabicFixer.Fix(text);
	}

	private void Update()
	{
	}
}
