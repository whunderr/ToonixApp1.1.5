using UnityArabicSupport;
using UnityEngine;

public class SetArabicTextExample : MonoBehaviour
{
	public string text;

	private void Start()
	{
		ArabicFixer.UseDefaultNumbers();
		UnityEngine.UI.Text component = base.gameObject.GetComponent<UnityEngine.UI.Text>();
		if ((bool)component)
		{
			component.text = "This sentence (wrong display):\n" + text + "\n\nWill appear correctly as:\n" + ArabicFixer.Fix(text);
		}
	}

	private void Update()
	{
	}
}
