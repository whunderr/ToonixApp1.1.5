using UnityEngine;

public class ToonixLoader : MonoBehaviour
{
	private void Start()
	{
		Resources.UnloadUnusedAssets();
		Application.LoadLevel("Toonix");
	}
}
