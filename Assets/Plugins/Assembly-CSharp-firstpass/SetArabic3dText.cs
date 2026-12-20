using UnityArabicSupport;
using UnityEngine;

public class SetArabic3dText : MonoBehaviour
{
	public string text;

	private void Start()
	{
		ArabicFixer.UseDefaultNumbers();
		base.gameObject.GetComponent<TextMesh>().text = ArabicFixer.Fix(text);
	}

	private void Update()
	{
	}
}
