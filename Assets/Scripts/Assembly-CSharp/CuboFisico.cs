using UnityEngine;

public class CuboFisico : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (Globals.getInstance.posDefault)
		{
			base.gameObject.GetComponent<Rigidbody>().AddForce(0f, -25f, 0f);
		}
		if (Globals.getInstance.posEsquerda)
		{
			base.gameObject.GetComponent<Rigidbody>().AddForce(-25f, 0f, 0f);
		}
		if (Globals.getInstance.posCima)
		{
			base.gameObject.GetComponent<Rigidbody>().AddForce(0f, 25f, 0f);
		}
		if (Globals.getInstance.posDireita)
		{
			base.gameObject.GetComponent<Rigidbody>().AddForce(25f, 0f, 0f);
		}
	}
}
