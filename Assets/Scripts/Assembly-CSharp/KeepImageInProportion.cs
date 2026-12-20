using UnityEngine;

public class KeepImageInProportion : MonoBehaviour
{
	public int withOriginal = 1;

	public int heightOriginal = 1;

	private Vector3 oldScale = Vector3.one;

	private float xP;

	private void Awake()
	{
		Object.Destroy(this);
	}

	private void OnDrawGizmosSelected()
	{
		if (oldScale != base.gameObject.transform.localScale)
		{
			Vector3 localScale = base.gameObject.transform.localScale;
			xP = (float)heightOriginal / (float)withOriginal;
			if (oldScale.x != localScale.x)
			{
				localScale.z = localScale.x * xP;
			}
			base.gameObject.transform.localScale = localScale;
		}
	}
}
