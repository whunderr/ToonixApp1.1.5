using UnityEngine;

public class Reconfigure : MonoBehaviour
{
	public Vector3 positionDirection = Vector3.zero;

	public bool scale;

	public Vector3 scaleFactor = Vector3.one;

	private void Awake()
	{
		if (scale)
		{
			Vector3 localScale = base.transform.localScale;
			localScale.x *= 1f + (1.5f - (float)Screen.height / (float)Screen.width) * scaleFactor.x;
			base.transform.localScale = localScale;
		}
		base.transform.position += positionDirection * (1.5f - (float)Screen.height / (float)Screen.width);
		Object.Destroy(this);
	}
}
