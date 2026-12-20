using UnityEngine;

public class AvatarLoader : MonoBehaviour
{
	private void Start()
	{
		Resources.UnloadUnusedAssets();
		Application.LoadLevel("AvatarBuilder");
	}
}
