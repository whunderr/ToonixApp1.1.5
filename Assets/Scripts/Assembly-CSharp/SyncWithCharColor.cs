using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class SyncWithCharColor : MonoBehaviour
{
	private Material mat;

	private Material cMat;

	private void Start()
	{
		mat = base.GetComponent<Renderer>().material;
		cMat = Character.GOInstance.GetComponent<Renderer>().material;
	}

	private void Update()
	{
		mat.color = cMat.color;
	}
}
