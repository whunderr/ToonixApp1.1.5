using UnityArabicSupport;
using UnityEngine;

public class SetArabicText : MonoBehaviour
{
	public string text;

	private void Start()
	{
		UnityEngine.UI.Text component = base.gameObject.GetComponent<UnityEngine.UI.Text>();
		if ((bool)component)
		{
			component.text = ArabicFixer.Fix(text);
		}
	}

	private void Update()
	{
	}
}
