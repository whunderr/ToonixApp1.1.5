using System;
using UnityArabicSupport;
using UnityEngine;

[Serializable]
public class JavaScriptSetArabicText : MonoBehaviour
{
	public string text;

	public JavaScriptSetArabicText()
	{
		text = string.Empty;
	}

	public virtual void Start()
	{
		UnityEngine.UI.Text component = base.gameObject.GetComponent<UnityEngine.UI.Text>();
		if ((bool)component)
		{
			component.text = ArabicFixer.Fix(text);
		}
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}
