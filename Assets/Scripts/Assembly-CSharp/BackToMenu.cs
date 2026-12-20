using UnityEngine;

public class BackToMenu : MonoBehaviour
{
	private void Start()
	{
		Resources.UnloadUnusedAssets();
		Application.LoadLevel("NewMenu");
	}
}
