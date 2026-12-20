using System.Collections.Generic;
using UnityEngine;

public class LocationText
{
	public string id = string.Empty;

	public string font;

	public Color color = Color.white;

	public float linespace = 1f;

	public float scale = 1f;

	public TextAlignment alignment;

	public Vector3 pos = Vector3.zero;

	public TextAnchor anchor;

	public Dictionary<SystemLanguage, KeyValuePair<string, string>> texts = new Dictionary<SystemLanguage, KeyValuePair<string, string>>();
}
