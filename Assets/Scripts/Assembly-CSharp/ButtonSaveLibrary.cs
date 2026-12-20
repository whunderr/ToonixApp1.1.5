using UnityEngine;

public class ButtonSaveLibrary : MonoBehaviour
{
	private void Update()
	{
		if (Mouse.State == Mouse.States.endPress && Mouse.Hit.collider == base.GetComponent<Collider>())
		{
			Character.saveScreenShotInLibrary();
		}
	}
}
